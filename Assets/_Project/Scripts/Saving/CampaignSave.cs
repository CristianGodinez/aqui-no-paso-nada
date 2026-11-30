using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquiNoPasoNada.Saving
{
    [Serializable]
    public sealed class PendingReward
    {
        public string contractId;
        public List<string> bonusIds = new List<string>();
    }

    [Serializable]
    public sealed class CampaignSave
    {
        public const int CurrentVersion = 2;
        public int version = CurrentVersion;
        public string profileId="legacy";
        public int balance;
        public List<string> completedContracts = new List<string>();
        public List<string> unlockedContracts = new List<string>();
        public List<string> rewardedContracts = new List<string>();
        public List<string> purchasedUpgrades = new List<string>();
        public List<string> unlockedMessages = new List<string>();
        public List<string> claimedBonuses = new List<string>();
        public List<PendingReward> pendingRewards = new List<PendingReward>();
        public CampaignSave Copy() => JsonUtility.FromJson<CampaignSave>(JsonUtility.ToJson(this));
    }
}
