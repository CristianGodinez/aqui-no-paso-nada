using System.Collections;
using System.IO;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

namespace AquiNoPasoNada.Tests
{
    public sealed class PrototypeSceneTests
    {
        [SetUp]
        public void OpenPrototype()
        {
            EditorSceneManager.OpenScene(PrototypeSceneGenerator.ScenePath);
        }

        [UnityTearDown]
        public IEnumerator EnsureEditMode()
        {
            if (Application.isPlaying)
                yield return new ExitPlayMode();
        }

        [UnityTest]
        public IEnumerator DirectPlayModeStartupAndSecondSessionResetProgress()
        {
            bool expectDomainReload = !EditorSettings.enterPlayModeOptionsEnabled ||
                (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) == 0;
            for (int session = 0; session < 2; session++)
            {
                yield return new EnterPlayMode(expectDomainReload);
                yield return null;
                TrashCounter counter = Object.FindAnyObjectByType<TrashCounter>();
                TrashPickup bottle = Object.FindAnyObjectByType<TrashPickup>();
                PlayerInteractor interactor = Object.FindAnyObjectByType<PlayerInteractor>();
                Assert.That(counter.Total, Is.EqualTo(1));
                Assert.That(counter.Collected, Is.Zero);
                Assert.That(bottle.CanInteract, Is.True);
                interactor.RefreshTarget();
                Assert.That(bottle.Interact(), Is.True);
                Assert.That(counter.Collected, Is.EqualTo(1));
                yield return new ExitPlayMode();
            }
        }

        [Test]
        public void SceneContainsConfiguredPlayerBottleAndHud()
        {
            Assert.That(Object.FindObjectsByType<FirstPersonController>(), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<PlayerInteractor>(), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<PrototypeHud>(), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<TrashPickup>(), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<Camera>(), Has.Length.EqualTo(1));
            Assert.That(Object.FindObjectsByType<AudioListener>(), Has.Length.EqualTo(1));

            FirstPersonController player = Object.FindAnyObjectByType<FirstPersonController>();
            Assert.That(player.GetComponent<CharacterController>(), Is.Not.Null);
            Assert.That(player.GetComponent<PrototypeInput>(), Is.Not.Null);
            Assert.That(new SerializedObject(player).FindProperty("cameraPivot").objectReferenceValue, Is.Not.Null);

            foreach (MonoBehaviour behaviour in Object.FindObjectsByType<MonoBehaviour>())
            {
                Assert.That(behaviour, Is.Not.Null);
                if (behaviour.GetType().Namespace == null || !behaviour.GetType().Namespace.StartsWith("AquiNoPasoNada"))
                    continue;

                SerializedProperty property = new SerializedObject(behaviour).GetIterator();
                while (property.NextVisible(true))
                {
                    if (property.propertyType == SerializedPropertyType.ObjectReference && !(behaviour is TrashPickup && property.propertyPath == "interactionAnchor"))
                        Assert.That(property.objectReferenceValue, Is.Not.Null, behaviour.name + ": " + property.propertyPath);
                }
            }
        }

        [Test]
        public void BottleIsPrefabAndMaterialsUseUrp()
        {
            TrashPickup bottle = Object.FindAnyObjectByType<TrashPickup>();
            Assert.That(PrefabUtility.IsPartOfPrefabInstance(bottle), Is.True);
            Assert.That(bottle.GetComponent<Collider>(), Is.Not.Null);
            foreach (Renderer renderer in Object.FindObjectsByType<Renderer>())
                Assert.That(renderer.sharedMaterial.shader.name, Is.EqualTo("Universal Render Pipeline/Lit"));
            foreach (TMP_Text text in Object.FindObjectsByType<TMP_Text>())
                Assert.That(text.font, Is.Not.Null);
        }

        [Test]
        public void GeneratorReopensWithoutOverwritingExistingScene()
        {
            byte[] before = File.ReadAllBytes(PrototypeSceneGenerator.ScenePath);
            PrototypeSceneGenerator.CreateOrOpen();
            CollectionAssert.AreEqual(before, File.ReadAllBytes(PrototypeSceneGenerator.ScenePath));
        }

        [Test]
        public void CounterRejectsDuplicateAndUnregisteredPickups()
        {
            var counterObject = new GameObject("Counter test");
            var knownObject = new GameObject("Known pickup");
            var unknownObject = new GameObject("Unknown pickup");
            try
            {
                TrashCounter counter = counterObject.AddComponent<TrashCounter>();
                TrashPickup known = knownObject.AddComponent<TrashPickup>();
                TrashPickup unknown = unknownObject.AddComponent<TrashPickup>();
                counter.Configure(new[] { known, known, null });
                known.Configure(counter);
                int notifications = 0;
                counter.Changed += (collected, total) => notifications++;

                Assert.That(counter.Total, Is.EqualTo(1));
                Assert.That(counter.TryCollect(unknown), Is.False);
                Assert.That(counter.TryCollect(null), Is.False);
                Assert.That(known.Interact(), Is.True);
                Assert.That(known.Interact(), Is.False);
                Assert.That(counter.TryCollect(known), Is.False);
                Assert.That(known.gameObject.activeSelf, Is.False);
                Assert.That(counter.Collected, Is.EqualTo(1));
                Assert.That(notifications, Is.EqualTo(1));
            }
            finally
            {
                Object.DestroyImmediate(counterObject);
                Object.DestroyImmediate(knownObject);
                Object.DestroyImmediate(unknownObject);
            }
        }
    }
}
