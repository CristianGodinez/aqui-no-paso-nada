using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

namespace AquiNoPasoNada.Tests
{
    public sealed class CleaningSystemTests
    {
        private readonly List<Object> temporary = new List<Object>();

        [TearDown]
        public void Cleanup()
        {
            foreach (Object item in temporary)
                if (item != null)
                    Object.DestroyImmediate(item);
            temporary.Clear();
        }

        [UnityTearDown]
        public IEnumerator LeavePlayMode()
        {
            if (Application.isPlaying)
                yield return new ExitPlayMode();
        }

        [TestCase(StainSurface.Furniture, ToolKind.Sponge, true)]
        [TestCase(StainSurface.Furniture, ToolKind.Mop, false)]
        [TestCase(StainSurface.Floor, ToolKind.Mop, true)]
        [TestCase(StainSurface.Floor, ToolKind.Sponge, false)]
        [TestCase(StainSurface.Floor, ToolKind.TrashBag, false)]
        public void SurfaceAcceptsOnlyRequiredTool(StainSurface surface, ToolKind selected, bool expected)
        {
            CleanableStain stain = CreateStain(surface);
            Assert.That(stain.TryClean(CreateTool(selected), Vector2.one * 0.5f, 0.1f), Is.EqualTo(expected));
            Assert.That(stain.Progress > 0f, Is.EqualTo(expected));
            Assert.That(stain.IsCompleted, Is.False);
        }

        [Test]
        public void LocalBrushRemovesContactAreaWithoutFadingDistantDirt()
        {
            var mask = new DirtMask(128, 1);
            int center = 64 * 128 + 64;
            int distant = 64 * 128 + 95;
            byte centerBefore = mask.Pixels[center].a;
            byte distantBefore = mask.Pixels[distant].a;
            Assert.That(mask.Brush(Vector2.one * 0.5f, Vector2.one, 0.15f, 0.3f), Is.True);
            Assert.That(mask.Pixels[center].a, Is.LessThan(centerBefore));
            Assert.That(mask.Pixels[distant].a, Is.EqualTo(distantBefore));
            Assert.That(mask.Progress, Is.InRange(0.001f, 0.5f));
        }

        [Test]
        public void CleaningAtSameContactIsIndependentOfFrameRate()
        {
            var fast = new DirtMask(64, 1);
            var slow = new DirtMask(64, 1);
            for (int frame = 0; frame < 120; frame++)
                fast.Brush(Vector2.one * 0.5f, Vector2.one, 0.3f, 1f / 120f);
            for (int frame = 0; frame < 20; frame++)
                slow.Brush(Vector2.one * 0.5f, Vector2.one, 0.3f, 1f / 20f);
            Assert.That(fast.Progress, Is.EqualTo(slow.Progress).Within(0.00001f));
        }

        [Test]
        public void CompletionCountsOnceAndDisablesVisualAndCollider()
        {
            CleanableStain stain = CreateStain(StainSurface.Floor);
            var progressObject = new GameObject("Counter test");
            temporary.Add(progressObject);
            StainCounter counter = progressObject.AddComponent<StainCounter>();
            counter.Configure(new[] { stain, stain, null });
            int notifications = 0;
            counter.StainCompleted += item => notifications++;
            ToolDefinition tool = CreateTool(ToolKind.Mop, 10f);
            Assert.That(stain.TryClean(tool, Vector2.one * 0.5f, 10f), Is.True);
            Assert.That(stain.TryClean(tool, Vector2.one * 0.5f, 10f), Is.False);
            Assert.That(stain.IsCompleted, Is.True);
            Assert.That(stain.Progress, Is.EqualTo(1f));
            Assert.That(counter.Cleaned, Is.EqualTo(1));
            Assert.That(counter.Total, Is.EqualTo(1));
            Assert.That(notifications, Is.EqualTo(1));
            Assert.That(stain.GetComponent<Renderer>().enabled, Is.False);
            Assert.That(stain.GetComponent<Collider>().enabled, Is.False);
        }

        [Test]
        public void SpeedMultiplierAcceleratesCleaningAndInvalidInputDoesNotAdvance()
        {
            CleanableStain first = CreateStain(StainSurface.Furniture);
            CleanableStain second = CreateStain(StainSurface.Furniture);
            ToolDefinition tool = CreateTool(ToolKind.Sponge);
            Assert.That(first.TryClean(tool, Vector2.one * 0.5f, 0f), Is.False);
            Assert.That(first.TryClean(null, Vector2.one * 0.5f, 1f), Is.False);
            first.TryClean(tool, Vector2.one * 0.5f, 0.1f);
            second.TryClean(tool, Vector2.one * 0.5f, 0.1f, 1.25f);
            Assert.That(second.Progress, Is.GreaterThan(first.Progress));
            Assert.That(second.Progress / first.Progress, Is.EqualTo(1.25f).Within(0.01f));
        }

        [Test]
        public void Hito2CopiesApprovedPlayerValuesAndDoesNotOverwriteHito1()
        {
            byte[] before = File.ReadAllBytes(PrototypeSceneGenerator.ScenePath);
            EditorSceneManager.OpenScene(PrototypeSceneGenerator.ScenePath);
            var approved = new SerializedObject(Object.FindAnyObjectByType<FirstPersonController>());
            string[] names = { "walkSpeed", "sprintSpeed", "acceleration", "verticalBobAmplitude", "lateralBobAmplitude" };
            float[] values = names.Select(name => approved.FindProperty(name).floatValue).ToArray();
            EditorSceneManager.OpenScene(CleaningSceneGenerator.ScenePath);
            var copied = new SerializedObject(Object.FindAnyObjectByType<FirstPersonController>());
            for (int index = 0; index < names.Length; index++)
                Assert.That(copied.FindProperty(names[index]).floatValue, Is.EqualTo(values[index]), names[index]);
            Assert.That(Object.FindObjectsByType<CleanableStain>(), Has.Length.EqualTo(2));
            Assert.That(Object.FindObjectsByType<CleanableStain>().Select(stain => stain.Identifier).Distinct().Count(), Is.EqualTo(2));
            Assert.That(Object.FindAnyObjectByType<ToolInventory>().Selected.Kind, Is.EqualTo(ToolKind.TrashBag));
            CollectionAssert.AreEqual(before, File.ReadAllBytes(PrototypeSceneGenerator.ScenePath));
        }

        [UnityTest]
        public IEnumerator Hito2RestoresMasksAndCountersBetweenSessions()
        {
            EditorSceneManager.OpenScene(CleaningSceneGenerator.ScenePath);
            bool expectReload = !EditorSettings.enterPlayModeOptionsEnabled ||
                (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) == 0;
            for (int session = 0; session < 2; session++)
            {
                yield return new EnterPlayMode(expectReload);
                yield return null;
                StainCounter counter = Object.FindAnyObjectByType<StainCounter>();
                Assert.That(counter.Total, Is.EqualTo(2));
                Assert.That(counter.Cleaned, Is.Zero);
                foreach (CleanableStain stain in Object.FindObjectsByType<CleanableStain>())
                {
                    Assert.That(stain.Progress, Is.Zero);
                    ToolDefinition tool = ScriptableObject.CreateInstance<ToolDefinition>();
                    tool.Configure(stain.RequiredTool, "Test", 1f, 10f);
                    Assert.That(stain.TryClean(tool, Vector2.one * 0.5f, 10f), Is.True);
                    Object.Destroy(tool);
                }
                Assert.That(counter.Cleaned, Is.EqualTo(2));
                yield return new ExitPlayMode();
            }
        }

        private CleanableStain CreateStain(StainSurface surface)
        {
            GameObject root = GameObject.CreatePrimitive(PrimitiveType.Quad);
            temporary.Add(root);
            root.SetActive(false);
            CleanableStain stain = root.AddComponent<CleanableStain>();
            stain.Configure("test-stain", surface, surface == StainSurface.Floor ? ToolKind.Mop : ToolKind.Sponge, 1f);
            root.SetActive(true);
            return stain;
        }

        private ToolDefinition CreateTool(ToolKind kind, float radius = 0.2f)
        {
            ToolDefinition definition = ScriptableObject.CreateInstance<ToolDefinition>();
            temporary.Add(definition);
            definition.Configure(kind, kind.ToString(), 1f, radius);
            return definition;
        }
    }
}
