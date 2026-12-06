using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MedievalRTS.Core;
using MedievalRTS.Data;
using MedievalRTS.Units;
using MedievalRTS.Testing;
using MedievalRTS.Feedback;

public class OrderFeedbackTests
{
    private const BindingFlags Priv = BindingFlags.NonPublic | BindingFlags.Instance;
    private readonly List<OrderFeedbackEvent> events = new List<OrderFeedbackEvent>();
    private readonly List<GameObject> spawned = new List<GameObject>();
    private UnitData data;

    [SetUp] public void Setup()
    {
        events.Clear(); EventBus.Clear(); EventBus.Subscribe<OrderFeedbackEvent>(events.Add);
        data = ScriptableObject.CreateInstance<UnitData>(); data.maxHp = 100; data.damage = 10;
    }

    [TearDown] public void Cleanup()
    {
        EventBus.Clear();
        foreach (var go in spawned) if (go != null) Object.DestroyImmediate(go);
        spawned.Clear(); Object.DestroyImmediate(data);
    }

    private (Unit unit, TestSimpleUnitAI ai) Spawn(bool player, Vector3 pos)
    {
        var go = new GameObject("order-unit"); spawned.Add(go); go.transform.position = pos;
        var unit = go.AddComponent<Unit>(); unit.Initialize(data, player);
        var ai = go.AddComponent<TestSimpleUnitAI>(); Call(ai, "Awake");
        return (unit, ai);
    }

    private static void Call(TestSimpleUnitAI ai, string method) => typeof(TestSimpleUnitAI).GetMethod(method, Priv).Invoke(ai, null);

    private static Vector3? Route(TestSimpleUnitAI ai) => (Vector3?)typeof(TestSimpleUnitAI).GetField("_cmdPos", Priv).GetValue(ai);

    private int Count(OrderCue cue) { int n = 0; foreach (var e in events) if (e.Cue == cue) n++; return n; }

    [Test] public void AcceptedMoveEmitsOnce_LockedSecondCommandEmitsNothingAndKeepsRoute()
    {
        var (unit, ai) = Spawn(true, new Vector3(1, 0, 2));
        var dest = new Vector3(5, 0, 6);
        ai.CommandMove(dest);
        Assert.AreEqual(1, events.Count);
        Assert.AreEqual(OrderCue.Accepted, events[0].Cue);
        Assert.AreEqual(dest, events[0].Position);
        Assert.AreEqual(unit.transform.position, events[0].Origin);
        Assert.AreSame(unit, events[0].Owner);
        ai.CommandMove(new Vector3(9, 0, 9));
        Assert.AreEqual(1, events.Count);
        Assert.AreEqual((Vector3?)dest, Route(ai));
    }

    [Test] public void ArrivalAlreadyWithinThresholdEmitsExactlyOnce()
    {
        var (unit, ai) = Spawn(true, Vector3.zero);
        ai.CommandMove(new Vector3(.5f, 0, 0));
        events.Clear();
        Call(ai, "Update"); Call(ai, "Update"); Call(ai, "Update");
        Assert.AreEqual(1, events.Count);
        Assert.AreEqual(OrderCue.Arrived, events[0].Cue);
        Assert.AreEqual(unit.transform.position, events[0].Position);
        Assert.AreEqual(new Vector3(.5f, 0, 0), events[0].Origin);
    }

    [Test] public void DistantMoveDoesNotArrive()
    {
        var (_, ai) = Spawn(true, Vector3.zero);
        ai.CommandMove(new Vector3(30, 0, 0));
        Call(ai, "Update");
        Assert.AreEqual(1, Count(OrderCue.Accepted));
        Assert.AreEqual(0, Count(OrderCue.Arrived));
    }

    [Test] public void EnemyAndDisabledOwnersNeverSignal()
    {
        var (_, enemyAi) = Spawn(false, Vector3.zero);
        enemyAi.CommandMove(new Vector3(.5f, 0, 0)); Call(enemyAi, "Update");
        var (disabled, disabledAi) = Spawn(true, Vector3.zero);
        disabled.enabled = false;
        disabledAi.CommandMove(new Vector3(.5f, 0, 0));
        Assert.AreEqual(0, events.Count);
    }

    [Test] public void DeadOwnerDoesNotArrive()
    {
        var (unit, ai) = Spawn(true, Vector3.zero);
        ai.CommandMove(new Vector3(.5f, 0, 0));
        events.Clear();
        LogAssert.Expect(LogType.Error, new Regex("Destroy may not be called from edit mode"));
        unit.TakeDamage(100);
        Call(ai, "Update");
        Assert.AreEqual(0, events.Count);
    }

    [Test] public void CancelRoutesEmitNoSemanticArrival()
    {
        var (_, ai) = Spawn(true, Vector3.zero);
        ai.CommandMove(new Vector3(.5f, 0, 0));
        events.Clear();
        ai.ResumeAuto(); ai.SetAwaitingOrders(); Call(ai, "Update");
        var (other, otherAi) = Spawn(true, Vector3.zero);
        otherAi.CommandAttack(other.transform);
        Assert.AreEqual(0, events.Count);
    }

    [Test] public void AcceptedAndArrivedGeometryAreDistinctFiniteAndShortLived()
    {
        var acc = new OrderFeedbackEvent(OrderCue.Accepted, new Vector3(1, 0, 1), new Vector3(5, 0, 4), null);
        var arr = new OrderFeedbackEvent(OrderCue.Arrived, new Vector3(5, 0, 4), new Vector3(2, 0, 2), null);
        foreach (var e in new[] { acc, arr })
            foreach (var t in new[] { -1f, 0f, .5f, 1f, 2f })
            {
                var pts = OrderFeedbackView.Points(e, t);
                Assert.GreaterOrEqual(pts.Length, 2); Assert.LessOrEqual(pts.Length, 13);
                foreach (var p in pts) { Assert.IsTrue(OrderFeedbackView.Finite(p)); Assert.GreaterOrEqual(p.y, .08f - 1e-4f); Assert.LessOrEqual(p.y, 1f); }
            }
        var line = OrderFeedbackView.Points(acc, .5f);
        Assert.AreEqual(new Vector3(1, .08f, 1), line[0]); Assert.AreEqual(new Vector3(5, .08f, 4), line[1]);
        foreach (var p in OrderFeedbackView.Points(arr, .5f)) Assert.AreEqual(.08f, p.y, 1e-4f);
        Assert.AreNotEqual(line.Length, OrderFeedbackView.Points(arr, .5f).Length);
        Assert.AreEqual(.6f, OrderFeedbackView.Lifetime(OrderCue.Accepted), 1e-4f);
        Assert.AreEqual(.35f, OrderFeedbackView.Lifetime(OrderCue.Arrived), 1e-4f);
    }
}
