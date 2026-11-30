using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AquiNoPasoNada.Tests
{
    public sealed class CampaignSceneTests
    {
        [Test]
        public void SinRastroHasFourSectionsAndOfficialBuildEntry()
        {
            EditorSceneManager.OpenScene(SinRastroSceneGenerator.ScenePath);
            Assert.That(Object.FindAnyObjectByType<SinRastroApp>(), Is.Not.Null);
            Assert.That(Object.FindAnyObjectByType<CampaignSession>(), Is.Not.Null);
            Assert.That(Object.FindAnyObjectByType<EventSystem>(), Is.Not.Null);
            Assert.That(Object.FindAnyObjectByType<GraphicRaycaster>(), Is.Not.Null);
            var app = new SerializedObject(Object.FindAnyObjectByType<SinRastroApp>()).FindProperty("view");
            Assert.That(app.FindPropertyRelative("Pages").arraySize, Is.EqualTo(4));
            Assert.That(EditorBuildSettings.scenes[0].path, Is.EqualTo(TitleScreen.ScenePath));
            Assert.That(EditorBuildSettings.scenes.Any(item => item.enabled && item.path == SinRastroSceneGenerator.ScenePath), Is.True);
            Assert.That(EditorBuildSettings.scenes.Any(item => item.enabled && item.path == MissionRevisionGenerator.ScenePath), Is.True);
        }
        [Test]
        public void OfficialApartmentKeepsMandatoryCountsAndOnlyAddsThreeSeparateOptionalItems()
        {
            EditorSceneManager.OpenScene(MissionRevisionGenerator.ScenePath);
            Assert.That(Object.FindObjectsByType<TrashPickup>(), Has.Length.EqualTo(16));
            Assert.That(Object.FindObjectsByType<CleanableStain>(), Has.Length.EqualTo(7));
            Assert.That(Object.FindObjectsByType<CarryableFurniture>(), Has.Length.EqualTo(2));
            Assert.That(Object.FindObjectsByType<CampaignMissionBridge>(), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<BonusPickup>(FindObjectsInactive.Include), Has.Length.EqualTo(3));
            Assert.That(Object.FindObjectsByType<BonusPickup>(), Is.Empty);
            Assert.That(Object.FindObjectsByType<ToolCleaningController>(), Has.Length.EqualTo(1));
        }
    }
}
