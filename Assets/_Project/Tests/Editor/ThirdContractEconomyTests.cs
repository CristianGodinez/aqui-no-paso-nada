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
    public sealed class ThirdContractEconomyTests
    {
        private string directory;
        private string path;
        private CampaignCatalog catalog;

        [SetUp]
        public void Setup()
        {
            directory=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests",Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory); path=Path.Combine(directory,"campaign.json");
            catalog=AssetDatabase.LoadAssetAtPath<CampaignCatalog>("Assets/_Project/ScriptableObjects/Campaign/CatalogoSinRastro.asset");
        }

        [TearDown]
        public void Cleanup()
        {
            string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(directory).StartsWith(allowed,StringComparison.OrdinalIgnoreCase)) Directory.Delete(directory,true);
        }

        [Test]
        public void NewGameLocksThirdUntilSecondCompletedAndKeepsEarlierBonusPrices()
        {
            var progress=Open(); progress.NewGame();
            Assert.That(progress.CanPlay("contrato-03"),Is.False);
            progress.Complete("contrato-01",Array.Empty<string>());
            Assert.That(progress.CanPlay("contrato-03"),Is.False);
            progress.Complete("contrato-02",Array.Empty<string>());
            Assert.That(progress.CanPlay("contrato-03"),Is.True);
            Assert.That(catalog.Contract("contrato-01").BonusReward,Is.EqualTo(50));
            Assert.That(catalog.Contract("contrato-02").BonusReward,Is.EqualTo(50));
            Assert.That(catalog.Contract("contrato-03").BonusReward,Is.EqualTo(100));
            Assert.That(catalog.Contract("contrato-03").BaseReward,Is.EqualTo(1600));
        }

        [TestCase(0,1600)]
        [TestCase(1,1700)]
        [TestCase(5,2100)]
        public void ThirdRewardPersistsAndDuplicateExtrasOrReplayNeverPayTwice(int count,int amount)
        {
            Legacy(2);
            CampaignProgress progress=Open();
            string[] extras=catalog.Contract("contrato-03").BonusIdentifiers.Take(count).ToArray();
            Assert.That(progress.Complete("contrato-03",extras.Concat(extras).Concat(new[]{"extra-1","invalid"})).Success,Is.True);
            progress=Open();
            Assert.That(progress.PendingAmount("contrato-03"),Is.EqualTo(amount));
            Assert.That(progress.Claim("contrato-03").Amount,Is.EqualTo(amount));
            progress=Open();
            Assert.That(progress.Balance,Is.EqualTo(900+amount));
            Assert.That(progress.Snapshot.claimedBonuses.Count(item=>item.StartsWith("contrato-03:")),Is.EqualTo(count));
            Assert.That(progress.Complete("contrato-03",catalog.Contract("contrato-03").BonusIdentifiers).Success,Is.True);
            Assert.That(progress.PendingAmount("contrato-03"),Is.Zero);
            Assert.That(progress.Claim("contrato-03").Success,Is.False);
            Assert.That(progress.HasMessage("chayo-final"),Is.True);
            Assert.That(progress.HasMessage("marisol-gracias"),Is.True);
            Assert.That(progress.Snapshot.completedContracts.Count,Is.EqualTo(3));
            Assert.That(progress.Snapshot.version,Is.EqualTo(2));
        }

        [TestCase(1)]
        [TestCase(2)]
        public void LegacyTwoCompletedContractsImmediatelyUnlockThirdWithoutLosingPurchases(int version)
        {
            Legacy(version); CampaignProgress progress=Open();
            Assert.That(progress.CanPlay("contrato-03"),Is.True);
            Assert.That(progress.Balance,Is.EqualTo(900));
            Assert.That(progress.IsPaid("contrato-01") && progress.IsPaid("contrato-02"),Is.True);
            Assert.That(progress.CleaningMultiplier(ToolKind.Sponge),Is.EqualTo(1.75f));
            Assert.That(progress.CleaningRadiusMultiplier(ToolKind.Sponge),Is.EqualTo(1.1f));
            Assert.That(progress.CleaningMultiplier(ToolKind.Mop),Is.EqualTo(1.25f));
            Assert.That(progress.CleaningRadiusMultiplier(ToolKind.Mop),Is.EqualTo(1f));
            Assert.That(progress.HasMessage("marisol-encargo"),Is.True);
            Assert.That(progress.HasMessage("chayo-final"),Is.False);
            Assert.That(CampaignSave.CurrentVersion,Is.EqualTo(2));
        }

        [Test]
        public void EarlierPendingBonusesKeepTheirOriginalValueAfterThirdIsRegistered()
        {
            File.WriteAllText(path,"{\"version\":2,\"balance\":900,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\"],\"pendingRewards\":[{\"contractId\":\"contrato-02\",\"bonusIds\":[\"extra-1\",\"extra-2\"]}]}");
            CampaignProgress progress=Open();
            Assert.That(progress.CanPlay("contrato-03"),Is.True);
            Assert.That(progress.PendingAmount("contrato-02"),Is.EqualTo(950));
            Assert.That(progress.Claim("contrato-02").Amount,Is.EqualTo(950));
            Assert.That(Open().Balance,Is.EqualTo(1850));
        }

        private CampaignProgress Open()=>new CampaignProgress(catalog,new JsonCampaignStore(path));

        private void Legacy(int version)
        {
            File.WriteAllText(path,"{\"version\":"+version+",\"balance\":900,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"],\"purchasedUpgrades\":[\"esponja-reforzada\",\"trapeador-profesional\"]}");
        }
    }
}
