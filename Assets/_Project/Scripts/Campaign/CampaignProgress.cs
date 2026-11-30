using System;
using System.Collections.Generic;
using System.Linq;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.Tools;

namespace AquiNoPasoNada.Campaign
{
    public readonly struct CampaignResult
    {
        public bool Success { get; }
        public int Amount { get; }
        public string Message { get; }
        public CampaignResult(bool success, string message, int amount = 0) { Success = success; Message = message; Amount = amount; }
    }

    public sealed class CampaignProgress
    {
        private readonly CampaignCatalog catalog;
        private readonly ICampaignStore store;
        private CampaignSave state;
        private bool futureVersion;
        public event Action Changed;
        public int Balance => state.balance;
        public string LoadNotice { get; }
        public bool HasSave { get; private set; }
        public bool CanWrite => !futureVersion;
        public CampaignSave Snapshot => state.Copy();
        public string ProfileId=>state.profileId;
        public CampaignProgress(CampaignCatalog data, ICampaignStore storage)
        {
            catalog = data ?? throw new ArgumentNullException(nameof(data));
            store = storage ?? throw new ArgumentNullException(nameof(storage));
            state = store.Load(out string notice, out bool existing, out futureVersion);
            LoadNotice = notice; HasSave = existing;
            state = CampaignSaveRules.Normalize(state, catalog);
        }
        public bool IsCompleted(string id) => state.completedContracts.Contains(id);
        public bool IsUnlocked(string id) => state.unlockedContracts.Contains(id);
        public bool IsPaid(string id) => state.rewardedContracts.Contains(id);
        public bool Owns(string id) => state.purchasedUpgrades.Contains(id);
        public bool HasMessage(string id) => state.unlockedMessages.Contains(id);
        public bool CanPlay(string id) => catalog.Contract(id) is ContractDefinition job && job.HasScene && IsUnlocked(id) && CanWrite;
        public UpgradeDefinition CurrentUpgrade(UpgradeBranch branch)=>catalog.Upgrades.Where(item=>item!=null && item.Branch==branch && Owns(item.Identifier)).OrderByDescending(item=>item.Level).FirstOrDefault();
        public int UpgradeLevel(UpgradeBranch branch)=>CurrentUpgrade(branch)?.Level??0;
        public UpgradeDefinition NextUpgrade(UpgradeBranch branch)
        {
            int next=UpgradeLevel(branch)+1;
            return catalog.Upgrades.FirstOrDefault(item=>item!=null && item.Branch==branch && item.Level==next);
        }
        private static UpgradeBranch BranchFor(ToolKind kind)=>kind==ToolKind.Sponge?UpgradeBranch.Sponge:kind==ToolKind.Mop?UpgradeBranch.Mop:UpgradeBranch.Bag;
        public float CleaningMultiplier(ToolKind kind)
        {
            return CurrentUpgrade(BranchFor(kind))?.SpeedMultiplier??1f;
        }
        public float CleaningRadiusMultiplier(ToolKind kind)
        {
            return CurrentUpgrade(BranchFor(kind))?.RadiusMultiplier??1f;
        }
        public string UpgradedToolName(ToolKind kind)
        {
            return CurrentUpgrade(BranchFor(kind))?.Title;
        }
        public int PendingAmount(string id)
        {
            ContractDefinition job = catalog.Contract(id);
            PendingReward pending = state.pendingRewards.FirstOrDefault(item => item.contractId == id);
            return job == null || pending == null || IsPaid(id) ? 0 : job.BaseReward + pending.bonusIds.Count * job.BonusReward;
        }
        public CampaignResult NewGame() => Commit(CampaignSaveRules.Normalize(new CampaignSave{profileId=Guid.NewGuid().ToString("N")}, catalog), "Partida nueva guardada.", 0, true);
        public CampaignResult Complete(string id, IEnumerable<string> bonuses)
        {
            if (!CanPlay(id)) return new CampaignResult(false, "Contrato no disponible.");
            if (IsCompleted(id)) return new CampaignResult(true, "Misión repetida: sin recompensa adicional.");
            CampaignSave next = state.Copy();
            ContractDefinition job = catalog.Contract(id);
            next.completedContracts.Add(id);
            next.pendingRewards.Add(new PendingReward { contractId = id, bonusIds = (bonuses ?? Array.Empty<string>())
                .Where(value => job.BonusIdentifiers.Contains(value)).Distinct().Take(job.MaximumBonuses).ToList() });
            next = CampaignSaveRules.Normalize(next, catalog);
            return Commit(next, "Contrato terminado. El pago está pendiente de cobro.");
        }
        public CampaignResult Claim(string id)
        {
            int amount = PendingAmount(id);
            if (amount <= 0) return new CampaignResult(false, "Este contrato no tiene un pago pendiente.");
            if (state.balance > int.MaxValue - amount) return new CampaignResult(false, "El saldo alcanzó su límite.");
            CampaignSave next = state.Copy();
            PendingReward pending = next.pendingRewards.First(item => item.contractId == id);
            next.balance += amount; next.rewardedContracts.Add(id);
            foreach (string bonus in pending.bonusIds) next.claimedBonuses.Add(id + ":" + bonus);
            next.pendingRewards.Remove(pending);
            return Commit(next, $"Recibiste ${amount}. Pago guardado.", amount);
        }
        public CampaignResult Purchase(string id)
        {
            UpgradeDefinition product = catalog.Upgrade(id);
            if (product == null) return new CampaignResult(false, "Mejora desconocida.");
            if (Owns(id)) return new CampaignResult(false, "Ya tienes esta mejora.");
            if(!string.IsNullOrEmpty(product.PreviousUpgrade) && !Owns(product.PreviousUpgrade)) return new CampaignResult(false,"Primero adquiere el nivel anterior de esta rama.");
            if (!string.IsNullOrEmpty(product.Prerequisite) && !IsCompleted(product.Prerequisite))
                return new CampaignResult(false, "Completa el primer contrato para abrir la Tiendita.");
            if (state.balance < product.Price) return new CampaignResult(false, "Saldo insuficiente.");
            CampaignSave next = state.Copy();
            next.balance -= product.Price; next.purchasedUpgrades.Add(id);
            return Commit(next, "Compra guardada: " + product.Title + ".", product.Price);
        }
        private CampaignResult Commit(CampaignSave next, string message, int amount = 0, bool reset = false)
        {
            if (futureVersion && !reset) return new CampaignResult(false, "Guardado de versión posterior: operación bloqueada.");
            if (!store.TrySave(next, out string error)) return new CampaignResult(false, error);
            state = next; futureVersion = false; HasSave = true; Changed?.Invoke();
            return new CampaignResult(true, message, amount);
        }
    }
}
