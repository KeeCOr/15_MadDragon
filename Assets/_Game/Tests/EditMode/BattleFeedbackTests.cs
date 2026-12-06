using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using MedievalRTS.Core;
using MedievalRTS.Data;
using MedievalRTS.Units;
using MedievalRTS.Testing;
using MedievalRTS.Feedback;
using UnityEngine.TestTools;
using System.Text.RegularExpressions;

public class BattleFeedbackTests
{
    private readonly List<BattleFeedbackEvent> cues = new List<BattleFeedbackEvent>();
    private GameObject owner;
    private UnitData data;
    [SetUp] public void Setup() { cues.Clear(); EventBus.Clear(); EventBus.Subscribe<BattleFeedbackEvent>(cues.Add); owner = new GameObject("feedback-unit"); data = ScriptableObject.CreateInstance<UnitData>(); data.maxHp = 100; data.damage = 10; }
    [TearDown] public void Cleanup() { EventBus.Clear(); Object.DestroyImmediate(owner); Object.DestroyImmediate(data); }
    [Test] public void ActualDamageAndDeathEmitOnce_ZeroAndDeadCallsDoNotReplay()
    {
        var unit = owner.AddComponent<Unit>(); unit.Initialize(data, true);
        unit.TakeDamage(0); Assert.AreEqual(0, cues.Count);
        unit.TakeDamage(10); Assert.AreEqual(1, cues.Count); Assert.AreEqual(BattleCue.Hit, cues[0].Cue);
        LogAssert.Expect(LogType.Error, new Regex("Destroy may not be called from edit mode"));
        unit.TakeDamage(100); unit.TakeDamage(100);
        Assert.AreEqual(3, cues.Count); Assert.AreEqual(BattleCue.Death, cues[2].Cue);
    }
    [Test] public void HealOnlyEmitsForPositiveHpRestoration()
    {
        var unit = owner.AddComponent<Unit>(); unit.Initialize(data, true); unit.Heal(10); Assert.AreEqual(0, cues.Count);
        unit.TakeDamage(40); cues.Clear(); unit.Heal(10); Assert.AreEqual(70, unit.CurrentHp);
        Assert.AreEqual(1, cues.Count); Assert.AreEqual(BattleCue.Heal, cues[0].Cue);
    }
    [Test] public void ConfirmedUnitAttackHasDistinctAttackAndImpactCues()
    {
        var unit = owner.AddComponent<Unit>(); unit.Initialize(data, true);
        var ai = owner.AddComponent<TestSimpleUnitAI>(); typeof(TestSimpleUnitAI).GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(ai, null); var targetObject = new GameObject("target");
        try { var target = targetObject.AddComponent<Unit>(); target.Initialize(data, false);
          typeof(TestSimpleUnitAI).GetMethod("Attack", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(ai, new object[] { target.transform });
          Assert.AreEqual(90, target.CurrentHp); Assert.AreEqual(2, cues.Count);
          Assert.AreEqual(BattleCue.Attack, cues[0].Cue); Assert.AreEqual(BattleCue.Hit, cues[1].Cue);
        } finally { Object.DestroyImmediate(targetObject); }
    }
    [Test] public void OriginalClipsHaveDistinctWaveformsAndBoundedSamples()
    {
        var hashes = new HashSet<int>();
        foreach (BattleCue cue in System.Enum.GetValues(typeof(BattleCue))) {
            var samples = BattleFeedbackSound.Samples(cue); Assert.Greater(samples.Length, 1000); Assert.LessOrEqual(samples.Length, 22050);
            int hash = 17; foreach (var sample in samples) { Assert.LessOrEqual(Mathf.Abs(sample), .81f); unchecked { hash = hash * 31 + sample.GetHashCode(); } }
            Assert.IsTrue(hashes.Add(hash), "duplicate cue waveform: " + cue);
        }
    }
    [Test] public void SpellAndImpactShapesHaveDistinctGeometryAndShortFiniteLifetimes()
    {
        var shapes = new HashSet<string>();
        foreach (BattleCue cue in System.Enum.GetValues(typeof(BattleCue))) {
            var points = BattleFeedback.Segments(new BattleFeedbackEvent(cue, Vector3.zero, Vector3.left*3), .4f);
            Assert.Greater(points.Length, 0); Assert.LessOrEqual(points.Length, 28); Assert.AreEqual(0, points.Length % 2);
            Assert.IsTrue(shapes.Add(string.Join(";", System.Array.ConvertAll(points, p=>p.ToString("F3")))), "duplicate shape " + cue);
            Assert.LessOrEqual(BattleFeedback.Lifetime(cue), .65f);
        }
    }
}
