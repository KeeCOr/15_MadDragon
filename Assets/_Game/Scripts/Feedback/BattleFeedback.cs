using System;
using System.Collections.Generic;
using UnityEngine;
using MedievalRTS.Core;

namespace MedievalRTS.Feedback
{
    public enum BattleCue { Attack, Hit, Death, Fireball, Lightning, Heal, Freeze, Rage }
    public readonly struct BattleFeedbackEvent
    {
        public readonly BattleCue Cue;
        public readonly Vector3 Position;
        public readonly Vector3 Origin;
        public BattleFeedbackEvent(BattleCue cue, Vector3 position, Vector3 origin) { Cue = cue; Position = position; Origin = origin; }
    }

    /// <summary>Original local feedback only; never owns combat damage, targeting or timing.</summary>
    public sealed class BattleFeedback : MonoBehaviour
    {
        public const int MaxEffects = 24;
        public const int MaxVoices = 8;
        private static BattleFeedback instance;
        private readonly List<Effect> effects = new List<Effect>();
        private readonly Dictionary<BattleCue, AudioClip> clips = new Dictionary<BattleCue, AudioClip>();
        private readonly Dictionary<BattleCue, float> lastSound = new Dictionary<BattleCue, float>();
        private readonly AudioSource[] voices = new AudioSource[MaxVoices];
        private Material material;
        private int nextVoice;
        private bool focused = true;
        private bool applicationPaused;
        private bool initialized;
        private float volume = .38f;
        private bool muted;
        public int ActiveEffects => effects.Count;
        public int CachedClips => clips.Count;
        private sealed class Effect { public BattleFeedbackEvent Cue; public GameObject Object; public Mesh Mesh; public MeshRenderer Renderer; public float Age; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOwner() { instance = null; }
        public static void Emit(BattleCue cue, Vector3 position, Vector3? origin = null)
        {
            if (Application.isPlaying) {
                if (instance == null) new GameObject("MadDragon Local Combat Feedback").AddComponent<BattleFeedback>();
                if (!instance.initialized || !instance.isActiveAndEnabled || Time.timeScale <= 0f || !instance.focused || instance.applicationPaused) return;
            }
            var evt = new BattleFeedbackEvent(cue, position, origin ?? position);
            EventBus.Publish(evt);
            if (!Application.isPlaying) return;
            instance.Show(evt);
        }
        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
            focused = Application.isFocused;
            material = new Material(Shader.Find("Sprites/Default"));
            var storedVolume = PlayerPrefs.GetFloat("15_MD.sfx.volume", .38f);
            volume = float.IsNaN(storedVolume) || float.IsInfinity(storedVolume) ? 0f : Mathf.Clamp01(storedVolume);
            muted = PlayerPrefs.GetInt("15_MD.sfx.muted", 0) != 0;
            for (int i = 0; i < voices.Length; i++) { voices[i] = gameObject.AddComponent<AudioSource>(); voices[i].playOnAwake = false; voices[i].spatialBlend = 0; }
            foreach (BattleCue cue in Enum.GetValues(typeof(BattleCue))) {
                var samples = BattleFeedbackSound.Samples(cue);
                var clip = AudioClip.Create("MadDragon original " + cue, samples.Length, 1, 22050, false); clip.SetData(samples, 0); clips.Add(cue, clip);
            }
            initialized = true;
        }
        private void Show(BattleFeedbackEvent evt)
        {
            if (effects.Count >= MaxEffects) RemoveAt(0);
            var go = new GameObject("FX " + evt.Cue); go.transform.SetParent(transform, false);
            var mesh = new Mesh { name = "Local " + evt.Cue }; mesh.MarkDynamic();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>(); renderer.sharedMaterial = material;
            var effect = new Effect { Cue = evt, Object = go, Mesh = mesh, Renderer = renderer };
            effects.Add(effect); Draw(effect);
            // Dense battles share eight voices and a per-cue cooldown; old audio is never queued.
            if (!muted && volume > 0f && (!lastSound.TryGetValue(evt.Cue, out float last) || Time.unscaledTime - last >= .06f)) {
                lastSound[evt.Cue] = Time.unscaledTime;
                var voice = voices[nextVoice++ % voices.Length]; voice.Stop(); voice.clip = clips[evt.Cue]; voice.volume = volume / MaxVoices; voice.Play();
            }
        }
        private void Update()
        {
            if (!initialized || instance != this) return;
            if (!focused || applicationPaused || Time.timeScale <= 0f) { Clear(); return; }
            float dt = Mathf.Min(.1f, Mathf.Max(0, Time.deltaTime));
            for (int i = effects.Count - 1; i >= 0; i--) { var e = effects[i]; e.Age += dt; if (e.Age >= Lifetime(e.Cue.Cue)) RemoveAt(i); else Draw(e); }
        }
        public static float Lifetime(BattleCue cue) => cue == BattleCue.Attack || cue == BattleCue.Hit ? .22f : cue == BattleCue.Lightning ? .32f : .65f;
        public static Color ColorFor(BattleCue cue)
        {
            switch (cue) {
                case BattleCue.Attack: return new Color(1,.83f,.4f);
                case BattleCue.Hit: return new Color(1,.95f,.7f);
                case BattleCue.Death: return new Color(.6f,.5f,.36f);
                case BattleCue.Fireball: return new Color(1,.34f,.04f);
                case BattleCue.Lightning: return new Color(.67f,.78f,1);
                case BattleCue.Heal: return new Color(.35f,1,.55f);
                case BattleCue.Freeze: return new Color(.3f,.85f,1);
                default: return new Color(1,.24f,.38f);
            }
        }
        public static Vector3[] Segments(BattleFeedbackEvent evt, float progress)
        {
            float p = Mathf.Clamp01(progress); var points = new List<Vector3>(); var center = evt.Position + Vector3.up * .6f;
            if (evt.Cue == BattleCue.Attack) {
                var from = evt.Origin + Vector3.up * .7f; var head = Vector3.Lerp(from, center, Mathf.Min(1, p * 2)); points.Add(Vector3.Lerp(from, head, .6f)); points.Add(head); return points.ToArray();
            }
            if (evt.Cue == BattleCue.Lightning) {
                var previous = center + Vector3.up * 4;
                for (int i = 1; i <= 7; i++) { var next = center + Vector3.up * (4 - i * 4f / 7) + Vector3.right * (i == 7 ? 0 : (i % 2 == 0 ? -.25f : .25f)); points.Add(previous); points.Add(next); previous = next; } return points.ToArray();
            }
            if (evt.Cue == BattleCue.Heal) {
                for (int i = 0; i < 3; i++) { var c = center + new Vector3((i-1)*.45f,p*1.4f,0); points.Add(c-Vector3.right*.16f);points.Add(c+Vector3.right*.16f);points.Add(c-Vector3.up*.16f);points.Add(c+Vector3.up*.16f); } return points.ToArray();
            }
            int count = evt.Cue == BattleCue.Fireball ? 14 : evt.Cue == BattleCue.Death ? 9 : 8;
            for (int i = 0; i < count; i++) {
                float angle = i * Mathf.PI * 2 / count; var radial = new Vector3(Mathf.Cos(angle), .3f + Mathf.Sin(angle)*.35f, Mathf.Sin(angle));
                float radius = evt.Cue == BattleCue.Fireball ? .4f + p*2.6f : evt.Cue == BattleCue.Freeze ? .45f+p*.3f : .2f+p*.8f;
                var a = center + radial*radius;
                var b = evt.Cue == BattleCue.Rage ? a+Vector3.up*(.4f+p) : evt.Cue == BattleCue.Freeze ? a+Vector3.up*.6f : a+radial*(.2f*(1-p));
                if (evt.Cue == BattleCue.Death) { a += Vector3.up*(Mathf.Sin(p*Mathf.PI)*.8f); b += Vector3.up*(Mathf.Sin(p*Mathf.PI)*.8f); }
                points.Add(a); points.Add(b);
            }
            return points.ToArray();
        }
        private void Draw(Effect e)
        {
            float p = e.Age / Lifetime(e.Cue.Cue); var points = Segments(e.Cue,p);
            var vertices = new Vector3[points.Length*2]; var triangles = new int[points.Length*3]; var colors = new Color[vertices.Length];
            var color = ColorFor(e.Cue.Cue); color.a = 1-p;
            var camera = Camera.main; var view = camera != null ? camera.transform.forward : Vector3.forward;
            for (int i=0;i<points.Length;i+=2) {
                var side = Vector3.Cross(points[i+1]-points[i],view).normalized * .055f;
                int v=i*2,t=i*3; vertices[v]=points[i]-side;vertices[v+1]=points[i]+side;vertices[v+2]=points[i+1]-side;vertices[v+3]=points[i+1]+side;
                triangles[t]=v;triangles[t+1]=v+1;triangles[t+2]=v+2;triangles[t+3]=v+2;triangles[t+4]=v+1;triangles[t+5]=v+3;
            }
            for(int i=0;i<colors.Length;i++)colors[i]=color;
            e.Mesh.Clear(); e.Mesh.vertices=vertices;e.Mesh.colors=colors;e.Mesh.triangles=triangles;e.Mesh.RecalculateBounds();
        }
        public void SetVolume(float value) { volume=float.IsNaN(value)||float.IsInfinity(value)?0f:Mathf.Clamp01(value); PlayerPrefs.SetFloat("15_MD.sfx.volume",volume); foreach(var voice in voices) if(voice!=null) { voice.volume=muted?0:volume/MaxVoices; if(volume<=0f)voice.Stop(); } }
        public void SetMuted(bool value) { muted=value; PlayerPrefs.SetInt("15_MD.sfx.muted",value?1:0); if(value)foreach(var voice in voices)if(voice!=null)voice.Stop(); }
        public void Clear() { for(int i=effects.Count-1;i>=0;i--)RemoveAt(i);foreach(var voice in voices)if(voice!=null)voice.Stop();lastSound.Clear(); }
        private void RemoveAt(int i) { var e=effects[i];effects.RemoveAt(i);Destroy(e.Mesh);Destroy(e.Object); }
        private void OnApplicationFocus(bool value) { focused=value; if(!value)Clear(); }
        private void OnApplicationPause(bool value) { applicationPaused=value; if(value)Clear(); }
        private void OnDisable() { Clear(); }
        private void OnDestroy() { if(instance==this)instance=null;Clear();foreach(var clip in clips.Values)Destroy(clip);if(material!=null)Destroy(material); }
    }
    /// <summary>Original deterministic waveforms, generated once per cached clip. No external samples.</summary>
    public static class BattleFeedbackSound
    {
        public static float[] Samples(BattleCue cue)
        {
            const int rate=22050; float duration=cue==BattleCue.Attack?.14f:cue==BattleCue.Hit?.19f:cue==BattleCue.Lightning?.28f:.52f;
            var data=new float[(int)(duration*rate)];uint random=17+(uint)cue*7919;
            for(int i=0;i<data.Length;i++) {
                float t=i/(float)rate,p=t/duration,env=Mathf.Min(1,t/.004f)*Mathf.Pow(1-p,2);random=random*1664525+1013904223;float noise=((random>>8)/16777215f)*2-1;float s;
                switch(cue) {
                    case BattleCue.Attack:s=noise*.6f*Mathf.Sin(p*Mathf.PI);break;
                    case BattleCue.Hit:s=Mathf.Sin(2*Mathf.PI*430*t)*.45f+noise*.45f;break;
                    case BattleCue.Death:s=Mathf.Sin(2*Mathf.PI*(100-50*p)*t)*.65f+noise*.2f;break;
                    case BattleCue.Fireball:s=Mathf.Sin(2*Mathf.PI*(75-30*p)*t)*.5f+noise*.5f;break;
                    case BattleCue.Lightning:s=noise*(Mathf.Sin(t*800)>0?.9f:.15f);break;
                    case BattleCue.Heal:s=(Mathf.Sin(2*Mathf.PI*660*t)+Mathf.Sin(2*Mathf.PI*825*t)+Mathf.Sin(2*Mathf.PI*990*t))*.27f;break;
                    case BattleCue.Freeze:s=(Mathf.Sin(2*Mathf.PI*1800*t)+Mathf.Sin(2*Mathf.PI*2630*t))*.35f*Mathf.Abs(Mathf.Cos(t*24));break;
                    default:s=Mathf.Sin(2*Mathf.PI*(150-60*p)*t)*.6f+Mathf.Sin(2*Mathf.PI*300*t)*.2f;break;
                }
                data[i]=Mathf.Clamp(s*env*.65f,-.8f,.8f);
            }
            return data;
        }
    }
}
