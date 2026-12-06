using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using MedievalRTS.Core;
using MedievalRTS.Data;
using MedievalRTS.Units;
using MedievalRTS.Feedback;

public class OrderFeedbackPlayModeTests
{
    private readonly List<GameObject> spawned = new List<GameObject>();
    private readonly List<OrderFeedbackEvent> events = new List<OrderFeedbackEvent>();
    private UnitData data;
    private OrderFeedbackView view;
    private float timeScale;

    [UnitySetUp] public IEnumerator Setup()
    {
        timeScale = Time.timeScale; events.Clear(); EventBus.Clear();
        data = ScriptableObject.CreateInstance<UnitData>(); data.maxHp = 100; data.damage = 10;
        view = OrderFeedbackView.Ensure();
        EventBus.Subscribe<OrderFeedbackEvent>(events.Add);
        Focus(true); Pause(false);
        yield return null;
    }

    [UnityTearDown] public IEnumerator Cleanup()
    {
        Time.timeScale = timeScale; EventBus.Clear();
        foreach (var go in spawned) if (go != null) Object.Destroy(go);
        spawned.Clear();
        if (view != null) Object.Destroy(view.gameObject);
        Object.Destroy(data);
        yield return null;
    }

    private void Focus(bool f) => view.SendMessage("OnApplicationFocus", f, SendMessageOptions.DontRequireReceiver);
    private void Pause(bool p) => view.SendMessage("OnApplicationPause", p, SendMessageOptions.DontRequireReceiver);

    private Unit Spawn()
    {
        var go = new GameObject("order-owner"); spawned.Add(go);
        var unit = go.AddComponent<Unit>(); unit.Initialize(data, true);
        return unit;
    }

    [UnityTest] public IEnumerator RealMovingOrderAndArrivalLinesExpireOnNormalFrames()
    {
        Time.timeScale = 1f;
        var unit = Spawn();
        var ai = unit.gameObject.AddComponent<MedievalRTS.Testing.TestSimpleUnitAI>();
        ai.SetAwaitingOrders();
        var destination = Vector3.forward * 3f;
        ai.CommandMove(destination);
        Assert.AreEqual(1, events.Count);
        Assert.AreEqual(1, view.ActiveEffects.Count);
        Assert.AreEqual(OrderCue.Accepted, view.ActiveEffects[0].Event.Cue);
        ai.CommandMove(Vector3.left * 8f);
        Assert.AreEqual(1, events.Count, "locked command cannot replay decoration");
        float end = Time.realtimeSinceStartup + 5f;
        while (events.Count < 2 && Time.realtimeSinceStartup < end) yield return null;
        Assert.AreEqual(2, events.Count);
        Assert.AreEqual(OrderCue.Arrived, events[1].Cue);
        Assert.Greater(Vector3.Distance(Vector3.zero, unit.transform.position), 2f);
        Assert.LessOrEqual(Vector3.Distance(destination, events[1].Position), .8001f);
        Assert.AreEqual(1, view.ActiveEffects.Count);
        Assert.AreEqual(OrderCue.Arrived, view.ActiveEffects[0].Event.Cue);
        yield return new WaitForSeconds(.7f);
        Assert.AreEqual(0, view.ActiveEffects.Count);
        Assert.AreEqual(2, events.Count, "no repeat arrival on later normal AI frames");
    }

    [UnityTest] public IEnumerator CapsAtTwentyFourFiniteLines()
    {
        for (int i = 0; i < 30; i++) OrderFeedback.Accepted(Spawn(), new Vector3(i, 0, 3));
        Assert.AreEqual(OrderFeedbackView.Max, view.ActiveEffects.Count);
        yield return null;
        Assert.AreEqual(24, Object.FindObjectsOfType<LineRenderer>().Length);
        foreach (var fx in view.ActiveEffects) Assert.GreaterOrEqual(fx.Line.positionCount, 2);
    }

    [UnityTest] public IEnumerator DuplicateManagerDoesNotReplaceLiveOwner()
    {
        var dup = new GameObject("dup").AddComponent<OrderFeedbackView>();
        spawned.Add(dup.gameObject);
        yield return null;
        Assert.AreSame(view, OrderFeedbackView.Instance);
        Assert.IsTrue(dup == null);
        OrderFeedback.Accepted(Spawn(), Vector3.one);
        Assert.AreEqual(1, view.ActiveEffects.Count);
    }

    [UnityTest] public IEnumerator DeadDisabledAndClearedOwnersAreRemoved()
    {
        var dead = Spawn(); var off = Spawn(); var kept = Spawn(); var cleared = Spawn();
        foreach (var u in new[] { dead, off, kept, cleared }) OrderFeedback.Accepted(u, new Vector3(2, 0, 2));
        Assert.AreEqual(4, view.ActiveEffects.Count);
        OrderFeedback.ClearFor(cleared);
        Assert.AreEqual(3, view.ActiveEffects.Count);
        dead.TakeDamage(100); off.enabled = false;
        yield return null;
        Assert.AreEqual(1, view.ActiveEffects.Count);
        Assert.AreSame(kept, view.ActiveEffects[0].Event.Owner);
    }

    [UnityTest] public IEnumerator FocusPauseAndTimeScaleRejectWithoutReplay()
    {
        Focus(false);
        OrderFeedback.Accepted(Spawn(), Vector3.one);
        Assert.AreEqual(1, events.Count); Assert.AreEqual(0, view.ActiveEffects.Count);
        Focus(true); yield return null;
        Assert.AreEqual(0, view.ActiveEffects.Count);
        OrderFeedback.Accepted(Spawn(), Vector3.one);
        Assert.AreEqual(1, view.ActiveEffects.Count);
        Pause(true);
        Assert.AreEqual(0, view.ActiveEffects.Count);
        OrderFeedback.Accepted(Spawn(), Vector3.one);
        Assert.AreEqual(0, view.ActiveEffects.Count);
        Pause(false); Focus(false);
        OrderFeedback.Accepted(Spawn(), Vector3.one);
        Assert.AreEqual(0, view.ActiveEffects.Count);
        Focus(true);
        Time.timeScale = 0f;
        OrderFeedback.Accepted(Spawn(), Vector3.one);
        Assert.AreEqual(0, view.ActiveEffects.Count);
        Time.timeScale = timeScale;
        OrderFeedback.Accepted(Spawn(), Vector3.one);
        Assert.AreEqual(1, view.ActiveEffects.Count);
    }

    [UnityTest] public IEnumerator DisabledManagerRejectsAndDestroyLeavesNoRenderersOrMaterial()
    {
        OrderFeedback.Accepted(Spawn(), Vector3.one);
        view.enabled = false;
        Assert.AreEqual(0, view.ActiveEffects.Count);
        OrderFeedback.Accepted(Spawn(), Vector3.one);
        Assert.AreEqual(0, view.ActiveEffects.Count);
        view.enabled = true;
        Assert.AreEqual(0, view.ActiveEffects.Count);
        OrderFeedback.Accepted(Spawn(), Vector3.one);
        Assert.AreEqual(1, view.ActiveEffects.Count);
        Object.Destroy(view.gameObject);
        yield return null;
        Assert.AreEqual(0, Object.FindObjectsOfType<LineRenderer>().Length);
        Assert.IsTrue(OrderFeedbackView.Instance == null);
        foreach (var m in Resources.FindObjectsOfTypeAll<Material>()) Assert.AreNotEqual("OrderFeedbackMat", m.name);
    }
}
