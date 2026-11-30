#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace AquiNoPasoNada.Tests
{
    [TestFixture("Assets/_Project/Scenes/Hito3_LaPedaDelViernes.unity")]
    [TestFixture("Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity")]
    public sealed class MissionGameplayTests
    {
        private readonly string scenePath;
        private InputTestFixture inputs;
        private Keyboard keyboard;
        private Mouse mouse;
        private GameObject player;
        private Camera camera;
        private FirstPersonController movement;
        private FurnitureCarryController carry;
        private PlayerActivityState activity;
        private FurnitureCounter furniture;
        private MissionManager mission;

        public MissionGameplayTests(string path)
        {
            scenePath = path;
        }

        [UnitySetUp]
        public IEnumerator LoadMission()
        {
            inputs = new InputTestFixture();
            inputs.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            EditorSceneManager.LoadSceneInPlayMode(scenePath,
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            CachePlayer();
            yield return null;
        }

        private void CachePlayer()
        {
            movement = Object.FindAnyObjectByType<FirstPersonController>();
            player = movement.gameObject;
            movement.enabled = false;
            camera = player.GetComponentInChildren<Camera>();
            carry = player.GetComponent<FurnitureCarryController>();
            activity = player.GetComponent<PlayerActivityState>();
            activity.SetCaptureState(new ActiveCapture());
            furniture = Object.FindAnyObjectByType<FurnitureCounter>();
            mission = Object.FindAnyObjectByType<MissionManager>();
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (carry != null) carry.Cancel();
            CursorCapture cursor = Object.FindAnyObjectByType<CursorCapture>();
            if (cursor != null) cursor.SetCaptured(false);
            Scene active = SceneManager.GetActiveScene();
            Scene cleanup = SceneManager.CreateScene("MissionTestCleanup");
            SceneManager.SetActiveScene(cleanup);
            yield return SceneManager.UnloadSceneAsync(active);
            inputs?.TearDown();
        }

        [UnityTest]
        public IEnumerator ECanPickUpAndDropWithoutImmediatelyPickingAgain()
        {
            CarryableFurniture chair = furniture.Items[0];
            Vector3 start = chair.transform.position;
            Quaternion rotation = chair.transform.rotation;
            Teleport(start + Vector3.back * 1.1f + Vector3.up * 0.03f);
            camera.transform.LookAt(chair.GetComponent<Collider>().bounds.center);
            inputs.Press(keyboard.eKey);
            yield return null;
            inputs.Release(keyboard.eKey);
            yield return null;
            Assert.That(carry.Current, Is.EqualTo(chair));
            Assert.That(chair.transform.parent, Is.EqualTo(camera.transform));
            Assert.That(chair.GetComponentsInChildren<Collider>().All(item => !item.enabled), Is.True);
            Assert.That(chair.Destination.gameObject.activeSelf, Is.True);
            camera.transform.rotation=Quaternion.LookRotation(camera.transform.position-chair.Destination.position);
            inputs.Press(keyboard.eKey);
            yield return null;
            inputs.Release(keyboard.eKey);
            yield return null;
            Assert.That(carry.Current, Is.Null);
            Assert.That(Vector3.Distance(chair.transform.position,player.transform.position),Is.LessThan(2.5f));
            Assert.That(chair.GetComponent<Rigidbody>().isKinematic,Is.False);
            Assert.That(chair.GetComponent<Collider>().enabled, Is.True);
            Assert.That(furniture.Placed, Is.Zero);
        }

        [UnityTest]
        public IEnumerator ChairPlacesOnlyAfterEAtItsOwnClearDestination()
        {
            CarryableFurniture chair = furniture.Items[0];
            Assert.That(chair.Interact(), Is.True);
            Teleport(furniture.Items[1].Destination.position + Vector3.back * 0.85f + Vector3.up * 0.03f);
            camera.transform.rotation=Quaternion.LookRotation(camera.transform.position-chair.Destination.position);
            Assert.That(carry.TryPlaceCurrent(), Is.False);
            Assert.That(furniture.Items[1].IsPlaced,Is.False);
            Teleport(chair.Destination.position + Vector3.back * 0.85f + Vector3.up * 0.03f);
            camera.transform.LookAt(chair.Destination.position+Vector3.up*.55f);
            yield return null;
            yield return null;
            Assert.That(chair.IsPlaced,Is.False);
            inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null;
            Assert.That(chair.IsPlaced, Is.True);
            Assert.That(chair.transform.position, Is.EqualTo(chair.Destination.position));
            Assert.That(furniture.Placed, Is.EqualTo(1));
            Assert.That(carry.Current, Is.Null);
            Assert.That(chair.Interact(), Is.False);
            Assert.That(carry.TryBegin(chair), Is.False);
            Assert.That(furniture.Placed, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator OccupiedDestinationAndWallPreventPlacement()
        {
            CarryableFurniture chair = furniture.Items[0];
            Assert.That(chair.Interact(), Is.True);
            Teleport(chair.Destination.position + Vector3.back * 0.85f + Vector3.up * 0.03f);
            camera.transform.LookAt(chair.Destination.position+Vector3.up*.55f);
            GameObject blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blocker.transform.position = chair.Destination.position + Vector3.up * 0.5f;
            blocker.transform.localScale = new Vector3(0.6f, 1f, 0.6f);
            Physics.SyncTransforms();
            Assert.That(carry.TryPlaceCurrent(), Is.False);
            blocker.transform.position = chair.Destination.position + new Vector3(0f, 1.2f, -0.47f);
            blocker.transform.localScale = new Vector3(1.2f, 2.4f, 0.08f);
            Physics.SyncTransforms();
            Assert.That(carry.TryPlaceCurrent(), Is.False);
            Assert.That(chair.IsPlaced, Is.False);
            Object.Destroy(blocker);
            yield return null;
            yield return null;
            Assert.That(chair.IsPlaced,Is.False);
            inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null;
            Assert.That(chair.IsPlaced, Is.True);
            Assert.That(furniture.Placed, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator CarryingBlocksSecondChairToolsTrashAndSprint()
        {
            Assert.That(furniture.Items[0].Interact(), Is.True);
            Assert.That(furniture.Items[1].Interact(), Is.False);
            Assert.That(carry.TryBegin(furniture.Items[1]), Is.False);
            Assert.That(movement.SprintAllowed, Is.False);
            ToolInventory tools = player.GetComponent<ToolInventory>();
            ToolKind previous = tools.Selected.Kind;
            inputs.Press(keyboard.digit2Key);
            yield return null;
            inputs.Release(keyboard.digit2Key);
            yield return null;
            Assert.That(tools.Selected.Kind, Is.EqualTo(previous));
            CleanableStain stain = Object.FindObjectsByType<CleanableStain>().First(item => item.Surface == StainSurface.Furniture);
            camera.transform.LookAt(stain.transform.position);
            player.GetComponent<ToolCleaningController>().Tick(100f, true);
            Assert.That(stain.Progress, Is.Zero);
            Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(), Is.False);
            Assert.That(Object.FindAnyObjectByType<TrashCounter>().Collected, Is.Zero);
            carry.Cancel();
            Assert.That(movement.SprintAllowed, Is.True);
        }

        [UnityTest]
        public IEnumerator ShiftDoesNotIncreaseMovementSpeedWhileCarrying()
        {
            Assert.That(furniture.Items[0].Interact(), Is.True);
            float ordinary = 0f;
            float shifted = 0f;
            for (int run = 0; run < 2; run++)
            {
                movement.enabled = false;
                Teleport(new Vector3(-0.7f, 0.03f, -2.3f));
                player.transform.rotation = Quaternion.identity;
                movement.enabled = true;
                movement.Configure(movement.CameraPivot, activity);
                Vector3 start = player.transform.position;
                inputs.Press(keyboard.wKey);
                if (run == 1) inputs.Press(keyboard.leftShiftKey);
                yield return new WaitForSeconds(0.5f);
                inputs.Release(keyboard.wKey);
                inputs.Release(keyboard.leftShiftKey);
                yield return null;
                float distance = player.transform.position.z - start.z;
                if (run == 0) ordinary = distance;
                else shifted = distance;
            }
            Assert.That(ordinary, Is.GreaterThan(0.5f));
            Assert.That(shifted, Is.EqualTo(ordinary).Within(0.18f));
            movement.enabled = false;
        }

        [UnityTest]
        public IEnumerator TabTutorialAndClientMessagesAreAvailableWithoutModalInterruptions()
        {
            MissionHud hud = Object.FindAnyObjectByType<MissionHud>();
            MissionNotifications messages = Object.FindAnyObjectByType<MissionNotifications>();
            MissionTutorial tutorial = Object.FindAnyObjectByType<MissionTutorial>();
            Assert.That(messages.CurrentMessage, Is.EqualTo(mission.Definition.Introduction));
            Assert.That(tutorial.CurrentMessage, Does.Contain("WASD"));
            inputs.Press(keyboard.tabKey);
            yield return null;
            inputs.Release(keyboard.tabKey);
            yield return null;
            Assert.That(hud.ObjectivesVisible, Is.True);
            Assert.That(activity.GameplayBlocked, Is.False);
            inputs.Press(keyboard.tabKey);
            yield return null;
            inputs.Release(keyboard.tabKey);
            yield return null;
            Assert.That(hud.ObjectivesVisible, Is.False);
            Object.FindObjectsByType<TrashPickup>()[0].Interact();
            Assert.That(tutorial.CurrentMessage, Does.Contain("Esponja"));
        }

        [UnityTest]
        public IEnumerator LastRequiredObjectiveCompletesOnceShowsResultsAndSafeHome()
        {
            var messages = new List<string>();
            Object.FindAnyObjectByType<MissionNotifications>().Changed += text => messages.Add(text);
            int completions = 0;
            mission.Completed += () => completions++;
            foreach (TrashPickup trash in Object.FindObjectsByType<TrashPickup>())
                Assert.That(trash.Interact(), Is.True);
            foreach (CleanableStain stain in Object.FindObjectsByType<CleanableStain>())
                FinishStain(stain);
            Assert.That(mission.IsCompleted, Is.False);
            Assert.That(mission.Progress.DisplayPercent, Is.EqualTo(80));
            foreach (CarryableFurniture chair in furniture.Items)
            {
                Assert.That(chair.Interact(), Is.True);
                Teleport(chair.Destination.position + Vector3.back * 0.85f + Vector3.up * 0.03f);
                camera.transform.LookAt(chair.Destination.position+Vector3.up*.55f);
                Assert.That(carry.TryPlaceCurrent(), Is.True);
            }
            yield return null;
            Assert.That(mission.IsCompleted, Is.True);
            Assert.That(mission.Progress.DisplayPercent, Is.EqualTo(100));
            Assert.That(completions, Is.EqualTo(1));
            Assert.That(activity.GameplayBlocked, Is.True);
            Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(), Is.False);
            Assert.That(messages, Does.Contain(mission.Definition.MidpointMessage));
            Assert.That(messages, Does.Contain(mission.Definition.CompletionMessage));
            MissionHud hud = Object.FindAnyObjectByType<MissionHud>();
            Assert.That(hud.ResultsVisible, Is.True);
            TMP_Text result = Object.FindObjectsByType<TMP_Text>().Single(text => text.name == "Resumen del contrato");
            Assert.That(result.text, Does.Contain("$350").And.Contain("16/16").And.Contain("7/7").And.Contain("2/2"));
            player.GetComponent<CursorCapture>().SetCaptured(true);
            Assert.That(player.GetComponent<CursorCapture>().CaptureRequested, Is.False);
            hud.ShowHome();
            Assert.That(hud.HomeVisible, Is.True);
            Assert.That(hud.ResultsVisible, Is.False);
            hud.ShowResults();
            Assert.That(hud.ResultsVisible, Is.True);
            Assert.That(completions, Is.EqualTo(1));
            Button restart = Object.FindObjectsByType<Button>(FindObjectsInactive.Include).Single(button => button.name == "Reiniciar misión");
            Vector2 buttonPosition = RectTransformUtility.WorldToScreenPoint(null, restart.transform.position);
            inputs.Set(mouse.position, buttonPosition);
            yield return null;
            inputs.Press(mouse.leftButton);
            yield return null;
            inputs.Release(mouse.leftButton);
            yield return null;
            yield return null;
            CachePlayer();
            AssertInitialState();
        }

        [UnityTest]
        public IEnumerator RestartDuringCarryRestoresAllObjectives()
        {
            Object.FindObjectsByType<TrashPickup>()[0].Interact();
            Assert.That(furniture.Items[0].Interact(), Is.True);
            Object.FindAnyObjectByType<MissionSession>().Restart();
            yield return null;
            CachePlayer();
            AssertInitialState();
            Assert.That(furniture.Items.All(item => item.GetComponent<Collider>().enabled), Is.True);
        }

        private void AssertInitialState()
        {
            Assert.That(Object.FindAnyObjectByType<TrashCounter>().Collected, Is.Zero);
            Assert.That(Object.FindAnyObjectByType<StainCounter>().Cleaned, Is.Zero);
            Assert.That(furniture.Placed, Is.Zero);
            Assert.That(mission.Progress.DisplayPercent, Is.Zero);
            Assert.That(mission.IsCompleted, Is.False);
            Assert.That(carry.IsCarrying, Is.False);
            Assert.That(activity.GameplayBlocked, Is.False);
        }

        private void FinishStain(CleanableStain stain)
        {
            ToolDefinition tool = ScriptableObject.CreateInstance<ToolDefinition>();
            tool.Configure(stain.RequiredTool, "Test", 1f, 10f);
            Assert.That(stain.TryClean(tool, Vector2.one * 0.5f, 100f), Is.True);
            Object.Destroy(tool);
        }

        private void Teleport(Vector3 position)
        {
            CharacterController character = player.GetComponent<CharacterController>();
            character.enabled = false;
            player.transform.position = position;
            character.enabled = true;
            Physics.SyncTransforms();
        }

        private sealed class ActiveCapture : IPlayerControlState
        {
            public bool IsCaptured => true;
        }
    }
}
#endif
