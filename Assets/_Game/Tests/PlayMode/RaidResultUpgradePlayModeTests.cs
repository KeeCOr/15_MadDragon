using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using MedievalRTS.Economy;
using MedievalRTS.Testing;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class RaidResultUpgradePlayModeTests
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    TestBootstrap boot;
    object Get(string name) => typeof(TestBootstrap).GetField(name, Private).GetValue(boot);
    void Set(string name, object value) => typeof(TestBootstrap).GetField(name, Private).SetValue(boot, value);
    void Call(string name, params object[] args) => typeof(TestBootstrap).GetMethod(name, Private).Invoke(boot, args);
    object CallResult(string name, params object[] args) => typeof(TestBootstrap).GetMethod(name, Private).Invoke(boot, args);

    [UnitySetUp] public IEnumerator Load()
    {
        AudioListener.volume = 0; Time.timeScale = 1;
        yield return SceneManager.LoadSceneAsync("05_TestBattle"); yield return null;
        boot = Object.FindObjectOfType<TestBootstrap>(); Assert.NotNull(boot);
    }

    [UnityTearDown] public IEnumerator Cleanup()
    {
        Time.timeScale = 1;
        var empty = SceneManager.CreateScene("Result upgrade cleanup"); SceneManager.SetActiveScene(empty);
        var battle = SceneManager.GetSceneByName("05_TestBattle");
        if (battle.IsValid()) yield return SceneManager.UnloadSceneAsync(battle);
    }

    [UnityTest] public IEnumerator VictoryKeepsActualRewardsSeparateFromAssumedFutureLoss()
    { AssertResult(true); yield break; }

    [UnityTest] public IEnumerator DefeatDoesNotPresentForecastAsSettledLoss()
    { AssertResult(false); yield break; }

    [UnityTest] public IEnumerator CompletedBattleShowsObservedBalancesWithoutInventingLosses()
    {
        var storage = (ResourceStorageSystem)Get("_resourceStorage");
        storage.Stored.Clear(); storage.Stored.Add(ResourceType.Gold, 20);
        Set("_gold", 100); Set("_valor", 7); Call("SyncOwnedResources");

        // This focused presentation fixture must not append to MetricsFlowTests' shared JSONL run history.
        Set("_metrics", null);
        Call("EnterBattle");

        // Controlled post-snapshot facts: the result must show these balances, not infer a loss.
        Set("_gold", 130); Set("_valor", 4);
        storage.Stored.Clear(); storage.Stored.Add(ResourceType.Gold, 25);
        Call("EndGame", false, "ledger fixture");

        var result = (Text)Get("_resultStatsText");
        var body = result.text;
        StringAssert.Contains("Actual battle resource change", body);
        StringAssert.Contains("Wallet Gold: 100 +30 = 130", body);
        StringAssert.Contains("Wallet Honor: 7 -3 = 4", body);
        StringAssert.Contains("Stored Gold: 20 +5 = 25", body);
        StringAssert.Contains("Battle losses: not recorded", body);
        StringAssert.Contains("Next raid forecast", body);
        StringAssert.DoesNotContain("Actual battle resource record: unavailable.", body);
        Assert.LessOrEqual(result.preferredHeight, ((RectTransform)result.transform).rect.height + 1f,
            "The completed-battle ledger must fit in the result panel.");
        yield break;
    }

    [UnityTest] public IEnumerator ResultPresentationUsesDetachedSnapshotsWithoutChangingLiveWalletOrForecast()
    {
        var storage = (ResourceStorageSystem)Get("_resourceStorage");
        storage.Stored.Clear(); storage.Stored.Add(ResourceType.Gold, 20);
        Set("_gold", 100); Set("_valor", 7); Call("SyncOwnedResources");
        Set("_metrics", null);

        Call("EnterBattle");
        Set("_gold", 130); Set("_valor", 4);
        storage.Stored.Clear(); storage.Stored.Add(ResourceType.Gold, 25);

        var owned = (ResourceWallet)Get("_ownedResources");
        var ownedBeforeResult = WalletSignature(owned);
        var storedBeforeResult = WalletSignature(storage.Stored);
        var goldBeforeResult = (int)Get("_gold");
        var valorBeforeResult = (int)Get("_valor");
        var forecastBeforeResult = ForecastSignature((RaidForecast)CallResult("BuildCurrentRaidForecast"));

        Call("EndGame", false, "display-only ledger fixture");

        Assert.AreEqual(ownedBeforeResult, WalletSignature((ResourceWallet)Get("_ownedResources")),
            "Result presentation must not synchronize or otherwise mutate the live wallet.");
        Assert.AreEqual(storedBeforeResult, WalletSignature(storage.Stored),
            "Result presentation must not mutate stored resources.");
        Assert.AreEqual(goldBeforeResult, Get("_gold"));
        Assert.AreEqual(valorBeforeResult, Get("_valor"));
        Assert.AreEqual(forecastBeforeResult, ForecastSignature((RaidForecast)CallResult("BuildCurrentRaidForecast")),
            "The result ledger must not change the forecast input or output.");

        var body = ((Text)Get("_resultStatsText")).text;
        StringAssert.Contains("Wallet Gold: 100 +30 = 130", body);
        StringAssert.Contains("Wallet Honor: 7 -3 = 4", body);
        StringAssert.Contains("Stored Gold: 20 +5 = 25", body);
        yield break;
    }

    [UnityTest] public IEnumerator ResultPanelUsesControlled20By9CanvasScalerFixtureAndBounds()
    {
        var storage = (ResourceStorageSystem)Get("_resourceStorage");
        storage.Stored.Clear(); storage.Stored.Add(ResourceType.Gold, 20);
        Set("_gold", 100); Set("_valor", 7); Call("SyncOwnedResources");
        Set("_metrics", null);
        Call("EnterBattle");
        Set("_gold", 130); Set("_valor", 4);
        storage.Stored.Clear(); storage.Stored.Add(ResourceType.Gold, 25);
        Call("EndGame", false, "20:9 layout fixture");

        var productionCanvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        var productionScaler = productionCanvas.GetComponent<CanvasScaler>();
        var fixture = new GameObject("Controlled 20x9 canvas", typeof(Canvas), typeof(ControlledCanvasScaler));
        var fixtureCanvas = fixture.GetComponent<Canvas>();
        fixtureCanvas.renderMode = RenderMode.WorldSpace;
        var fixtureScaler = fixture.GetComponent<ControlledCanvasScaler>();
        fixtureScaler.uiScaleMode = productionScaler.uiScaleMode;
        fixtureScaler.referenceResolution = productionScaler.referenceResolution;
        fixtureScaler.screenMatchMode = productionScaler.screenMatchMode;
        fixtureScaler.matchWidthOrHeight = productionScaler.matchWidthOrHeight;
        fixtureScaler.ApplyDisplaySize(new Vector2(1280, 576));

        Assert.AreEqual(new Vector2(1280, 576), fixtureScaler.ControlledDisplaySize);
        Assert.AreEqual(Mathf.Sqrt(0.8f), fixtureScaler.CalculatedScaleFactor, 0.001f,
            "The controlled fixture must reproduce production MatchWidthOrHeight=0.5 at 20:9.");
        Assert.AreEqual(fixtureScaler.CalculatedScaleFactor, fixtureCanvas.scaleFactor, 0.001f);

        var canvasRoot = fixtureCanvas.GetComponent<RectTransform>();
        Assert.AreEqual(fixtureScaler.LogicalCanvasSize.x, canvasRoot.rect.width, 0.5f);
        Assert.AreEqual(fixtureScaler.LogicalCanvasSize.y, canvasRoot.rect.height, 0.5f);
        Assert.AreEqual(1280f, canvasRoot.rect.width * fixtureCanvas.scaleFactor, 0.5f,
            "The actual fixture Canvas width must resolve to the controlled 1280px display width.");
        Assert.AreEqual(576f, canvasRoot.rect.height * fixtureCanvas.scaleFactor, 0.5f,
            "The actual fixture Canvas height must resolve to the controlled 576px display height.");

        var sourcePanel = productionCanvas.transform.Find("ResultPanel").gameObject;
        var panel = Object.Instantiate(sourcePanel, fixture.transform, false).GetComponent<RectTransform>();
        Canvas.ForceUpdateCanvases();
        AssertInsideCanvas(panel, canvasRoot, "result panel");
        foreach (var button in panel.GetComponentsInChildren<Button>(true))
        {
            if (!button.gameObject.activeInHierarchy) continue;
            AssertInsideCanvas(button.GetComponent<RectTransform>(), canvasRoot, "result button " + button.name);
        }

        foreach (var text in panel.GetComponentsInChildren<Text>(true))
        {
            if (!text.gameObject.activeInHierarchy) continue;
            AssertInsideCanvas(text.rectTransform, canvasRoot, "result text " + text.name);
            Assert.LessOrEqual(text.preferredHeight, text.rectTransform.rect.height + 1f,
                "Result text clipped at 20:9: " + text.name);
        }

        Object.Destroy(fixture);
        yield return null;
    }

    void AssertResult(bool victory)
    {
        // Controlled fixture: terminal presentation and wallet invariance, not a natural battle win.
        Set("_earnedGold", 80); Set("_earnedValor", 3); Set("_destroyedBuildings", 2);
        var storage = (ResourceStorageSystem)Get("_resourceStorage");
        storage.Stored.Clear(); storage.Stored.Add(ResourceType.Gold, 1200);
        var owned = (ResourceWallet)Get("_ownedResources");
        int gold = owned.Get(ResourceType.Gold), stored = storage.Stored.Get(ResourceType.Gold);
        Call("EndGame", victory, "controlled result fixture");
        var body = ((Text)Get("_resultStatsText")).text;
        StringAssert.Contains(victory ? "Victory" : "Defeat", ((Text)Get("_resultText")).text);
        StringAssert.Contains("Earned gold: +80G", body);
        StringAssert.Contains("Earned valor: +3", body);
        StringAssert.Contains("Battle losses: not recorded", body);
        StringAssert.Contains("Next raid forecast", body);
        StringAssert.Contains("Assumption: clear defeat", body);
        StringAssert.Contains("Estimated", body);
        StringAssert.DoesNotContain("resources lost:", body);
        Assert.AreEqual(gold, owned.Get(ResourceType.Gold));
        Assert.AreEqual(stored, storage.Stored.Get(ResourceType.Gold));
    }

    [UnityTest] public IEnumerator UnimplementedDefenseUpgradeCannotSpendEvenThroughDirectCallback()
    {
        Set("_valor", 5); Call("RefreshUpgradeBtns");
        var button = GameObject.Find("Canvas").transform.Find("UpgradePanel/Upg3").GetComponent<Button>();
        Assert.IsFalse(button.interactable, "An upgrade without an effect must stay unavailable even when affordable.");
        StringAssert.Contains("구매 불가", button.GetComponentInChildren<Text>().text);
        button.onClick.Invoke(); // UnityEvent can be invoked directly even when the button is disabled.
        Assert.AreEqual(5, Get("_valor"));
        yield break;
    }

    [UnityTest] public IEnumerator InsufficientValorDoesNotCommitWorkingUpgrade()
    {
        Set("_valor", 0); float before = (float)Get("_dmgMult");
        Call("TryUpgrade", 2);
        Assert.AreEqual(0, Get("_valor")); Assert.AreEqual(before, Get("_dmgMult"));
        yield break;
    }

    [UnityTest] public IEnumerator ExistingUnlockAndAttackTrainingStillApplyExactEffectsAndCosts()
    {
        Set("_valor", 5); float before = (float)Get("_dmgMult");
        Call("TryUpgrade", 0); Call("TryUpgrade", 1); Call("TryUpgrade", 2);
        var unlocked = (HashSet<int>)Get("_unlocked");
        Assert.IsTrue(unlocked.Contains(4)); Assert.IsTrue(unlocked.Contains(5));
        Assert.AreEqual(1, Get("_valor")); Assert.AreEqual(before + .3f, (float)Get("_dmgMult"), .0001f);
        yield break;
    }

    [UnityTest] public IEnumerator InvalidUpgradeIndicesDoNotSpendOrThrow()
    {
        Set("_valor", 5); Call("TryUpgrade", -1); Call("TryUpgrade", 4);
        Assert.AreEqual(5, Get("_valor")); yield break;
    }

    static string WalletSignature(ResourceWallet wallet)
    {
        var entries = new List<string>();
        foreach (ResourceType type in System.Enum.GetValues(typeof(ResourceType)))
            entries.Add(type + ":" + wallet.Get(type));
        return string.Join("|", entries);
    }

    static string ForecastSignature(RaidForecast forecast)
    {
        if (forecast == null) return "<null>";
        return forecast.Outcome + "|" + forecast.ProtectionRate + "|" +
            WalletSignature(forecast.StoredLoss) + "|" + WalletSignature(forecast.OwnedLoss);
    }

    static void AssertInsideCanvas(RectTransform rectTransform, RectTransform canvasRectTransform, string description)
    {
        var corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);
        var canvasRect = canvasRectTransform.rect;
        foreach (var corner in corners)
        {
            var local = canvasRectTransform.InverseTransformPoint(corner);
            Assert.GreaterOrEqual(local.x, canvasRect.xMin - 1f, description + " left");
            Assert.GreaterOrEqual(local.y, canvasRect.yMin - 1f, description + " bottom");
            Assert.LessOrEqual(local.x, canvasRect.xMax + 1f, description + " right");
            Assert.LessOrEqual(local.y, canvasRect.yMax + 1f, description + " top");
        }
    }

    private sealed class ControlledCanvasScaler : CanvasScaler
    {
        public Vector2 ControlledDisplaySize { get; private set; } = new Vector2(1280, 720);
        public float CalculatedScaleFactor { get; private set; } = 1f;
        public Vector2 LogicalCanvasSize { get; private set; } = new Vector2(1280, 720);

        public void ApplyDisplaySize(Vector2 displaySize)
        {
            ControlledDisplaySize = displaySize;
            Handle();
            ((RectTransform)transform).sizeDelta = LogicalCanvasSize;
        }

        protected override void Handle()
        {
            if (uiScaleMode == ScaleMode.ScaleWithScreenSize) HandleScaleWithScreenSize();
            else base.Handle();
        }

        protected override void HandleScaleWithScreenSize()
        {
            var logWidth = Mathf.Log(ControlledDisplaySize.x / referenceResolution.x, 2f);
            var logHeight = Mathf.Log(ControlledDisplaySize.y / referenceResolution.y, 2f);
            CalculatedScaleFactor = Mathf.Pow(2f, Mathf.Lerp(logWidth, logHeight, matchWidthOrHeight));
            LogicalCanvasSize = ControlledDisplaySize / CalculatedScaleFactor;
            SetScaleFactor(CalculatedScaleFactor);
            SetReferencePixelsPerUnit(referencePixelsPerUnit);
        }
    }
}
