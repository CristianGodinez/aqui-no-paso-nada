#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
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
    public sealed class RevisionCleaningTests
    {
        private InputTestFixture inputs;
        private FirstPersonController player;
        private Camera camera;

        [UnitySetUp]
        public IEnumerator LoadRevision()
        {
            inputs = new InputTestFixture(); inputs.Setup();
            InputSystem.AddDevice<Keyboard>(); InputSystem.AddDevice<Mouse>();
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            player = Object.FindAnyObjectByType<FirstPersonController>();
            player.enabled = false;
            player.GetComponent<PlayerActivityState>().SetCaptureState(new ActiveCapture());
            camera = player.GetComponentInChildren<Camera>();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (player != null) player.GetComponent<CursorCapture>().SetCaptured(false);
            Scene active = SceneManager.GetActiveScene();
            Scene cleanup = SceneManager.CreateScene("RevisionCleaningCleanup");
            SceneManager.SetActiveScene(cleanup);
            yield return SceneManager.UnloadSceneAsync(active);
            inputs?.TearDown();
        }

        [UnityTest]
        public IEnumerator EveryRepositionedTrashCanBeCollectedThroughTheInteractor()
        {
            foreach (TrashPickup trash in Object.FindObjectsByType<TrashPickup>().OrderBy(item => item.name))
            {
                MoveToApproach(trash);
                Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(), Is.True, trash.name);
                Assert.That(trash.IsCollected, Is.True);
                yield return null;
            }
            Assert.That(Object.FindAnyObjectByType<TrashCounter>().Collected, Is.EqualTo(16));
        }

        [UnityTest]
        public IEnumerator AllSevenStainsCanBeCleanedBySweepingFromClearStandingPositions()
        {
            foreach (TrashPickup trash in Object.FindObjectsByType<TrashPickup>()) trash.Interact();
            ToolInventory inventory = player.GetComponent<ToolInventory>();
            ToolCleaningController cleaning = player.GetComponent<ToolCleaningController>();
            foreach (CleanableStain stain in Object.FindObjectsByType<CleanableStain>().OrderBy(item => item.Identifier))
            {
                MoveToApproach(stain);
                inventory.Select(stain.RequiredTool);
                for (int x = 0; x < 9 && !stain.IsCompleted; x++)
                for (int y = 0; y < 9 && !stain.IsCompleted; y++)
                {
                    Vector2 uv = new Vector2(0.08f + x * 0.105f, 0.08f + y * 0.105f);
                    camera.transform.LookAt(stain.transform.TransformPoint(new Vector3(uv.x - 0.5f, uv.y - 0.5f, 0f)));
                    cleaning.Tick(1f, true);
                }
                Assert.That(stain.IsCompleted, Is.True, "No se pudo barrer toda la mancha: " + stain.Identifier + " progreso " + stain.Progress);
                cleaning.Tick(0f, false);
                yield return null;
            }
            Assert.That(Object.FindAnyObjectByType<StainCounter>().Cleaned, Is.EqualTo(7));
        }

        private void MoveToApproach(Component target)
        {
            Vector3 point = target.GetComponent<Collider>().bounds.center;
            var buffer = new Collider[32];
            bool found = false;
            Vector3 chosen = Vector3.zero;
            float closest = float.MaxValue;
            for (int x = 0; x <= 40; x++)
            for (int z = 0; z <= 42; z++)
            {
                Vector3 foot = new Vector3(-4f + x * 0.2f, 0.035f, -4f + z * 0.2f);
                Vector3 origin = foot + Vector3.up * 1.62f;
                Vector3 delta = point - origin;
                if (delta.magnitude > 2.25f || delta.sqrMagnitude >= closest) continue;
                int count = Physics.OverlapCapsuleNonAlloc(foot + Vector3.up * 0.3f, foot + Vector3.up * 1.5f,
                    0.28f, buffer, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                bool clear = count < buffer.Length;
                for (int index = 0; index < count; index++)
                    if (!buffer[index].transform.IsChildOf(player.transform)) clear = false;
                if (!clear || !Physics.Raycast(origin, delta.normalized, out RaycastHit hit, 2.25f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ||
                    (hit.collider.transform != target.transform && !hit.collider.transform.IsChildOf(target.transform))) continue;
                chosen = foot; closest = delta.sqrMagnitude; found = true;
            }
            Assert.That(found, Is.True, "Sin aproximación: " + target.name);
            CharacterController character = player.GetComponent<CharacterController>();
            character.enabled = false; player.transform.position = chosen; character.enabled = true;
            camera.transform.LookAt(point); Physics.SyncTransforms();
        }

        private sealed class ActiveCapture : IPlayerControlState { public bool IsCaptured => true; }
    }
}
#endif
