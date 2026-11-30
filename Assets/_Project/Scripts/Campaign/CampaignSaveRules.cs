using System;
using System.Collections.Generic;
using System.Linq;
using AquiNoPasoNada.Saving;

namespace AquiNoPasoNada.Campaign
{
    internal static class CampaignSaveRules
    {
        public static CampaignSave Normalize(CampaignSave source, CampaignCatalog catalog)
        {
            CampaignSave data = source ?? new CampaignSave();
            if(string.IsNullOrEmpty(data.profileId) || !System.Text.RegularExpressions.Regex.IsMatch(data.profileId,"^[A-Za-z0-9_-]{1,100}$")) data.profileId="legacy";
            string[] contracts = catalog.Contracts.Where(item => item != null).Select(item => item.Identifier).ToArray();
            data.balance = Math.Max(0, data.balance);
            data.completedContracts = Clean(data.completedContracts, contracts);
            data.rewardedContracts = Clean(data.rewardedContracts, contracts);
            data.unlockedContracts = Clean(data.unlockedContracts, contracts);
            data.purchasedUpgrades = Clean(data.purchasedUpgrades, catalog.Upgrades.Where(item => item != null).Select(item => item.Identifier));
            foreach(UpgradeDefinition item in catalog.Upgrades.Where(item=>item!=null).OrderBy(item=>item.Level))
                if(!string.IsNullOrEmpty(item.PreviousUpgrade) && !data.purchasedUpgrades.Contains(item.PreviousUpgrade)) data.purchasedUpgrades.Remove(item.Identifier);
            data.unlockedMessages = Clean(data.unlockedMessages, catalog.Messages.Where(item => item != null).Select(item => item.Identifier));
            data.claimedBonuses = (data.claimedBonuses ?? new List<string>()).Where(item => !string.IsNullOrWhiteSpace(item)).Distinct().ToList();
            if (data.version < CampaignSave.CurrentVersion)
                data.rewardedContracts = data.rewardedContracts.Union(data.completedContracts).ToList();
            data.completedContracts = data.completedContracts.Union(data.rewardedContracts).ToList();
            data.unlockedContracts = data.unlockedContracts.Where(id => catalog.Contract(id).InitiallyUnlocked ||
                (!string.IsNullOrEmpty(catalog.Contract(id).Prerequisite) && data.completedContracts.Contains(catalog.Contract(id).Prerequisite))).ToList();
            data.pendingRewards = (data.pendingRewards ?? new List<PendingReward>())
                .Where(item => item != null && data.completedContracts.Contains(item.contractId) && !data.rewardedContracts.Contains(item.contractId))
                .GroupBy(item => item.contractId).Select(group => group.First()).ToList();
            foreach (PendingReward pending in data.pendingRewards)
            {
                ContractDefinition job = catalog.Contract(pending.contractId);
                pending.bonusIds = Clean(pending.bonusIds, job.BonusIdentifiers).Take(job.MaximumBonuses).ToList();
            }
            foreach (ContractDefinition job in catalog.Contracts)
                if (job != null && (job.InitiallyUnlocked || (!string.IsNullOrEmpty(job.Prerequisite) && data.completedContracts.Contains(job.Prerequisite))) &&
                    !data.unlockedContracts.Contains(job.Identifier)) data.unlockedContracts.Add(job.Identifier);
            foreach (BusinessMessage text in catalog.Messages)
                if (text != null && (string.IsNullOrEmpty(text.RequiredContract) || data.completedContracts.Contains(text.RequiredContract)) &&
                    !data.unlockedMessages.Contains(text.Identifier)) data.unlockedMessages.Add(text.Identifier);
            data.version = CampaignSave.CurrentVersion;
            return data;
        }
        private static List<string> Clean(IEnumerable<string> input, IEnumerable<string> valid)
        {
            var allowed = new HashSet<string>(valid);
            return (input ?? Array.Empty<string>()).Where(item => item != null && allowed.Contains(item)).Distinct().ToList();
        }
    }
}
