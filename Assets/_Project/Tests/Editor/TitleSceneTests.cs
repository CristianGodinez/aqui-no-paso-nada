using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class TitleSceneTests
    {
        [Test] public void TitleIsFirstAndHasOnlyPresentationComponents()
        {
            EditorSceneManager.OpenScene(TitleScreen.ScenePath);
            Assert.That(EditorBuildSettings.scenes[0].path,Is.EqualTo(TitleScreen.ScenePath)); Assert.That(EditorBuildSettings.scenes[0].enabled,Is.True);
            Assert.That(Object.FindObjectsByType<TitleScreen>().Length,Is.EqualTo(1)); Assert.That(Object.FindObjectsByType<CampaignSession>().Length,Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<MissionManager>().Length,Is.Zero); Assert.That(Object.FindObjectsByType<Collider>().Length,Is.Zero); Assert.That(Object.FindObjectsByType<Rigidbody>().Length,Is.Zero);
            var allowed=new[]{typeof(TitleScreen),typeof(TitleAmbientMotion),typeof(CampaignSession)};
            Assert.That(Object.FindObjectsByType<MonoBehaviour>().Where(item=>item.GetType().Namespace?.StartsWith("AquiNoPasoNada")==true).All(item=>allowed.Contains(item.GetType())),Is.True);
            Assert.That(Object.FindObjectsByType<MeshRenderer>().Sum(item=>item.GetComponent<MeshFilter>().sharedMesh.triangles.Length/3),Is.LessThan(1100000));
        }
        [TestCase("contrato-01")][TestCase("contrato-02")][TestCase("contrato-03")]
        public void ContinuationManifestMatchesTheOfficialScene(string id)
        {
            var catalog=AssetDatabase.LoadAssetAtPath<CampaignCatalog>("Assets/_Project/ScriptableObjects/Campaign/CatalogoSinRastro.asset"); string path=catalog.Contract(id).ScenePath;
            EditorSceneManager.OpenScene(path); var mission=Object.FindAnyObjectByType<MissionManager>(FindObjectsInactive.Include); var bonus=Object.FindAnyObjectByType<BonusObjectives>(FindObjectsInactive.Include);
            var manifest=AssetDatabase.LoadAssetAtPath<TitlePresentationSettings>(TitleSceneBuilder.SettingsPath).worlds.Single(item=>item.contract==id);
            Assert.That(manifest.signature,Is.EqualTo(new MissionCheckpointWorld(mission,bonus).Signature)); Assert.That(manifest.scene,Is.EqualTo(path));
            CollectionAssert.AreEquivalent(mission.Trash.Items.Select(item=>item.Identifier),manifest.trash); CollectionAssert.AreEquivalent(mission.Furniture.Items.Select(item=>item.Identifier),manifest.furniture); CollectionAssert.AreEquivalent(bonus.Items.Select(item=>item.Identifier),manifest.extras);
            Assert.That(manifest.stains.Length,Is.EqualTo(mission.Stains.Items.Count));
        }
    }
}
