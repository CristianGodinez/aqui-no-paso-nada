#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AquiNoPasoNada.Tests
{
    public sealed class CleaningGameplayTests
    {
        private InputTestFixture inputs;
        private Keyboard keyboard;
        private Mouse mouse;
        private GameObject player;
        private Camera camera;
        private ToolInventory tools;
        private ToolCleaningController cleaning;
        private CleanableStain table;
        private CleanableStain floor;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            inputs = new InputTestFixture();
            inputs.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito2_Limpieza.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            player = Object.FindAnyObjectByType<FirstPersonController>().gameObject;
            player.GetComponent<FirstPersonController>().enabled = false;
            camera = player.GetComponentInChildren<Camera>();
            tools = player.GetComponent<ToolInventory>();
            cleaning = player.GetComponent<ToolCleaningController>();
            player.GetComponent<CursorCapture>().SetCaptured(true);
            var gate = new ActiveControls();
            tools.SetControlState(gate);
            cleaning.Configure(camera, gate);
            player.GetComponent<PlayerInteractor>().Configure(camera, gate);
            table = Object.FindObjectsByType<CleanableStain>().Single(item => item.Surface == StainSurface.Furniture);
            floor = Object.FindObjectsByType<CleanableStain>().Single(item => item.Surface == StainSurface.Floor);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (player != null)
                player.GetComponent<CursorCapture>().SetCaptured(false);
            Scene scene = SceneManager.GetActiveScene();
            Scene cleanup = SceneManager.CreateScene("CleaningTestCleanup");
            SceneManager.SetActiveScene(cleanup);
            yield return SceneManager.UnloadSceneAsync(scene);
            inputs?.TearDown();
        }

        [UnityTest]
        public IEnumerator NumberKeysSelectThreeToolsAndUpdateHud()
        {
            Assert.That(tools.Selected.Kind, Is.EqualTo(ToolKind.TrashBag));
            inputs.Press(keyboard.digit2Key);
            yield return null;
            inputs.Release(keyboard.digit2Key);
            yield return null;
            Assert.That(tools.Selected.Kind, Is.EqualTo(ToolKind.Sponge));
            Assert.That(Object.FindObjectsByType<TMP_Text>().Any(label => label.text.Contains("HERRAMIENTA: ESPONJA")), Is.True);
            inputs.Press(keyboard.digit3Key);
            yield return null;
            inputs.Release(keyboard.digit3Key);
            yield return null;
            Assert.That(tools.Selected.Kind, Is.EqualTo(ToolKind.Mop));
            inputs.Press(keyboard.digit1Key);
            yield return null;
            inputs.Release(keyboard.digit1Key);
            yield return null;
            Assert.That(tools.Selected.Kind, Is.EqualTo(ToolKind.TrashBag));
        }

        [UnityTest]
        public IEnumerator HeldClickCleansLocallyAndReleaseStopsProgress()
        {
            AimAt(table, new Vector3(-0.6f, 0.02f, -1.1f));
            tools.Select(ToolKind.Sponge);
            inputs.Press(mouse.leftButton);
            yield return new WaitForSeconds(0.4f);
            inputs.Release(mouse.leftButton);
            yield return null;
            Assert.That(table.Progress, Is.InRange(0.001f, 0.9f));
            float stoppedProgress = table.Progress;
            yield return new WaitForSeconds(0.25f);
            Assert.That(table.Progress, Is.EqualTo(stoppedProgress).Within(0.000001f));
            Assert.That(cleaning.IsCleaning, Is.False);
            Assert.That(floor.Progress, Is.Zero);
            Color center = table.RuntimeMask.GetPixel(64, 64);
            Color distant = table.RuntimeMask.GetPixel(95, 64);
            Assert.That(center.a, Is.LessThan(distant.a));
        }

        [UnityTest]
        public IEnumerator WrongToolAndLookingAwayDoNotAdvanceCleaning()
        {
            AimAt(table, new Vector3(-0.6f, 0.02f, -1.1f));
            tools.Select(ToolKind.Mop);
            inputs.Press(mouse.leftButton);
            yield return new WaitForSeconds(0.2f);
            Assert.That(table.Progress, Is.Zero);
            Assert.That(cleaning.Context, Does.Contain("ESPONJA"));
            tools.Select(ToolKind.Sponge);
            yield return new WaitForSeconds(0.2f);
            Assert.That(table.Progress, Is.GreaterThan(0f));
            camera.transform.rotation = Quaternion.LookRotation(Vector3.back);
            yield return null;
            float before = table.Progress;
            yield return new WaitForSeconds(0.2f);
            inputs.Release(mouse.leftButton);
            Assert.That(table.Progress, Is.EqualTo(before));
            Assert.That(cleaning.IsCleaning, Is.False);
        }

        [UnityTest]
        public IEnumerator MopCleansFloorAndObstacleBlocksCleaning()
        {
            AimAt(floor, new Vector3(1.7f, 0.02f, -0.2f));
            tools.Select(ToolKind.Mop);
            var blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blocker.transform.position = Vector3.Lerp(camera.transform.position, floor.transform.position, 0.5f);
            blocker.transform.localScale = new Vector3(0.8f, 0.8f, 0.2f);
            Physics.SyncTransforms();
            inputs.Press(mouse.leftButton);
            yield return new WaitForSeconds(0.2f);
            Assert.That(floor.Progress, Is.Zero);
            Object.Destroy(blocker);
            yield return null;
            yield return new WaitForSeconds(0.3f);
            inputs.Release(mouse.leftButton);
            Assert.That(floor.Progress, Is.GreaterThan(0f));
        }

        [UnityTest]
        public IEnumerator BottleCanOnlyBeCollectedWithBag()
        {
            TrashPickup bottle = Object.FindAnyObjectByType<TrashPickup>();
            player.transform.position = new Vector3(0f, 0.02f, -1f);
            camera.transform.LookAt(bottle.transform.position + Vector3.up * 0.45f);
            Physics.SyncTransforms();
            tools.Select(ToolKind.Sponge);
            inputs.Press(keyboard.eKey);
            yield return null;
            inputs.Release(keyboard.eKey);
            yield return null;
            Assert.That(bottle.IsCollected, Is.False);
            yield return null;
            tools.Select(ToolKind.TrashBag);
            inputs.Press(keyboard.eKey);
            yield return null;
            inputs.Release(keyboard.eKey);
            yield return null;
            Assert.That(bottle.IsCollected, Is.True);
            Assert.That(Object.FindAnyObjectByType<TrashCounter>().Collected, Is.EqualTo(1));
        }

        private void AimAt(CleanableStain stain, Vector3 position)
        {
            player.transform.position = position;
            camera.transform.LookAt(stain.transform.position);
            Physics.SyncTransforms();
        }

        [UnityTest]
        public IEnumerator DistantStainShowsApproachHintAndCannotBeCleaned()
        {
            AimAt(table, new Vector3(-0.6f, 0.02f, -2.1f));
            tools.Select(ToolKind.Sponge);
            inputs.Press(mouse.leftButton);
            yield return new WaitForSeconds(0.2f);
            Assert.That(cleaning.FocusedStain, Is.EqualTo(table));
            Assert.That(cleaning.Context, Does.Contain("Acércate"));
            Assert.That(cleaning.CanCleanFocusedStain, Is.False);
            Assert.That(table.Progress, Is.Zero);
            TMP_Text crosshair = Object.FindObjectsByType<TMP_Text>().Single(label => label.name == "Mira");
            Assert.That(crosshair.color.r, Is.GreaterThan(crosshair.color.g));
            AimAt(table, new Vector3(-0.6f, 0.02f, -1.1f));
            yield return new WaitForSeconds(0.2f);
            inputs.Release(mouse.leftButton);
            Assert.That(table.Progress, Is.GreaterThan(0f));
            Assert.That(cleaning.CanCleanFocusedStain, Is.True);
            Assert.That(crosshair.color.g, Is.GreaterThan(crosshair.color.r));
        }

        [UnityTest]
        public IEnumerator BottleCanBeCollectedWithSlightMissNearItsVisibleEdge()
        {
            tools.Select(ToolKind.TrashBag);
            TrashPickup bottle = Object.FindAnyObjectByType<TrashPickup>();
            player.transform.position = new Vector3(0f, 0.02f, -1f);
            Bounds bounds = bottle.GetComponent<Collider>().bounds;
            camera.transform.LookAt(new Vector3(bounds.max.x + 0.01f, bounds.center.y, bounds.min.z));
            Physics.SyncTransforms();
            Ray exactRay = camera.ScreenPointToRay(camera.pixelRect.center);
            if (Physics.Raycast(exactRay, out RaycastHit exactHit, 2.5f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                Assert.That(exactHit.collider.GetComponentInParent<TrashPickup>(), Is.Not.EqualTo(bottle));
            yield return null;
            inputs.Press(keyboard.eKey);
            yield return null;
            inputs.Release(keyboard.eKey);
            yield return null;
            Assert.That(bottle.IsCollected, Is.True);
        }

        [UnityTest]
        public IEnumerator CrosshairGlyphIsCenteredOnCameraViewport()
        {
            Canvas.ForceUpdateCanvases();
            TMP_Text crosshair = Object.FindObjectsByType<TMP_Text>().Single(label => label.name == "Mira");
            crosshair.ForceMeshUpdate(true, true);
            TMP_CharacterInfo glyph = crosshair.textInfo.characterInfo[0];
            Vector3 center = crosshair.transform.TransformPoint((glyph.bottomLeft + glyph.topRight) * 0.5f);
            Vector2 screenCenter = RectTransformUtility.WorldToScreenPoint(null, center);
            Assert.That(Vector2.Distance(screenCenter, camera.pixelRect.center), Is.LessThan(0.1f));
            yield return null;
        }

        [UnityTest]
        public IEnumerator DepletedContactExplainsThatRemainingDirtIsElsewhere()
        {
            AimAt(table, new Vector3(-0.6f, 0.02f, -1.1f));
            tools.Select(ToolKind.Sponge);
            cleaning.Tick(20f, true);
            cleaning.Tick(0.1f, true);
            Assert.That(table.Progress, Is.GreaterThan(0f).And.LessThan(1f));
            Assert.That(table.IsCompleted, Is.False);
            Assert.That(cleaning.IsCleaning, Is.False);
            Assert.That(cleaning.Context, Does.Contain("suciedad restante"));
            yield return null;
        }

        private sealed class ActiveControls : IPlayerControlState
        {
            public bool IsCaptured => true;
        }
    }
}
#endif
