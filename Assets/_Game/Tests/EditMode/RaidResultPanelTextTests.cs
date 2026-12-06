using NUnit.Framework;
using MedievalRTS.Economy;

public class RaidResultPanelTextTests
{
    [Test]
    public void CreatesReadableVictoryTitleWithTrimmedReason()
    {
        var summary = RaidResultSummaryModel.Create(
            RaidLossCalculator.Calculate(new ResourceWallet(), new ResourceWallet(), RaidOutcome.DefenseSuccess, 0.35f));

        var panel = RaidResultPanelText.Create(true, "  Defense held  ", 0, 80, 1, summary);

        Assert.AreEqual("Victory\nDefense held", panel.Title);
        StringAssert.Contains("Earned gold: +80G", panel.Body);
        StringAssert.Contains("Battle losses: not recorded", panel.Body);
        StringAssert.Contains("Next raid forecast", panel.Body);
        StringAssert.Contains("Assumption: defense holds", panel.Body);
        StringAssert.Contains("Estimated total loss: 0", panel.Body);
        StringAssert.DoesNotContain("No resources lost", panel.Body);
    }

    [Test]
    public void ShowsRaidLossBreakdownAndHintInBody()
    {
        var stored = new ResourceWallet();
        var owned = new ResourceWallet();
        stored.Add(ResourceType.Gold, 1200);
        owned.Add(ResourceType.Gold, 8000);
        var summary = RaidResultSummaryModel.Create(
            RaidLossCalculator.Calculate(stored, owned, RaidOutcome.NarrowFailure, 0.35f));

        var panel = RaidResultPanelText.Create(false, "Castle breached", 2, 150, 3, summary);

        StringAssert.Contains("Defeat", panel.Title);
        StringAssert.Contains("Destroyed buildings: 2", panel.Body);
        StringAssert.Contains("Estimated stored loss: Gold 234", panel.Body);
        StringAssert.Contains("Estimated wallet loss: Gold 260", panel.Body);
        StringAssert.Contains("Compare", panel.Body);
    }

    [Test]
    public void ClampsNegativeRewardsAndFallsBackWhenSummaryIsMissing()
    {
        var panel = RaidResultPanelText.Create(false, "", -4, -30, -2, null);

        Assert.AreEqual("Defeat\nBattle ended", panel.Title);
        StringAssert.Contains("Destroyed buildings: 0", panel.Body);
        StringAssert.Contains("Earned gold: +0G", panel.Body);
        StringAssert.Contains("Earned valor: +0", panel.Body);
        StringAssert.Contains("no defense forecast available", panel.Body);
        StringAssert.Contains("Battle losses: not recorded", panel.Body);
    }

    [Test]
    public void KeepsActualResourceLedgerSeparateFromRewardsAndNextRaidForecast()
    {
        var walletBefore = new ResourceWallet(); walletBefore.Add(ResourceType.Gold, 100);
        var walletAfter = new ResourceWallet(); walletAfter.Add(ResourceType.Gold, 140);
        var storedBefore = new ResourceWallet(); storedBefore.Add(ResourceType.Gold, 20);
        var storedAfter = new ResourceWallet(); storedAfter.Add(ResourceType.Gold, 25);
        var ledger = RaidResultResourceLedger.Create(walletBefore, walletAfter, storedBefore, storedAfter);
        var panel = RaidResultPanelText.Create(true, "Result", 1, 40, 0, null, ledger);

        StringAssert.Contains("Earned gold: +40G", panel.Body);
        StringAssert.Contains("Actual battle resource change", panel.Body);
        StringAssert.Contains("Wallet Gold: 100 +40 = 140", panel.Body);
        StringAssert.Contains("Stored Gold: 20 +5 = 25", panel.Body);
        StringAssert.Contains("Battle losses: not recorded", panel.Body);
        StringAssert.Contains("Next raid forecast", panel.Body);
        StringAssert.DoesNotContain("Estimated", ledger.DisplayText);
    }
}
