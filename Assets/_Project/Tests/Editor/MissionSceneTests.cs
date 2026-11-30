using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AquiNoPasoNada.Tests
{
    public sealed class MissionSceneTests
    {
        [SetUp]
        public void OpenMission()
        {
            EditorSceneManager.OpenScene(MissionSceneGenerator.ScenePath);
            Physics.SyncTransforms();
        }

        [Test]
        public void MissionContainsRequiredCountsAndComponents()
        {
            Assert.That(Object.FindObjectsByType<TrashPickup>(), Has.Length.EqualTo(16));
            Assert.That(Object.FindObjectsByType<CleanableStain>(), Has.Length.EqualTo(7));
            Assert.That(Object.FindObjectsByType<CleanableStain>().Count(item => item.Surface == StainSurface.Floor), Is.EqualTo(3));
            Assert.That(Object.FindObjectsByType<CarryableFurniture>(), Has.Length.EqualTo(2));
            Assert.That(Object.FindObjectsByType<CarryableFurniture>().Select(item => item.Identifier).Distinct().Count(), Is.EqualTo(2));
            Assert.That(Object.FindAnyObjectByType<MissionManager>().Definition.TheoreticalPayment, Is.EqualTo(350));
            Assert.That(Object.FindAnyObjectByType<MissionHud>(), Is.Not.Null);
            Assert.That(Object.FindAnyObjectByType<MissionTutorial>(), Is.Not.Null);
            Assert.That(Object.FindAnyObjectByType<MissionNotifications>(), Is.Not.Null);
            Assert.That(Object.FindAnyObjectByType<EventSystem>(), Is.Not.Null);
            Assert.That(Object.FindObjectsByType<Rigidbody>(), Is.Empty);
        }

        [Test]
        public void MissionPreservesApprovedPlayerAndGeneratorDoesNotOverwriteScenes()
        {
            byte[] hito1 = File.ReadAllBytes(PrototypeSceneGenerator.ScenePath);
            byte[] hito2 = File.ReadAllBytes(CleaningSceneGenerator.ScenePath);
            byte[] mission = File.ReadAllBytes(MissionSceneGenerator.ScenePath);
            EditorSceneManager.OpenScene(CleaningSceneGenerator.ScenePath);
            var approved = new SerializedObject(Object.FindAnyObjectByType<FirstPersonController>());
            string[] names = { "walkSpeed", "sprintSpeed", "acceleration", "mouseSensitivity", "verticalBobAmplitude", "lateralBobAmplitude" };
            float[] values = names.Select(name => approved.FindProperty(name).floatValue).ToArray();
            MissionSceneGenerator.CreateOrOpen();
            var copied = new SerializedObject(Object.FindAnyObjectByType<FirstPersonController>());
            for (int index = 0; index < names.Length; index++)
                Assert.That(copied.FindProperty(names[index]).floatValue, Is.EqualTo(values[index]));
            CollectionAssert.AreEqual(hito1, File.ReadAllBytes(PrototypeSceneGenerator.ScenePath));
            CollectionAssert.AreEqual(hito2, File.ReadAllBytes(CleaningSceneGenerator.ScenePath));
            CollectionAssert.AreEqual(mission, File.ReadAllBytes(MissionSceneGenerator.ScenePath));
        }

        [Test]
        public void EveryMandatoryObjectiveCanBeReachedFromEntrance()
        {
            const int width = 29;
            const float spacing = 0.4f;
            var walkable = new bool[width, width];
            var reached = new bool[width, width];
            var buffer = new Collider[64];
            Transform player = Object.FindAnyObjectByType<FirstPersonController>().transform;
            Vector3 Position(int x, int z) => new Vector3(-5.6f + x * spacing, 0.035f, -4.6f + z * spacing);
            for (int x = 0; x < width; x++)
            for (int z = 0; z < width; z++)
            {
                Vector3 foot = Position(x, z);
                int count = Physics.OverlapCapsuleNonAlloc(foot + Vector3.up * 0.3f, foot + Vector3.up * 1.5f,
                    0.28f, buffer, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                walkable[x, z] = count < buffer.Length;
                for (int index = 0; index < count; index++)
                    if (!buffer[index].transform.IsChildOf(player))
                        walkable[x, z] = false;
            }
            int startX = Mathf.RoundToInt((player.position.x + 5.6f) / spacing);
            int startZ = Mathf.RoundToInt((player.position.z + 4.6f) / spacing);
            Assert.That(walkable[startX, startZ], Is.True, "La entrada debe estar libre.");
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(new Vector2Int(startX, startZ));
            reached[startX, startZ] = true;
            Vector2Int[] directions = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };
            while (queue.Count > 0)
            {
                Vector2Int point = queue.Dequeue();
                foreach (Vector2Int direction in directions)
                {
                    Vector2Int next = point + direction;
                    if (next.x < 0 || next.y < 0 || next.x >= width || next.y >= width || reached[next.x, next.y] || !walkable[next.x, next.y])
                        continue;
                    reached[next.x, next.y] = true;
                    queue.Enqueue(next);
                }
            }
            var targets = new List<Component>();
            targets.AddRange(Object.FindObjectsByType<TrashPickup>());
            targets.AddRange(Object.FindObjectsByType<CleanableStain>());
            targets.AddRange(Object.FindObjectsByType<CarryableFurniture>());
            foreach (Component target in targets)
            {
                Vector3 point = target.GetComponent<Collider>().bounds.center;
                bool accessible = false;
                for (int x = 0; x < width && !accessible; x++)
                for (int z = 0; z < width && !accessible; z++)
                {
                    if (!reached[x, z]) continue;
                    Vector3 origin = Position(x, z) + Vector3.up * 1.62f;
                    Vector3 delta = point - origin;
                    if (delta.magnitude > 2.5f) continue;
                    if (Physics.Raycast(origin, delta.normalized, out RaycastHit hit, 2.5f, Physics.DefaultRaycastLayers,
                        QueryTriggerInteraction.Ignore) && (hit.collider.transform == target.transform || hit.collider.transform.IsChildOf(target.transform)))
                        accessible = true;
                }
                Assert.That(accessible, Is.True, "Objetivo sin acceso desde la entrada: " + target.name);
            }
        }
    }
}
