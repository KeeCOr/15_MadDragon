using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MedievalRTS.Feedback;
using MedievalRTS.Units;
using MedievalRTS.Data;
using MedievalRTS.Core;
using MedievalRTS.Testing;
using MedievalRTS.Battle;
using System.Collections.Generic;
using System.Reflection;

public class BattleFeedbackPlayModeTests
{
    [UnityTest] public IEnumerator VoicePoolKeepsHeadroomAndRejectsNonfiniteVolume()
    {
        var hadVolume = PlayerPrefs.HasKey("15_MD.sfx.volume");
        var priorVolume = PlayerPrefs.GetFloat("15_MD.sfx.volume", .38f);
        var hadMuted = PlayerPrefs.HasKey("15_MD.sfx.muted");
        var priorMuted = PlayerPrefs.GetInt("15_MD.sfx.muted", 0);
        var fx = new GameObject("Headroom regression").AddComponent<BattleFeedback>();
        try {
            fx.SendMessage("OnApplicationFocus", true);
            fx.SetMuted(false);
            fx.SetVolume(1);
            var voices = fx.GetComponents<AudioSource>();
            foreach (var voice in voices)
                Assert.LessOrEqual(voice.volume, 1f / BattleFeedback.MaxVoices, "full SFX pool must retain bounded sum before music");
            fx.SetVolume(float.NaN);
            foreach (var voice in voices) {
                Assert.IsFalse(float.IsNaN(voice.volume));
                Assert.AreEqual(0, voice.volume);
            }
        } finally {
            if (hadVolume) PlayerPrefs.SetFloat("15_MD.sfx.volume", priorVolume); else PlayerPrefs.DeleteKey("15_MD.sfx.volume");
            if (hadMuted) PlayerPrefs.SetInt("15_MD.sfx.muted", priorMuted); else PlayerPrefs.DeleteKey("15_MD.sfx.muted");
        }
        yield return null;
    }
    [UnityTearDown] public IEnumerator Cleanup() { Time.timeScale=1;foreach(var fx in Object.FindObjectsOfType<BattleFeedback>())Object.Destroy(fx.gameObject);EventBus.Clear();yield return null; }
    [UnityTest] public IEnumerator ActualSpellCastsUseConfirmedTargetsAndRejectMissingCharges()
    {
        new GameObject("Feedback test owner").AddComponent<BattleFeedback>().SendMessage("OnApplicationFocus",true);
        var go=new GameObject("Feedback spell fixture");var boot=go.AddComponent<TestBootstrap>();boot.enabled=false;
        var canvas=new GameObject("Feedback canvas",typeof(Canvas));var camObject=new GameObject("Feedback camera",typeof(Camera));camObject.tag="MainCamera";
        typeof(TestBootstrap).GetField("_canvas",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(boot,canvas);
        var data=ScriptableObject.CreateInstance<UnitData>();data.maxHp=1000;data.damage=10;
        var enemyObject=new GameObject("Feedback enemy");var enemy=enemyObject.AddComponent<Unit>();enemy.Initialize(data,false);enemyObject.transform.position=new Vector3(2,0,0);enemyObject.AddComponent<TestSimpleUnitAI>().enabled=false;
        var allyObject=new GameObject("Feedback ally");var ally=allyObject.AddComponent<Unit>();ally.Initialize(data,true);var ai=allyObject.AddComponent<TestSimpleUnitAI>();ai.enabled=false;
        ((List<TestSimpleUnitAI>)typeof(TestBootstrap).GetField("_playerUnits",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(boot)).Add(ai);
        var cues=new List<BattleFeedbackEvent>();EventBus.Subscribe<BattleFeedbackEvent>(cues.Add);SpellSystem.Reset();
        var cast=typeof(TestBootstrap).GetMethod("CastSpell",BindingFlags.NonPublic|BindingFlags.Instance);
        cast.Invoke(boot,new object[]{0,enemyObject.transform.position});Assert.AreEqual(0,cues.Count);
        foreach(SpellType type in System.Enum.GetValues(typeof(SpellType))) {
            int gold=100;Assert.IsTrue(SpellSystem.TryBuy(type,ref gold));cues.Clear();
            if(type==SpellType.Heal){ally.TakeDamage(400);cues.Clear();}
            cast.Invoke(boot,new object[]{(int)type,type==SpellType.Heal?allyObject.transform.position:enemyObject.transform.position});
            BattleCue wanted=type==SpellType.Fireball?BattleCue.Fireball:type==SpellType.Lightning?BattleCue.Lightning:type==SpellType.Heal?BattleCue.Heal:type==SpellType.Freeze?BattleCue.Freeze:BattleCue.Rage;
            Assert.IsTrue(cues.Exists(c=>c.Cue==wanted),"missing accepted "+type);
            int count=cues.Count;cast.Invoke(boot,new object[]{(int)type,enemyObject.transform.position});Assert.AreEqual(count,cues.Count,"empty charge replay "+type);
        }
        Assert.AreEqual(680,enemy.CurrentHp);Assert.AreEqual(900,ally.CurrentHp);
        Assert.IsNotNull(Resources.Load<AudioClip>(MadDragonIdentityMusic.ResourcePath));
        var music=Object.FindObjectOfType<MadDragonIdentityMusic>();Assert.IsNotNull(music);
        var musicSource=music.GetComponent<AudioSource>();Assert.IsNotNull(musicSource.clip);Assert.IsTrue(musicSource.loop);Assert.Greater(musicSource.clip.length,30);
        Object.Destroy(go);Object.Destroy(canvas);Object.Destroy(camObject);Object.Destroy(enemyObject);Object.Destroy(allyObject);Object.Destroy(data);SpellSystem.Reset();yield return null;
    }
    [UnityTest] public IEnumerator ActualCombatUsesBoundedCachedVoicesAndCleansOnPauseFocusAndDestroy()
    {
        new GameObject("Feedback test owner").AddComponent<BattleFeedback>().SendMessage("OnApplicationFocus",true);
        var targetObject=new GameObject("Feedback native target"); var data=ScriptableObject.CreateInstance<UnitData>();data.maxHp=100;data.damage=10;
        var target=targetObject.AddComponent<Unit>();target.Initialize(data,false);
        target.TakeDamage(10);yield return null;
        var fx=Object.FindObjectOfType<BattleFeedback>();Assert.IsNotNull(fx);fx.SendMessage("OnApplicationFocus",true);Assert.AreEqual(8,fx.CachedClips);
        Assert.AreEqual(8,fx.GetComponents<AudioSource>().Length);
        Assert.Greater(fx.ActiveEffects,0);
        for(int i=0;i<100;i++)BattleFeedback.Emit((BattleCue)(i%8),new Vector3(i%5,0,0),Vector3.left);
        Assert.LessOrEqual(fx.ActiveEffects,BattleFeedback.MaxEffects);
        Time.timeScale=0;yield return null;Assert.AreEqual(0,fx.ActiveEffects);
        BattleFeedback.Emit(BattleCue.Fireball,Vector3.zero);Assert.AreEqual(0,fx.ActiveEffects);
        Time.timeScale=1;BattleFeedback.Emit(BattleCue.Heal,Vector3.zero);fx.SendMessage("OnApplicationFocus",false);
        Assert.AreEqual(0,fx.ActiveEffects);foreach(var voice in fx.GetComponents<AudioSource>())Assert.IsFalse(voice.isPlaying);
        BattleFeedback.Emit(BattleCue.Rage,Vector3.zero);Assert.AreEqual(0,fx.ActiveEffects);
        fx.SendMessage("OnApplicationFocus",true);BattleFeedback.Emit(BattleCue.Fireball,Vector3.zero);
        yield return new WaitForSeconds(.9f);Assert.AreEqual(0,fx.ActiveEffects);
        Object.Destroy(fx.gameObject);Object.Destroy(targetObject);Object.Destroy(data);yield return null;
        Assert.IsNull(Object.FindObjectOfType<BattleFeedback>());Time.timeScale=1;EventBus.Clear();
    }
    [UnityTest] public IEnumerator VolumeZeroStopsOldVoiceAndNewMutedCuesStaySilent()
    {
        var fx=new GameObject("Volume regression").AddComponent<BattleFeedback>();fx.SendMessage("OnApplicationFocus",true);fx.SetMuted(false);fx.SetVolume(1);
        BattleFeedback.Emit(BattleCue.Heal,Vector3.zero);yield return null;
        var voices=fx.GetComponents<AudioSource>();Assert.IsTrue(System.Array.Exists(voices,v=>v.isPlaying));
        fx.SetVolume(0);Assert.IsFalse(System.Array.Exists(voices,v=>v.isPlaying));fx.SetVolume(1);
        Assert.IsFalse(System.Array.Exists(voices,v=>v.isPlaying),"old cue resumed after volume restore");
        fx.SetVolume(0);BattleFeedback.Emit(BattleCue.Rage,Vector3.zero);Assert.IsFalse(System.Array.Exists(voices,v=>v.isPlaying));fx.SetVolume(.38f);
    }
    [UnityTest] public IEnumerator FocusAndApplicationPauseRemainIndependentAndDisabledOwnerRejects()
    {
        var fx=new GameObject("Pause regression").AddComponent<BattleFeedback>();fx.SendMessage("OnApplicationFocus",true);
        fx.SendMessage("OnApplicationPause",true,SendMessageOptions.DontRequireReceiver);fx.SendMessage("OnApplicationFocus",true);
        BattleFeedback.Emit(BattleCue.Heal,Vector3.zero);Assert.AreEqual(0,fx.ActiveEffects,"focus cannot cancel application pause");
        fx.SendMessage("OnApplicationFocus",false);fx.SendMessage("OnApplicationPause",false,SendMessageOptions.DontRequireReceiver);
        BattleFeedback.Emit(BattleCue.Heal,Vector3.zero);Assert.AreEqual(0,fx.ActiveEffects,"resume cannot cancel focus loss");
        fx.SendMessage("OnApplicationFocus",true);BattleFeedback.Emit(BattleCue.Heal,Vector3.zero);Assert.AreEqual(1,fx.ActiveEffects);
        fx.enabled=false;BattleFeedback.Emit(BattleCue.Rage,Vector3.zero);Assert.AreEqual(0,fx.ActiveEffects,"disabled component cannot receive");yield return null;
    }
    [UnityTest] public IEnumerator DuplicateOwnerCannotClearOrReplaceInitializedOwner()
    {
        var fx=new GameObject("Owner regression").AddComponent<BattleFeedback>();fx.SendMessage("OnApplicationFocus",true);
        var duplicate=new GameObject("Duplicate regression").AddComponent<BattleFeedback>();
        BattleFeedback.Emit(BattleCue.Heal,Vector3.zero);Assert.AreEqual(1,fx.ActiveEffects);Assert.AreEqual(0,duplicate.CachedClips);
        yield return null;Assert.IsTrue(duplicate==null);Assert.AreEqual(8,fx.CachedClips);Assert.Greater(fx.ActiveEffects,0);
    }
}
