#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AquiNoPasoNada.Tests
{
    public sealed class PlayerMobilityTests
    {
        private InputTestFixture inputs;
        private Keyboard keyboard;
        private FirstPersonController movement;
        private CharacterController character;
        private PlayerActivityState activity;
        private ActiveCapture capture;
        private float maximumHeight;

        [UnitySetUp]
        public IEnumerator LoadMission()
        {
            inputs = new InputTestFixture();
            inputs.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            InputSystem.AddDevice<Mouse>();
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito3_LaPedaDelViernes.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            movement = Object.FindAnyObjectByType<FirstPersonController>();
            character = movement.GetComponent<CharacterController>();
            activity = movement.GetComponent<PlayerActivityState>();
            capture = new ActiveCapture();
            activity.SetCaptureState(capture);
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Suelo de prueba de movilidad";
            ground.transform.position = new Vector3(20f, -0.15f, 0f);
            ground.transform.localScale = new Vector3(12f, 0.3f, 12f);
            Teleport(new Vector3(20f, 0.03f, 0f));
            yield return new WaitForSeconds(0.12f);
            Assert.That(character.isGrounded, Is.True);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            FurnitureCarryController carry = Object.FindAnyObjectByType<FurnitureCarryController>();
            if (carry != null) carry.Cancel();
            CursorCapture cursor = Object.FindAnyObjectByType<CursorCapture>();
            if (cursor != null) cursor.SetCaptured(false);
            Scene active = SceneManager.GetActiveScene();
            Scene cleanup = SceneManager.CreateScene("MobilityTestCleanup");
            SceneManager.SetActiveScene(cleanup);
            yield return SceneManager.UnloadSceneAsync(active);
            inputs?.TearDown();
        }

        [UnityTest]
        public IEnumerator JumpReachesExpectedHeightAndHoldingDoesNotRepeat()
        {
            float floor = movement.transform.position.y;
            inputs.Press(keyboard.spaceKey);
            yield return SampleHeight(1.5f);
            Assert.That(maximumHeight - floor, Is.InRange(0.8f, 1.2f));
            Assert.That(movement.transform.position.y, Is.EqualTo(floor).Within(0.04f));
            Assert.That(character.isGrounded, Is.True);
            inputs.Release(keyboard.spaceKey);
            yield return null;
        }

        [UnityTest]
        public IEnumerator SecondPressInAirCannotDoubleJump()
        {
            float floor = movement.transform.position.y;
            inputs.Press(keyboard.spaceKey);
            yield return null;
            inputs.Release(keyboard.spaceKey);
            yield return new WaitForSeconds(0.12f);
            Assert.That(character.isGrounded, Is.False);
            inputs.Press(keyboard.spaceKey);
            yield return SampleHeight(1.3f);
            inputs.Release(keyboard.spaceKey);
            Assert.That(maximumHeight - floor, Is.LessThan(1.21f));
            Assert.That(movement.transform.position.y, Is.EqualTo(floor).Within(0.04f));
        }

        [UnityTest]
        public IEnumerator CeilingStopsJumpAndPlayerLands()
        {
            CreateCeiling(new Vector3(20f, 2.3f, 0f), new Vector3(2f, 0.3f, 2f));
            float floor = movement.transform.position.y;
            inputs.Press(keyboard.spaceKey);
            yield return SampleHeight(0.8f);
            inputs.Release(keyboard.spaceKey);
            Assert.That(maximumHeight - floor, Is.InRange(0.1f, 0.43f));
            Assert.That(movement.transform.position.y, Is.EqualTo(floor).Within(0.04f));
            Assert.That(character.isGrounded, Is.True);
        }

        [UnityTest]
        public IEnumerator CrouchLowersBodyAndCameraWithoutMovingFeetThenRestores()
        {
            Vector3 foot = character.transform.position + character.center - Vector3.up * character.height * 0.5f;
            float cameraHeight = movement.CameraPivot.localPosition.y;
            float standingHeight = character.height;
            inputs.Press(keyboard.leftCtrlKey);
            yield return new WaitForSeconds(0.55f);
            Assert.That(movement.IsCrouching, Is.True);
            Assert.That(character.height, Is.EqualTo(1.05f).Within(0.01f));
            Assert.That(movement.CameraPivot.localPosition.y, Is.EqualTo(cameraHeight - 0.75f).Within(0.02f));
            Vector3 crouchedFoot = character.transform.position + character.center - Vector3.up * character.height * 0.5f;
            Assert.That(Vector3.Distance(foot, crouchedFoot), Is.LessThan(0.04f));
            inputs.Release(keyboard.leftCtrlKey);
            yield return new WaitForSeconds(0.65f);
            Assert.That(movement.IsCrouching, Is.False);
            Assert.That(character.height, Is.EqualTo(standingHeight).Within(0.001f));
            Assert.That(movement.CameraPivot.localPosition.y, Is.EqualTo(cameraHeight).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator StandingIsBlockedUntilPlayerLeavesLowCeiling()
        {
            inputs.Press(keyboard.leftCtrlKey);
            yield return new WaitForSeconds(0.55f);
            CreateCeiling(new Vector3(20f, 1.4f, 0f), new Vector3(2f, 0.3f, 1.6f));
            inputs.Release(keyboard.leftCtrlKey);
            inputs.Press(keyboard.spaceKey);
            yield return new WaitForSeconds(0.35f);
            inputs.Release(keyboard.spaceKey);
            Assert.That(movement.IsCrouching, Is.True);
            Assert.That(character.height, Is.LessThan(1.07f));
            Assert.That(movement.transform.position.y, Is.InRange(-0.05f, 0.05f));
            inputs.Press(keyboard.wKey);
            yield return new WaitForSeconds(0.9f);
            inputs.Release(keyboard.wKey);
            yield return new WaitForSeconds(0.65f);
            Assert.That(movement.transform.position.z, Is.GreaterThan(1.2f));
            Assert.That(movement.IsCrouching, Is.False);
            Assert.That(character.height, Is.EqualTo(1.8f).Within(0.001f));
        }

        [UnityTest]
        public IEnumerator CrouchLimitsSpeedEvenWithShift()
        {
            float[] distances = new float[3];
            for (int run = 0; run < distances.Length; run++)
            {
                Teleport(new Vector3(20f, 0.03f, -2f));
                if (run > 0) inputs.Press(keyboard.leftCtrlKey);
                if (run == 2) inputs.Press(keyboard.leftShiftKey);
                yield return new WaitForSeconds(0.55f);
                float start = movement.transform.position.z;
                inputs.Press(keyboard.wKey);
                yield return new WaitForSeconds(0.5f);
                inputs.Release(keyboard.wKey);
                inputs.Release(keyboard.leftCtrlKey);
                inputs.Release(keyboard.leftShiftKey);
                distances[run] = movement.transform.position.z - start;
                yield return new WaitForSeconds(0.65f);
            }
            Assert.That(distances[0], Is.GreaterThan(1.5f));
            Assert.That(distances[1], Is.GreaterThan(0.7f).And.LessThan(distances[0] * 0.7f));
            Assert.That(distances[2], Is.EqualTo(distances[1]).Within(0.16f));
        }

        [UnityTest]
        public IEnumerator ReleasedCaptureAndCompletedMissionBlockJumpAndCrouch()
        {
            for (int mode = 0; mode < 2; mode++)
            {
                if (mode == 0) capture.Captured = false;
                else activity.SetGameplayBlocked(true);
                Vector3 start = movement.transform.position;
                float height = character.height;
                inputs.Press(keyboard.spaceKey);
                inputs.Press(keyboard.leftCtrlKey);
                inputs.Press(keyboard.wKey);
                yield return new WaitForSeconds(0.3f);
                Assert.That(movement.transform.position, Is.EqualTo(start));
                Assert.That(character.height, Is.EqualTo(height));
                inputs.Release(keyboard.spaceKey);
                inputs.Release(keyboard.leftCtrlKey);
                inputs.Release(keyboard.wKey);
                capture.Captured = true;
                activity.SetGameplayBlocked(false);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator CarryingAllowsJumpAndCrouchAndKeepsOtherRestrictions()
        {
            CarryableFurniture chair = Object.FindAnyObjectByType<FurnitureCounter>().Items[0];
            Assert.That(chair.Interact(), Is.True);
            inputs.Press(keyboard.leftCtrlKey);
            yield return new WaitForSeconds(0.55f);
            Assert.That(movement.IsCrouching, Is.True);
            Assert.That(movement.SprintAllowed, Is.False);
            Assert.That(activity.CanUseTools, Is.False);
            inputs.Release(keyboard.leftCtrlKey);
            yield return new WaitForSeconds(0.65f);
            float floor = movement.transform.position.y;
            inputs.Press(keyboard.spaceKey);
            yield return SampleHeight(0.4f);
            inputs.Release(keyboard.spaceKey);
            Assert.That(maximumHeight - floor, Is.GreaterThan(0.6f));
            Assert.That(movement.GetComponent<FurnitureCarryController>().Current, Is.EqualTo(chair));
            Assert.That(activity.CanUseTools, Is.False);
        }

        [UnityTest]
        public IEnumerator MissionCleaningUsesDoubleSpeedAndStillRequiresCorrectTool()
        {
            movement.enabled = false;
            ToolInventory tools = movement.GetComponent<ToolInventory>();
            ToolCleaningController cleaning = movement.GetComponent<ToolCleaningController>();
            Assert.That(tools.CleaningSpeedMultiplier, Is.EqualTo(2f));
            foreach (StainSurface surface in new[] { StainSurface.Furniture, StainSurface.Floor })
            {
                CleanableStain stain = Object.FindObjectsByType<CleanableStain>().First(item => item.Surface == surface);
                CleanableStain reference = Object.Instantiate(stain);
                reference.transform.position = new Vector3(20f, 0.01f, 3f);
                Teleport(new Vector3(stain.transform.position.x, 0.03f, stain.transform.position.z - 1.2f));
                Camera camera = movement.GetComponentInChildren<Camera>();
                camera.transform.LookAt(stain.transform.position);
                Physics.SyncTransforms();
                tools.Select(ToolKind.TrashBag);
                cleaning.Tick(0.08f, true);
                Assert.That(stain.Progress, Is.Zero);
                Assert.That(Physics.Raycast(camera.transform.position, camera.transform.forward, out RaycastHit hit, 2.5f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore), Is.True);
                Assert.That(hit.collider.GetComponent<CleanableStain>(), Is.EqualTo(stain));
                tools.Select(stain.RequiredTool);
                Assert.That(reference.TryClean(tools.Selected, hit.textureCoord, 0.08f, 1f), Is.True);
                cleaning.Tick(0.08f, true);
                Assert.That(stain.Progress, Is.GreaterThan(reference.Progress * 1.8f));
                Assert.That(stain.IsCompleted, Is.False);
                Object.Destroy(reference.gameObject);
                yield return null;
            }
        }

        private IEnumerator SampleHeight(float duration)
        {
            maximumHeight = movement.transform.position.y;
            float end = Time.time + duration;
            while (Time.time < end)
            {
                maximumHeight = Mathf.Max(maximumHeight, movement.transform.position.y);
                yield return null;
            }
        }

        private void CreateCeiling(Vector3 position, Vector3 size)
        {
            GameObject ceiling = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ceiling.name = "Techo de prueba";
            ceiling.transform.SetPositionAndRotation(position, Quaternion.identity);
            ceiling.transform.localScale = size;
            Physics.SyncTransforms();
        }

        private void Teleport(Vector3 position)
        {
            character.enabled = false;
            movement.transform.SetPositionAndRotation(position, Quaternion.identity);
            character.enabled = true;
            Physics.SyncTransforms();
        }

        private sealed class ActiveCapture : IPlayerControlState
        {
            public bool Captured { get; set; } = true;
            public bool IsCaptured => Captured;
        }
    }
}
#endif
