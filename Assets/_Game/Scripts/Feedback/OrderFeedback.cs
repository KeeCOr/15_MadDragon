using System.Collections.Generic;
using UnityEngine;
using MedievalRTS.Core;
using MedievalRTS.Units;

namespace MedievalRTS.Feedback
{
    public enum OrderCue { Accepted, Arrived }

    public readonly struct OrderFeedbackEvent
    {
        public readonly OrderCue Cue;
        public readonly Vector3 Origin;
        public readonly Vector3 Position;
        public readonly Unit Owner;
        public OrderFeedbackEvent(OrderCue cue, Vector3 origin, Vector3 position, Unit owner)
        { Cue = cue; Origin = origin; Position = position; Owner = owner; }
    }

    /// <summary>Semantic order events. Accepted: Origin=owner pos, Position=destination. Arrived: Origin=commanded destination, Position=owner pos.</summary>
    public static class OrderFeedback
    {
        public static void Accepted(Unit owner, Vector3 dest) => Emit(OrderCue.Accepted, owner, dest);
        public static void Arrived(Unit owner, Vector3 dest) => Emit(OrderCue.Arrived, owner, dest);

        public static void ClearFor(Unit owner)
        {
            if (OrderFeedbackView.Instance != null) OrderFeedbackView.Instance.Remove(owner);
        }

        internal static bool Live(Unit u) => u != null && u.isActiveAndEnabled && u.IsPlayerUnit && u.CurrentHp > 0;

        private static void Emit(OrderCue cue, Unit owner, Vector3 dest)
        {
            if (!Live(owner) || !OrderFeedbackView.Finite(dest)) return;
            var p = owner.transform.position;
            if (!OrderFeedbackView.Finite(p)) return;
            if (Application.isPlaying) OrderFeedbackView.Ensure();
            EventBus.Publish(cue == OrderCue.Accepted
                ? new OrderFeedbackEvent(cue, p, dest, owner)
                : new OrderFeedbackEvent(cue, dest, p, owner));
        }
    }

    /// <summary>Single scene-local renderer. The straight segment is the momentary order direction, not a navigation path.</summary>
    public sealed class OrderFeedbackView : MonoBehaviour
    {
        public sealed class Effect
        {
            public readonly OrderFeedbackEvent Event;
            public readonly LineRenderer Line;
            internal float Age;
            internal Effect(OrderFeedbackEvent e, LineRenderer l) { Event = e; Line = l; }
        }

        public const int Max = 24;
        private const float GroundY = .08f; // ponytail: assumes flat ground at y=0
        private static readonly Color Parchment = new Color(.96f, .89f, .70f, 1f);
        private static readonly Color Teal = new Color(.25f, .75f, .70f, 1f);

        public static OrderFeedbackView Instance { get; private set; }
        private readonly List<Effect> _fx = new List<Effect>();
        private Material _mat;
        private bool _focused = true, _paused;

        public IReadOnlyList<Effect> ActiveEffects => _fx;

        public static OrderFeedbackView Ensure()
        {
            if (Instance == null) new GameObject("OrderFeedback").AddComponent<OrderFeedbackView>();
            return Instance;
        }

        public static float Lifetime(OrderCue cue) => cue == OrderCue.Accepted ? .6f : .35f;

        public static bool Finite(Vector3 v) => float.IsFinite(v.x) && float.IsFinite(v.y) && float.IsFinite(v.z);

        private static Vector3 Flat(Vector3 v) => new Vector3(v.x, GroundY, v.z);

        public static Vector3[] Points(OrderFeedbackEvent e, float progress)
        {
            progress = Mathf.Clamp01(progress);
            if (e.Cue == OrderCue.Arrived)
            {
                var c = Flat(e.Position); float r = .3f + .9f * progress;
                var ring = new Vector3[13];
                for (int i = 0; i < ring.Length; i++)
                {
                    float a = i * Mathf.PI * 2f / 12f;
                    ring[i] = c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r;
                }
                return ring;
            }
            var from = Flat(e.Origin); var to = Flat(e.Position);
            float s = Mathf.Min(1f, progress * 4f);
            var top = to + Vector3.up * (.9f * s);
            return new[] { from, to, top, top + new Vector3(.45f * s, -.2f * s, 0f), to + Vector3.up * (.55f * s) };
        }

        private static bool AllFinite(Vector3[] pts) { foreach (var p in pts) if (!Finite(p)) return false; return true; }

        private void Awake()
        {
            if (Instance == null) { Instance = this; _focused = Application.isFocused; }
            else Destroy(gameObject); // never replace a live manager
        }

        private void OnEnable() { if (Instance == this) EventBus.Subscribe<OrderFeedbackEvent>(On); }

        private void OnDisable()
        {
            EventBus.Unsubscribe<OrderFeedbackEvent>(On);
            ClearAll();
            if (_mat != null) { Destroy(_mat); _mat = null; }
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void OnApplicationFocus(bool focus) { _focused = focus; if (!focus) ClearAll(); }

        private void OnApplicationPause(bool paused) { _paused = paused; if (paused) ClearAll(); }

        private bool CanRender() => isActiveAndEnabled && Instance == this && _focused && !_paused && Time.timeScale > 0f;

        private Material Mat() => _mat != null ? _mat
            : _mat = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color")) { name = "OrderFeedbackMat" };

        private void On(OrderFeedbackEvent e)
        {
            if (!CanRender() || !OrderFeedback.Live(e.Owner)) return;
            Remove(e.Owner);
            if (_fx.Count >= Max) Kill(0);
            var go = new GameObject("OrderFeedbackLine");
            go.transform.SetParent(transform, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = Mat();
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.useWorldSpace = true;
            lr.widthMultiplier = .07f;
            _fx.Add(new Effect(e, lr));
            if (!Draw(_fx[_fx.Count - 1])) Kill(_fx.Count - 1);
        }

        private void Update()
        {
            if (!CanRender()) { ClearAll(); return; }
            for (int i = _fx.Count - 1; i >= 0; i--)
            {
                var fx = _fx[i];
                fx.Age += Mathf.Min(Time.deltaTime, .1f);
                if (!OrderFeedback.Live(fx.Event.Owner) || fx.Age >= Lifetime(fx.Event.Cue) || !Draw(fx)) Kill(i);
            }
        }

        private bool Draw(Effect fx)
        {
            float life = Lifetime(fx.Event.Cue);
            var pts = Points(fx.Event, fx.Age / life);
            if (!AllFinite(pts)) return false;
            var c = fx.Event.Cue == OrderCue.Accepted ? Parchment : Teal;
            c.a = 1f - Mathf.Clamp01(fx.Age / life);
            fx.Line.startColor = fx.Line.endColor = c;
            fx.Line.positionCount = pts.Length;
            fx.Line.SetPositions(pts);
            return true;
        }

        internal void Remove(Unit owner)
        {
            for (int i = _fx.Count - 1; i >= 0; i--) if (_fx[i].Event.Owner == owner) Kill(i);
        }

        private void ClearAll() { for (int i = _fx.Count - 1; i >= 0; i--) Kill(i); }

        private void Kill(int i)
        {
            var line = _fx[i].Line;
            _fx.RemoveAt(i);
            if (line != null) { line.gameObject.SetActive(false); Destroy(line.gameObject); }
        }
    }
}
