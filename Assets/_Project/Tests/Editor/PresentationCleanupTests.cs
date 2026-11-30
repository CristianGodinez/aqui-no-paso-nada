using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Tests
{
    public sealed class PresentationCleanupTests
    {
        [TestCase("Hito3_5_LaPedaDelViernes", 16, 7, 2, 1)]
        [TestCase("Hito4B_RevisionQuinta", 28, 12, 24, 1)]
        [TestCase("Hito4C_LosXVDeLaDestruccion", 143, 19, 88, 2)]
        public void ScenesKeepObjectivesAndRemoveDecorationWithSharedBeetles(string name, int trash, int stains, int furniture, int cars)
        {
            var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + name + ".unity");
            Transform[] all = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Transform>(true)).ToArray();
            Assert.That(Object.FindObjectsByType<TrashPickup>(), Has.Length.EqualTo(trash));
            Assert.That(Object.FindObjectsByType<CleanableStain>(), Has.Length.EqualTo(stains));
            Assert.That(Object.FindObjectsByType<CarryableFurniture>(), Has.Length.EqualTo(furniture));
            foreach (TextMeshPro text in all.Select(item => item.GetComponent<TextMeshPro>()).Where(item => item != null && PresentationCleanup.IsDecorativeText(item)))
                Assert.That(text.gameObject.activeInHierarchy, Is.False, text.text);
            foreach (Transform part in all.Where(item => PresentationCleanup.IsRemovedPiece(item.name)))
            {
                Assert.That(part.gameObject.activeInHierarchy, Is.False, part.name);
                foreach (Collider collider in part.GetComponentsInChildren<Collider>(true)) Assert.That(collider.enabled, Is.False);
                foreach (Renderer renderer in part.GetComponentsInChildren<Renderer>(true))
                {
                    Assert.That(renderer.enabled, Is.False);
                    Assert.That(renderer.shadowCastingMode, Is.EqualTo(ShadowCastingMode.Off));
                }
            }
            Mesh shared = AssetDatabase.LoadAssetAtPath<GameObject>(ColoniaAssetPipeline.Prefabs + "/Vocho.prefab").GetComponentInChildren<MeshFilter>().sharedMesh;
            MeshFilter[] beetles = all.Select(item => item.GetComponent<MeshFilter>()).Where(item => item != null && item.gameObject.activeInHierarchy && item.sharedMesh == shared).ToArray();
            Assert.That(beetles, Has.Length.EqualTo(cars));
            foreach (Transform car in all.Where(item => item.name == "Automóvil de invitados" || item.name == "Automóvil de vecino"))
            {
                Assert.That(car.Find("Vocho_Visual"), Is.Not.Null);
                Assert.That(car.Find("Vocho_Visual").GetComponentsInChildren<Collider>(), Has.Length.EqualTo(name=="Hito3_5_LaPedaDelViernes"?0:1));
                Assert.That(car.Cast<Transform>().Where(child => child.name != "Vocho_Visual").All(child => !child.gameObject.activeSelf), Is.True);
            }
            Assert.That(PresentationCleanup.ApplyToLoadedScene(), Is.Empty, "La revisión debe ser idempotente.");
        }

        [Test]
        public void UploadedCompletionSoundLeavesPickupAndImpactSoundsUnchanged()
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(PresentationCleanup.CompletionAudio);
            Assert.That(clip, Is.Not.Null);
            var settings = Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas");
            Assert.That(settings.taskCompleted, Is.SameAs(clip));
            foreach (string name in new[] { "Sponge", "Mop", "TrashBag" })
                Assert.That(AssetDatabase.LoadAssetAtPath<ToolDefinition>("Assets/_Project/ScriptableObjects/Tools/" + name + ".asset").CompletionSound.name, Is.EqualTo("ManchaLimpia"));
            Assert.That(settings.furniturePlaced, Is.SameAs(clip));
            Assert.That(settings.pickup.name, Is.EqualTo("BolsaRecoger_Usuario"));
            Assert.That(settings.furnitureImpact, Is.Not.SameAs(clip));
        }
    }
}
