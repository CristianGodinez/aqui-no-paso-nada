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
    public sealed class UpgradeProgressionTests
    {
        private string directory,path;
        private CampaignCatalog catalog;
        [SetUp] public void Setup()
        {
            directory=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests",Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory); path=Path.Combine(directory,"company.json");
            catalog=AssetDatabase.LoadAssetAtPath<CampaignCatalog>("Assets/_Project/ScriptableObjects/Campaign/CatalogoSinRastro.asset");
        }
        [TearDown] public void Cleanup()
        {
            string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(directory).StartsWith(allowed,StringComparison.OrdinalIgnoreCase)) Directory.Delete(directory,true);
        }
        private CampaignProgress Open()=>new CampaignProgress(catalog,new JsonCampaignStore(path));
        private void Fund(int balance=2800)
        {
            File.WriteAllText(path,"{\"version\":2,\"balance\":"+balance+",\"completedContracts\":[\"contrato-01\",\"contrato-02\",\"contrato-03\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\",\"contrato-03\"]}");
        }
        [TestCase(UpgradeBranch.Sponge,700)]
        [TestCase(UpgradeBranch.Mop,850)]
        [TestCase(UpgradeBranch.Bag,400)]
        [TestCase(UpgradeBranch.Gloves,450)]
        [TestCase(UpgradeBranch.Detector,400)]
        public void EachBranchRequiresEarlierTiersAndPersistsExactlyOnce(UpgradeBranch branch,int cost)
        {
            Fund(); CampaignProgress company=Open(); var products=catalog.Upgrades.Where(item=>item.Branch==branch).OrderBy(item=>item.Level).ToArray();
            Assert.That(products.Length,Is.EqualTo(3)); Assert.That(products.Sum(item=>item.Price),Is.EqualTo(cost));
            Assert.That(company.Purchase(products[2].Identifier).Success,Is.False);
            foreach(var item in products)
            {
                Assert.That(company.Purchase(item.Identifier).Success,Is.True); company=Open();
                int balance=company.Balance; Assert.That(company.Purchase(item.Identifier).Success,Is.False); Assert.That(company.Balance,Is.EqualTo(balance));
                Assert.That(company.UpgradeLevel(branch),Is.EqualTo(item.Level));
            }
            Assert.That(company.NextUpgrade(branch),Is.Null); Assert.That(company.Balance,Is.EqualTo(2800-cost));
        }
        [TestCase(0,false)] [TestCase(1,false)] [TestCase(2,false)] [TestCase(2,true)]
        public void CampaignFundsAllBranchesRegardlessOfPurchaseOrder(int order,bool extras)
        {
            CampaignProgress company=Open(); Assert.That(company.NewGame().Success,Is.True);
            int income=0,spent=0;
            var branches=Enum.GetValues(typeof(UpgradeBranch)).Cast<UpgradeBranch>().ToArray();
            if(order==1) Array.Reverse(branches); if(order==2) branches=new[]{UpgradeBranch.Bag,UpgradeBranch.Detector,UpgradeBranch.Gloves,UpgradeBranch.Sponge,UpgradeBranch.Mop};
            foreach(var job in catalog.Contracts)
            {
                Assert.That(company.Complete(job.Identifier,extras?job.BonusIdentifiers:Array.Empty<string>()).Success,Is.True);
                var reward=company.Claim(job.Identifier); Assert.That(reward.Success,Is.True); income+=reward.Amount;
                foreach(var branch in branches)
                {
                    UpgradeDefinition next;
                    while((next=company.NextUpgrade(branch))!=null && next.Price<=company.Balance)
                    { Assert.That(company.Purchase(next.Identifier).Success,Is.True); spent+=next.Price; }
                }
                Assert.That(company.Claim(job.Identifier).Success,Is.False);
            }
            Assert.That(income,Is.EqualTo(extras?3700:2800)); Assert.That(spent,Is.EqualTo(2800)); Assert.That(company.Balance,Is.EqualTo(extras?900:0));
            Assert.That(company.Snapshot.purchasedUpgrades.Count,Is.EqualTo(15));
            Assert.That(company.CleaningMultiplier(ToolKind.Sponge),Is.EqualTo(2.5f)); Assert.That(company.CleaningRadiusMultiplier(ToolKind.Sponge),Is.EqualTo(1.28f));
            Assert.That(company.CleaningMultiplier(ToolKind.Mop),Is.EqualTo(1.9f)); Assert.That(company.CleaningRadiusMultiplier(ToolKind.Mop),Is.EqualTo(1.25f));
            TestContext.WriteLine($"Orden {order}, extras {extras}: ingresos {income}, compras {spent}, saldo {company.Balance}");
        }
        [Test] public void InsufficientBalanceAndFailedDiskDoNotMutatePurchases()
        {
            Fund(0); CampaignProgress company=Open(); Assert.That(company.Purchase("bolsa-reforzada").Success,Is.False); Assert.That(company.Balance,Is.Zero);
            Fund(); company=Open(); Directory.CreateDirectory(path+".tmp");
            Assert.That(company.Purchase("bolsa-reforzada").Success,Is.False); Assert.That(company.Owns("bolsa-reforzada"),Is.False); Assert.That(company.Balance,Is.EqualTo(2800));
            Directory.Delete(path+".tmp"); Assert.That(company.Purchase("bolsa-reforzada").Success,Is.True); Assert.That(Open().Balance,Is.EqualTo(2725));
        }
    }
}
