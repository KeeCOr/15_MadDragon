using NUnit.Framework;
using MedievalRTS.Economy;

public class RaidResultSummaryModelTests
{
    [Test]
    public void ZeroLossForecastDoesNotClaimAnActualDefenseSuccess()
    {
        var forecast = RaidLossCalculator.Calculate(new ResourceWallet(), new ResourceWallet(), RaidOutcome.DefenseSuccess, 0.35f);

        var summary = RaidResultSummaryModel.Create(forecast);

        Assert.IsTrue(summary.IsDefenseSuccess);
        Assert.AreEqual("Assumption: defense holds", summary.OutcomeLabel);
        Assert.AreEqual("Headquarters protection: 35%", summary.ProtectionLabel);
        Assert.AreEqual("Estimated stored loss: 0", summary.StoredLossText);
        Assert.AreEqual("Estimated wallet loss: 0", summary.OwnedLossText);
        Assert.AreEqual("Estimated total loss: 0", summary.TotalLossText);
        StringAssert.Contains("If defense holds", summary.NextActionHint);
        StringAssert.DoesNotContain("No resources lost", summary.NextActionHint);
    }

    [Test]
    public void NarrowFailureSeparatesStoredAndWalletLossesForFastReading()
    {
        var stored = new ResourceWallet();
        var owned = new ResourceWallet();
        stored.Add(ResourceType.Gold, 1200);
        owned.Add(ResourceType.Gold, 8000);
        var forecast = RaidLossCalculator.Calculate(stored, owned, RaidOutcome.NarrowFailure, 0.35f);

        var summary = RaidResultSummaryModel.Create(forecast);

        Assert.IsFalse(summary.IsDefenseSuccess);
        Assert.AreEqual("Assumption: narrow breach", summary.OutcomeLabel);
        Assert.AreEqual("Estimated stored loss: Gold 234", summary.StoredLossText);
        Assert.AreEqual("Estimated wallet loss: Gold 260", summary.OwnedLossText);
        Assert.AreEqual("Estimated total loss: 494", summary.TotalLossText);
        StringAssert.Contains("Compare", summary.NextActionHint);
    }

    [Test]
    public void HeadquartersDestroyedWarnsThePlayerToRebuildCoreDefense()
    {
        var stored = new ResourceWallet();
        var owned = new ResourceWallet();
        stored.Add(ResourceType.Gold, 1200);
        stored.Add(ResourceType.Honor, 100);
        owned.Add(ResourceType.Gold, 8000);
        var forecast = RaidLossCalculator.Calculate(stored, owned, RaidOutcome.HeadquartersDestroyed, 0.0f);

        var summary = RaidResultSummaryModel.Create(forecast);

        Assert.AreEqual("Assumption: headquarters destroyed", summary.OutcomeLabel);
        Assert.AreEqual("Estimated stored loss: Gold 1200, Honor 100", summary.StoredLossText);
        Assert.AreEqual("Estimated wallet loss: Gold 1600", summary.OwnedLossText);
        Assert.AreEqual("Estimated total loss: 2900", summary.TotalLossText);
        StringAssert.Contains("Compare", summary.NextActionHint);
    }

    [TestCase(RaidOutcome.NarrowFailure)]
    [TestCase(RaidOutcome.ClearFailure)]
    [TestCase(RaidOutcome.HeadquartersDestroyed)]
    public void ForecastHintDoesNotRecommendUnimplementedHeadquartersUpgrade(RaidOutcome outcome)
    {
        var stored = new ResourceWallet(); stored.Add(ResourceType.Gold, 100);
        var summary = RaidResultSummaryModel.Create(
            RaidLossCalculator.Calculate(stored, new ResourceWallet(), outcome, .1f));
        StringAssert.Contains("Compare", summary.NextActionHint);
        StringAssert.DoesNotContain("Headquarters protection", summary.NextActionHint);
    }
}
