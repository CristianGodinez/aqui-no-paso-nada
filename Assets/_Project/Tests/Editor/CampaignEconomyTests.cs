using System;
using System.IO;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class CampaignEconomyTests
    {
        private CampaignCatalog catalog;
        private string directory;
        private string path;
        private CampaignProgress progress;
        private JsonCampaignStore store;
        private static readonly string[] Bonuses = { "usb-tesis", "credencial", "celular" };
        [SetUp]
        public void Setup()
        {
            catalog = AssetDatabase.LoadAssetAtPath<CampaignCatalog>("Assets/_Project/ScriptableObjects/Campaign/CatalogoSinRastro.asset");
            Assert.That(catalog, Is.Not.Null);
            directory = Path.Combine(Path.GetTempPath(), "AquiNoPasoNadaTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory); path = Path.Combine(directory, "save.json");
            store = new JsonCampaignStore(path); progress = new CampaignProgress(catalog, store);
        }
        [TearDown]
        public void Cleanup()
        {
            string allowed = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "AquiNoPasoNadaTests")) + Path.DirectorySeparatorChar;
            if (Path.GetFullPath(directory).StartsWith(allowed, StringComparison.OrdinalIgnoreCase) && Directory.Exists(directory)) Directory.Delete(directory, true);
        }
        [Test]
        public void MissingSaveStartsAtZeroWithOnlyOfficialContractPlayable()
        {
            Assert.That(progress.Balance, Is.Zero); Assert.That(progress.HasSave, Is.False);
            Assert.That(progress.CanPlay("contrato-01"), Is.True);
            Assert.That(progress.IsUnlocked("contrato-02"), Is.False);
            Assert.That(progress.CanPlay("contrato-02"), Is.False);
            Assert.That(catalog.Contract("contrato-01").ScenePath, Is.EqualTo("Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity"));
            Assert.That(File.Exists(path), Is.False);
        }
        [Test]
        public void CompletionPersistsUnlockAndPendingPaymentBeforeClaim()
        {
            Assert.That(progress.Complete("contrato-01", Bonuses).Success, Is.True);
            var reopened = new CampaignProgress(catalog, store);
            Assert.That(reopened.Balance, Is.Zero); Assert.That(reopened.IsCompleted("contrato-01"), Is.True);
            Assert.That(reopened.IsUnlocked("contrato-02"), Is.True); Assert.That(reopened.CanPlay("contrato-02"), Is.True);
            Assert.That(reopened.PendingAmount("contrato-01"), Is.EqualTo(500));
            Assert.That(reopened.HasMessage("beto-gracias"), Is.True);
        }
        [Test]
        public void ClaimAndRepeatedCompletionCannotPayTwice()
        {
            progress.Complete("contrato-01", Bonuses);
            Assert.That(progress.Claim("contrato-01").Amount, Is.EqualTo(500));
            Assert.That(progress.Claim("contrato-01").Success, Is.False);
            Assert.That(progress.Complete("contrato-01", Bonuses).Success, Is.True);
            Assert.That(progress.PendingAmount("contrato-01"), Is.Zero);
            Assert.That(progress.Claim("contrato-01").Success, Is.False);
            Assert.That(progress.Balance, Is.EqualTo(500)); Assert.That(progress.Snapshot.claimedBonuses.Count, Is.EqualTo(3));
        }
        [Test]
        public void BonusesAreDistinctValidatedCappedAndLockedToFirstCompletion()
        {
            progress.Complete("contrato-01", new[] { "usb-tesis", "usb-tesis", "unknown" });
            progress.Complete("contrato-01", Bonuses);
            Assert.That(progress.Claim("contrato-01").Amount, Is.EqualTo(400));
            Assert.That(progress.Snapshot.claimedBonuses.Count, Is.EqualTo(1));
        }
        [Test]
        public void NoBonusCompletionStillFinishesAndPaysBase()
        {
            Assert.That(progress.Complete("contrato-01", Array.Empty<string>()).Success, Is.True);
            Assert.That(progress.Claim("contrato-01").Amount, Is.EqualTo(350));
            progress.Complete("contrato-01", Bonuses);
            Assert.That(progress.Balance, Is.EqualTo(350)); Assert.That(progress.PendingAmount("contrato-01"), Is.Zero);
        }
        [Test]
        public void SpongePurchaseDeductsOnceAndOnlyImprovesSponge()
        {
            Fund();
            Assert.That(progress.Purchase("esponja-reforzada").Success, Is.True);
            Assert.That(progress.Balance, Is.EqualTo(250));
            Assert.That(progress.Purchase("esponja-reforzada").Success, Is.False);
            Assert.That(progress.Balance, Is.EqualTo(250));
            Assert.That(progress.CleaningMultiplier(ToolKind.Sponge), Is.EqualTo(1.75f));
            Assert.That(progress.CleaningRadiusMultiplier(ToolKind.Sponge), Is.EqualTo(1.1f));
            Assert.That(progress.CleaningMultiplier(ToolKind.Mop), Is.EqualTo(1f));
            Assert.That(progress.CleaningRadiusMultiplier(ToolKind.Mop), Is.EqualTo(1f));
            Assert.That(progress.CleaningMultiplier(ToolKind.TrashBag), Is.EqualTo(1f));
        }
        [Test]
        public void MopCanBeBoughtWithBonusesAndInsufficientFundsAreRejected()
        {
            Fund(); Assert.That(progress.Purchase("trapeador-profesional").Success, Is.True);
            Assert.That(progress.Balance, Is.EqualTo(100));
            Assert.That(progress.Purchase("esponja-reforzada").Success, Is.False);
            Assert.That(progress.CleaningMultiplier(ToolKind.Mop), Is.EqualTo(1.25f));
            Assert.That(progress.CleaningRadiusMultiplier(ToolKind.Mop), Is.EqualTo(1f));
            Assert.That(progress.CleaningMultiplier(ToolKind.Sponge), Is.EqualTo(1f));
            Assert.That(progress.CleaningRadiusMultiplier(ToolKind.Sponge), Is.EqualTo(1f));
        }
        [Test]
        public void ShopAndUnknownOperationsCannotChangeFreshBalance()
        {
            Assert.That(progress.Purchase("esponja-reforzada").Success, Is.False);
            Assert.That(progress.Purchase("unknown").Success, Is.False);
            Assert.That(progress.Complete("contrato-02", Bonuses).Success, Is.False);
            Assert.That(progress.Complete("unknown", Bonuses).Success, Is.False);
            Assert.That(progress.Claim("contrato-01").Success, Is.False);
            Assert.That(progress.Balance, Is.Zero); Assert.That(File.Exists(path), Is.False);
        }
        [Test]
        public void SaveReloadRestoresMoneyOwnershipMessagesBonusesAndPaymentHistory()
        {
            Fund(); progress.Purchase("esponja-reforzada");
            var reopened = new CampaignProgress(catalog, new JsonCampaignStore(path));
            Assert.That(reopened.Balance, Is.EqualTo(250)); Assert.That(reopened.Owns("esponja-reforzada"), Is.True);
            Assert.That(reopened.CleaningMultiplier(ToolKind.Sponge), Is.EqualTo(1.75f));
            Assert.That(reopened.CleaningRadiusMultiplier(ToolKind.Sponge), Is.EqualTo(1.1f));
            Assert.That(reopened.IsPaid("contrato-01"), Is.True); Assert.That(reopened.IsUnlocked("contrato-02"), Is.True);
            Assert.That(reopened.HasMessage("chayo-siguiente"), Is.True);
            Assert.That(reopened.Snapshot.claimedBonuses.Count, Is.EqualTo(3));
            Assert.That(reopened.Claim("contrato-01").Success, Is.False);
        }
        [Test]
        public void NewGameClearsAllProgressAndPersistsCleanState()
        {
            Fund(); progress.Purchase("esponja-reforzada");
            Assert.That(progress.NewGame().Success, Is.True);
            var reopened = new CampaignProgress(catalog, store);
            Assert.That(reopened.Balance, Is.Zero); Assert.That(reopened.Snapshot.completedContracts, Is.Empty);
            Assert.That(reopened.Snapshot.purchasedUpgrades, Is.Empty); Assert.That(reopened.Snapshot.claimedBonuses, Is.Empty);
            Assert.That(reopened.HasMessage("beto-gracias"), Is.False); Assert.That(reopened.IsUnlocked("contrato-02"), Is.False);
        }
        [Test]
        public void CorruptedPrimaryRecoversPreviousConsistentTransactionFromBackup()
        {
            progress.NewGame(); progress.Complete("contrato-01", Bonuses); progress.Claim("contrato-01");
            File.WriteAllText(path, "{esto no es json");
            var recovered = new CampaignProgress(catalog, store);
            Assert.That(recovered.LoadNotice, Does.Contain("copia de seguridad"));
            Assert.That(recovered.PendingAmount("contrato-01"), Is.EqualTo(500));
            Assert.That(recovered.Claim("contrato-01").Success, Is.True);
            Assert.That(new CampaignProgress(catalog, store).IsPaid("contrato-01"), Is.True);
            Assert.That(File.ReadAllText(path + ".bak"), Does.Not.Contain("esto no es json"));
        }
        [Test]
        public void InvalidFilesGiveRecoverableFreshProfileWithoutOverwritingUntilExplicitAction()
        {
            File.WriteAllText(path, "garbage"); File.WriteAllText(path + ".bak", "[]");
            var recovered = new CampaignProgress(catalog, store);
            Assert.That(recovered.HasSave, Is.False); Assert.That(recovered.Balance, Is.Zero);
            Assert.That(recovered.LoadNotice, Is.Not.Empty); Assert.That(File.ReadAllText(path), Is.EqualTo("garbage"));
            Assert.That(recovered.NewGame().Success, Is.True);
        }
        [Test]
        public void FutureSaveIsNotOverwrittenByNormalOperations()
        {
            string json = "{\"version\":99,\"balance\":999,\"completedContracts\":[\"contrato-01\"]}";
            File.WriteAllText(path, json); var future = new CampaignProgress(catalog, store);
            Assert.That(future.CanWrite, Is.False); Assert.That(future.CanPlay("contrato-01"), Is.False);
            Assert.That(future.Purchase("esponja-reforzada").Success, Is.False);
            Assert.That(File.ReadAllText(path), Is.EqualTo(json));
            Assert.That(future.NewGame().Success, Is.True); Assert.That(future.Balance, Is.Zero);
        }
        [Test]
        public void VersionOneMigratesCompletedContractsAsAlreadyPaid()
        {
            File.WriteAllText(path, "{\"version\":1,\"balance\":100,\"completedContracts\":[\"contrato-01\"],\"purchasedUpgrades\":[\"esponja-reforzada\"]}");
            var migrated = new CampaignProgress(catalog, store);
            Assert.That(migrated.IsPaid("contrato-01"), Is.True); Assert.That(migrated.Claim("contrato-01").Success, Is.False);
            Assert.That(migrated.Balance, Is.EqualTo(100)); Assert.That(migrated.CleaningMultiplier(ToolKind.Sponge), Is.EqualTo(1.75f));
            Assert.That(migrated.CleaningRadiusMultiplier(ToolKind.Sponge), Is.EqualTo(1.1f));
            Assert.That(migrated.Snapshot.version, Is.EqualTo(CampaignSave.CurrentVersion));
        }
        [Test]
        public void MalformedCollectionsAndNegativeMoneyAreNormalized()
        {
            File.WriteAllText(path, "{\"version\":2,\"balance\":-30,\"completedContracts\":[\"contrato-01\",\"contrato-01\",null,\"fake\"],\"purchasedUpgrades\":[\"fake\",\"esponja-reforzada\",\"esponja-reforzada\"],\"pendingRewards\":[null]}");
            var repaired = new CampaignProgress(catalog, store);
            Assert.That(repaired.Balance, Is.Zero); Assert.That(repaired.Snapshot.completedContracts.Count, Is.EqualTo(1));
            Assert.That(repaired.Snapshot.purchasedUpgrades.Count, Is.EqualTo(1));
            Assert.That(repaired.Snapshot.pendingRewards, Is.Empty);
        }
        [Test]
        public void SavedUnlockCannotBypassAnUnfinishedPrerequisite()
        {
            File.WriteAllText(path, "{\"version\":2,\"balance\":0,\"unlockedContracts\":[\"contrato-02\"]}");
            var repaired = new CampaignProgress(catalog, store);
            Assert.That(repaired.IsUnlocked("contrato-02"), Is.False);
            Assert.That(repaired.IsUnlocked("contrato-01"), Is.True);
        }
        [Test]
        public void FailedPersistenceRollsBackCompletionClaimAndPurchase()
        {
            var memory = new MemoryStore(); var game = new CampaignProgress(catalog, memory);
            memory.Fail = true; Assert.That(game.Complete("contrato-01", Bonuses).Success, Is.False);
            Assert.That(game.IsCompleted("contrato-01"), Is.False);
            memory.Fail = false; game.Complete("contrato-01", Bonuses);
            memory.Fail = true; Assert.That(game.Claim("contrato-01").Success, Is.False);
            Assert.That(game.Balance, Is.Zero); Assert.That(game.PendingAmount("contrato-01"), Is.EqualTo(500));
            memory.Fail = false; game.Claim("contrato-01");
            memory.Fail = true; Assert.That(game.Purchase("esponja-reforzada").Success, Is.False);
            Assert.That(game.Balance, Is.EqualTo(500)); Assert.That(game.Owns("esponja-reforzada"), Is.False);
        }
        private void Fund() { progress.Complete("contrato-01", Bonuses); progress.Claim("contrato-01"); }
        private sealed class MemoryStore : ICampaignStore
        {
            public bool Fail;
            private CampaignSave saved;
            public CampaignSave Load(out string notice, out bool existing, out bool futureVersion)
            { notice = string.Empty; existing = saved != null; futureVersion = false; return saved?.Copy() ?? new CampaignSave(); }
            public bool TrySave(CampaignSave data, out string error)
            { error = Fail ? "No se pudo guardar" : string.Empty; if (Fail) return false; saved = data.Copy(); return true; }
        }
    }
}
