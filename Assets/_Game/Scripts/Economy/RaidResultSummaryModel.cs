using System;
using System.Linq;

namespace MedievalRTS.Economy
{
    public sealed class RaidResultSummary
    {
        public string OutcomeLabel { get; }
        public string ProtectionLabel { get; }
        public string StoredLossText { get; }
        public string OwnedLossText { get; }
        public string TotalLossText { get; }
        public string NextActionHint { get; }
        public bool IsDefenseSuccess { get; }

        public RaidResultSummary(
            string outcomeLabel,
            string protectionLabel,
            string storedLossText,
            string ownedLossText,
            string totalLossText,
            string nextActionHint,
            bool isDefenseSuccess)
        {
            OutcomeLabel = outcomeLabel;
            ProtectionLabel = protectionLabel;
            StoredLossText = storedLossText;
            OwnedLossText = ownedLossText;
            TotalLossText = totalLossText;
            NextActionHint = nextActionHint;
            IsDefenseSuccess = isDefenseSuccess;
        }
    }

    public static class RaidResultSummaryModel
    {
        public static RaidResultSummary Create(RaidForecast forecast)
        {
            if (forecast == null) throw new ArgumentNullException(nameof(forecast));

            int storedTotal = Total(forecast.StoredLoss);
            int ownedTotal = Total(forecast.OwnedLoss);
            int total = storedTotal + ownedTotal;

            return new RaidResultSummary(
                FormatOutcome(forecast.Outcome),
                $"Headquarters protection: {Math.Round(forecast.ProtectionRate * 100f)}%",
                $"Estimated stored loss: {FormatWallet(forecast.StoredLoss)}",
                $"Estimated wallet loss: {FormatWallet(forecast.OwnedLoss)}",
                $"Estimated total loss: {total}",
                FormatHint(forecast.Outcome),
                forecast.Outcome == RaidOutcome.DefenseSuccess);
        }

        private static string FormatOutcome(RaidOutcome outcome)
        {
            return outcome switch
            {
                RaidOutcome.DefenseSuccess => "Assumption: defense holds",
                RaidOutcome.NarrowFailure => "Assumption: narrow breach",
                RaidOutcome.ClearFailure => "Assumption: clear defeat",
                RaidOutcome.HeadquartersDestroyed => "Assumption: headquarters destroyed",
                _ => "Assumption: unspecified raid outcome"
            };
        }

        private static string FormatHint(RaidOutcome outcome)
        {
            return outcome switch
            {
                RaidOutcome.DefenseSuccess => "If defense holds, estimated loss is zero.",
                RaidOutcome.NarrowFailure => "Compare estimated stored and wallet loss before the next raid.",
                RaidOutcome.ClearFailure => "Compare estimated stored and wallet loss before the next raid.",
                RaidOutcome.HeadquartersDestroyed => "Compare estimated stored and wallet loss before the next raid.",
                _ => "Review the forecast assumptions before starting the next battle."
            };
        }

        private static string FormatWallet(ResourceWallet wallet)
        {
            if (wallet == null) return "0";

            var parts = Enum.GetValues(typeof(ResourceType))
                .Cast<ResourceType>()
                .Where(type => wallet.Get(type) > 0)
                .Select(type => $"{type} {wallet.Get(type)}")
                .ToArray();

            return parts.Length == 0 ? "0" : string.Join(", ", parts);
        }

        private static int Total(ResourceWallet wallet)
        {
            if (wallet == null) return 0;

            return Enum.GetValues(typeof(ResourceType))
                .Cast<ResourceType>()
                .Sum(type => wallet.Get(type));
        }
    }
}
