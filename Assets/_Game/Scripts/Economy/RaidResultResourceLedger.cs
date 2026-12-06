using System;
using System.Collections.Generic;

namespace MedievalRTS.Economy
{
    // Completed-battle balances only. This intentionally does not infer raid losses.
    public sealed class RaidResultResourceLedger
    {
        public bool IsAvailable { get; }
        public string DisplayText { get; }

        private RaidResultResourceLedger(bool isAvailable, string displayText)
        {
            IsAvailable = isAvailable;
            DisplayText = displayText;
        }

        public static RaidResultResourceLedger Create(
            ResourceWallet walletBefore,
            ResourceWallet walletAfter,
            ResourceWallet storedBefore,
            ResourceWallet storedAfter)
        {
            if (walletBefore == null || walletAfter == null || storedBefore == null || storedAfter == null)
                return new RaidResultResourceLedger(false, "Actual battle resource record: unavailable.");

            var lines = new List<string> { "Actual battle resource change" };
            bool hasObservedValue = AppendRows(lines, "Wallet", walletBefore, walletAfter);
            hasObservedValue |= AppendRows(lines, "Stored", storedBefore, storedAfter);
            if (!hasObservedValue)
                lines.Add("No observed resource balance changed.");

            return new RaidResultResourceLedger(true, string.Join("\n", lines));
        }

        private static bool AppendRows(List<string> lines, string label, ResourceWallet before, ResourceWallet after)
        {
            bool hasObservedValue = false;
            foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
            {
                int beforeValue = before.Get(type);
                int afterValue = after.Get(type);
                if (beforeValue == 0 && afterValue == 0) continue;

                int delta = afterValue - beforeValue;
                string signedDelta = delta >= 0 ? $"+{delta}" : delta.ToString();
                lines.Add($"{label} {type}: {beforeValue} {signedDelta} = {afterValue}");
                hasObservedValue = true;
            }
            return hasObservedValue;
        }
    }
}
