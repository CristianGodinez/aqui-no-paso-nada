using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEditor;

namespace AquiNoPasoNada.Tests
{
    public sealed class SecondContractEconomyTests
    {
        private string directory;
        private string path;
        private CampaignCatalog catalog;
        private CampaignProgress progress;

        [SetUp]
        public void Setup()
        {
            directory = Path.Combine(Path.GetTempPath(), "AquiNoPasoNadaTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory); path = Path.Combine(directory, "campaign.json");
            catalog = AssetDatabase.LoadAssetAtPath<CampaignCatalog>("Assets/_Project/ScriptableObjects/Campaign/CatalogoSinRastro.asset");
            progress = new CampaignProgress(catalog, new JsonCampaignStore(path));
            Assert.That(progress.CanPlay("contrato-02"), Is.False);
            Assert.That(progress.Complete("contrato-01", Array.Empty<string>()).Success, Is.True);
        }

        [TearDown]
        public void Cleanup()
        {
            string allowed = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "AquiNoPasoNadaTests")) + Path.DirectorySeparatorChar;
            if (Path.GetFullPath(directory).StartsWith(allowed, StringComparison.OrdinalIgnoreCase) && Directory.Exists(directory)) Directory.Delete(directory, true);
        }

        [TestCase(0,850)]
        [TestCase(1,900)]
        [TestCase(5,1100)]
        public void SecondPaymentIsPersistentAndCannotBeClaimedAgain(int bonusCount, int reward)
        {
            string[] bonuses = catalog.Contract("contrato-02").BonusIdentifiers.Take(bonusCount).ToArray();
            Assert.That(progress.CanPlay("contrato-02"), Is.True);
            Assert.That(progress.Complete("contrato-02", bonuses.Concat(bonuses).Concat(new[] { "usb-tesis", "unknown" })).Success, Is.True);
            var reopened = new CampaignProgress(catalog, new JsonCampaignStore(path));
            Assert.That(reopened.PendingAmount("contrato-02"), Is.EqualTo(reward));
            Assert.That(reopened.Claim("contrato-02").Amount, Is.EqualTo(reward));
            Assert.That(reopened.Claim("contrato-02").Success, Is.False);
            reopened.Complete("contrato-02", catalog.Contract("contrato-02").BonusIdentifiers);
            Assert.That(reopened.PendingAmount("contrato-02"), Is.Zero);
            Assert.That(reopened.Balance, Is.EqualTo(reward));
            Assert.That(reopened.Snapshot.claimedBonuses.Count, Is.EqualTo(bonusCount));
            Assert.That(reopened.HasMessage("chayo-cierre"), Is.True);
        }

        [TestCase(1)]
        [TestCase(2)]
        public void ApprovedExistingSavesUnlockPatioAndKeepSpongeWithoutReset(int version)
        {
            File.WriteAllText(path, "{\"version\":" + version + ",\"balance\":250,\"completedContracts\":[\"contrato-01\"],\"rewardedContracts\":[\"contrato-01\"],\"unlockedContracts\":[\"contrato-01\"],\"purchasedUpgrades\":[\"esponja-reforzada\"],\"claimedBonuses\":[\"contrato-01:usb-tesis\"]}");
            var reopened = new CampaignProgress(catalog, new JsonCampaignStore(path));
            Assert.That(reopened.CanPlay("contrato-02"), Is.True); Assert.That(reopened.Balance, Is.EqualTo(250));
            Assert.That(reopened.Owns("esponja-reforzada"), Is.True); Assert.That(reopened.IsPaid("contrato-01"), Is.True);
            Assert.That(reopened.CleaningMultiplier(ToolKind.Sponge), Is.EqualTo(1.75f));
            Assert.That(reopened.CleaningRadiusMultiplier(ToolKind.Sponge), Is.EqualTo(1.1f));
            Assert.That(reopened.PendingAmount("contrato-01"), Is.Zero);
            Assert.That(CampaignSave.CurrentVersion, Is.EqualTo(2));
        }

        [Test]
        public void PreviouslyPaidSecondContractRemainsPaidAndPlayableInThreeLevelPlan()
        {
            File.WriteAllText(path,"{\"version\":2,\"balance\":1350,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"],\"purchasedUpgrades\":[\"esponja-reforzada\"]}");
            var reopened=new CampaignProgress(catalog,new JsonCampaignStore(path));
            Assert.That(reopened.CanPlay("contrato-02"),Is.True); Assert.That(reopened.IsPaid("contrato-02"),Is.True);
            Assert.That(reopened.PendingAmount("contrato-02"),Is.Zero); Assert.That(reopened.Claim("contrato-02").Success,Is.False);
            Assert.That(reopened.Balance,Is.EqualTo(1350)); Assert.That(reopened.CleaningMultiplier(ToolKind.Sponge),Is.EqualTo(1.75f));
            Assert.That(reopened.CleaningRadiusMultiplier(ToolKind.Sponge),Is.EqualTo(1.1f));
            Assert.That(catalog.PlannedContractCount,Is.EqualTo(3)); Assert.That(catalog.Contract("contrato-03"),Is.Not.Null);
            Assert.That(reopened.CanPlay("contrato-03"),Is.True);
        }
    }
}
