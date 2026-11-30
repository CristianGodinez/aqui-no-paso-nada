#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Player;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AquiNoPasoNada.Tests
{
    public sealed class PrototypeGameplayTests
    {
        private InputTestFixture inputs;
        private Keyboard keyboard;
        private Mouse mouse;
        private FirstPersonController player;
        private CursorCapture cursor;
        private PlayerInteractor interactor;
        private TrashPickup bottle;
        private TrashCounter counter;
        private Camera camera;

        [UnitySetUp]
        public IEnumerator LoadPrototype()
        {
            inputs = new InputTestFixture();
            inputs.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito1_Prototipo.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            player = Object.FindAnyObjectByType<FirstPersonController>();
            cursor = player.GetComponent<CursorCapture>();
            interactor = player.GetComponent<PlayerInteractor>();
            bottle = Object.FindAnyObjectByType<TrashPickup>();
            counter = Object.FindAnyObjectByType<TrashCounter>();
            camera = player.GetComponentInChildren<Camera>();
            cursor.SetCaptured(true);
            var requestedControls = new RequestedCursorState(cursor);
            player.Configure(camera.transform, requestedControls);
            interactor.Configure(camera, requestedControls);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator ReleaseCursor()
        {
            if (cursor != null)
                cursor.SetCaptured(false);
            Scene prototype = player != null ? player.gameObject.scene : SceneManager.GetActiveScene();
            Scene cleanup = SceneManager.CreateScene("PrototypeTestCleanup");
            SceneManager.SetActiveScene(cleanup);
            yield return SceneManager.UnloadSceneAsync(prototype);
            inputs?.TearDown();
        }

        [UnityTest]
        public IEnumerator KeyboardMovementCollidesWithTableAndStaysOnFloor()
        {
            Vector3 start = player.transform.position;
            inputs.Press(keyboard.wKey);
            yield return new WaitForSeconds(1.5f);
            inputs.Release(keyboard.wKey);
            Assert.That(player.transform.position.z, Is.GreaterThan(start.z + 0.5f));
            Assert.That(player.transform.position.z, Is.LessThan(-0.25f));
            Assert.That(player.transform.position.y, Is.InRange(-0.08f, 0.1f));
        }

        [UnityTest]
        public IEnumerator MouseRotatesCameraAndClampsPitch()
        {
            float yaw = player.transform.eulerAngles.y;
            inputs.Set(mouse.delta, new Vector2(200f, 10000f));
            yield return null;
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(yaw, player.transform.eulerAngles.y)), Is.GreaterThan(1f));
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(0f, camera.transform.localEulerAngles.x)), Is.LessThanOrEqualTo(80.01f));
            Assert.That(Mathf.Abs(Mathf.DeltaAngle(0f, camera.transform.localEulerAngles.x)), Is.GreaterThan(1f));
        }

        [UnityTest]
        public IEnumerator ECollectsBottleOnceAndUpdatesHud()
        {
            MovePlayerNearBottle();
            yield return null;
            Assert.That(interactor.CurrentPrompt, Does.Contain("[E]"));
            inputs.Press(keyboard.eKey);
            yield return null;
            inputs.Release(keyboard.eKey);
            yield return null;
            Assert.That(bottle.gameObject.activeSelf, Is.False);
            Assert.That(counter.Collected, Is.EqualTo(1));
            Assert.That(counter.Total, Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<TMP_Text>().Any(text => text.text.Contains("1 / 1")), Is.True);
            Assert.That(bottle.Interact(), Is.False);
            Assert.That(interactor.TryInteract(), Is.False);
            Assert.That(counter.Collected, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator InteractionRejectsDistanceAndObstacles()
        {
            camera.transform.LookAt(bottle.transform.position + Vector3.up * 0.45f);
            Physics.SyncTransforms();
            Assert.That(interactor.TryInteract(), Is.False);
            MovePlayerNearBottle();
            var obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obstacle.transform.position = Vector3.Lerp(camera.transform.position, bottle.transform.position + Vector3.up * 0.45f, 0.5f);
            obstacle.transform.localScale = new Vector3(1f, 1f, 0.1f);
            Physics.SyncTransforms();
            Assert.That(interactor.TryInteract(), Is.False);
            Assert.That(counter.Collected, Is.Zero);
            Object.Destroy(obstacle);
            yield return null;
            Physics.SyncTransforms();
            Assert.That(interactor.TryInteract(), Is.True);
        }

        [UnityTest]
        public IEnumerator EscapeBlocksMovementAndInteractionUntilClick()
        {
            if (!cursor.IsCaptured)
                Assert.Ignore("Unity batch no dispone de captura real del cursor; comprobar Escape y clic en Game manualmente.");

            player.Configure(camera.transform, cursor);
            interactor.Configure(camera, cursor);
            MovePlayerNearBottle();
            inputs.Press(keyboard.escapeKey);
            yield return null;
            inputs.Release(keyboard.escapeKey);
            Assert.That(cursor.IsCaptured, Is.False);
            Vector3 start = player.transform.position;
            inputs.Press(keyboard.wKey);
            inputs.Press(keyboard.eKey);
            yield return new WaitForSeconds(0.2f);
            inputs.Release(keyboard.wKey);
            inputs.Release(keyboard.eKey);
            Assert.That(player.transform.position, Is.EqualTo(start));
            Assert.That(counter.Collected, Is.Zero);
            inputs.Press(mouse.leftButton);
            yield return null;
            inputs.Release(mouse.leftButton);
            Assert.That(cursor.IsCaptured, Is.True);
        }

        private void MovePlayerNearBottle()
        {
            CharacterController character = player.GetComponent<CharacterController>();
            character.enabled = false;
            player.transform.position = new Vector3(0f, 0.02f, -1f);
            character.enabled = true;
            camera.transform.LookAt(bottle.transform.position + Vector3.up * 0.45f);
            Physics.SyncTransforms();
        }

        private sealed class RequestedCursorState : IPlayerControlState
        {
            private readonly CursorCapture cursor;

            public RequestedCursorState(CursorCapture cursorCapture)
            {
                cursor = cursorCapture;
            }

            public bool IsCaptured => cursor.CaptureRequested;
        }
    }
}
#endif
