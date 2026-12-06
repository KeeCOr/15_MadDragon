using NUnit.Framework;
using MedievalRTS.Economy;

public class RaidResultResourceLedgerTests
{
    [Test]
    public void WritesObservedWalletAndStoredAmountsAsBeforeSignedDeltaAfter()
    {
        var walletBefore = new ResourceWallet();
        walletBefore.Add(ResourceType.Gold, 100);
        walletBefore.Add(ResourceType.Honor, 7);
        var walletAfter = new ResourceWallet();
        walletAfter.Add(ResourceType.Gold, 130);
        walletAfter.Add(ResourceType.Honor, 4);
        var storedBefore = new ResourceWallet();
        storedBefore.Add(ResourceType.Gold, 20);
        var storedAfter = new ResourceWallet();
        storedAfter.Add(ResourceType.Gold, 25);

        var ledger = RaidResultResourceLedger.Create(walletBefore, walletAfter, storedBefore, storedAfter);

        Assert.IsTrue(ledger.IsAvailable);
        StringAssert.Contains("Actual battle resource change", ledger.DisplayText);
        StringAssert.Contains("Wallet Gold: 100 +30 = 130", ledger.DisplayText);
        StringAssert.Contains("Wallet Honor: 7 -3 = 4", ledger.DisplayText);
        StringAssert.Contains("Stored Gold: 20 +5 = 25", ledger.DisplayText);
        StringAssert.DoesNotContain("Estimated", ledger.DisplayText);
    }

    [Test]
    public void DoesNotInventAZeroRecordWhenAnySnapshotIsMissing()
    {
        var ledger = RaidResultResourceLedger.Create(null, new ResourceWallet(), new ResourceWallet(), new ResourceWallet());

        Assert.IsFalse(ledger.IsAvailable);
        Assert.AreEqual("Actual battle resource record: unavailable.", ledger.DisplayText);
    }
}
