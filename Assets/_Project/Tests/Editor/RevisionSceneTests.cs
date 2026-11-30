using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class RevisionSceneTests
    {
        [SetUp]
        public void OpenRevision()
        {
            EditorSceneManager.OpenScene(MissionRevisionGenerator.ScenePath);
            Physics.SyncTransforms();
        }

        [Test]
        public void RevisionKeepsCountsPlayerSettingsAndIndependentMissionData()
        {
            Assert.That(Object.FindObjectsByType<TrashPickup>(), Has.Length.EqualTo(16));
            Assert.That(Object.FindObjectsByType<CleanableStain>(), Has.Length.EqualTo(7));
            Assert.That(Object.FindObjectsByType<CleanableStain>().Count(item => item.Surface == StainSurface.Floor), Is.EqualTo(3));
            Assert.That(Object.FindObjectsByType<CarryableFurniture>(), Has.Length.EqualTo(2));
            Assert.That(Object.FindObjectsByType<Rigidbody>(), Is.Empty);
            Assert.That(Object.FindAnyObjectByType<ToolInventory>().CleaningSpeedMultiplier, Is.EqualTo(2f));
            MissionDefinition definition = Object.FindAnyObjectByType<MissionManager>().Definition;
            Assert.That(definition.ScenePath, Is.EqualTo(MissionRevisionGenerator.ScenePath));
            Assert.That(definition.TheoreticalPayment, Is.EqualTo(350));
            string[] settings = { "walkSpeed", "sprintSpeed", "acceleration", "mouseSensitivity", "verticalBobAmplitude", "lateralBobAmplitude" };
            var revisedPlayer = new SerializedObject(Object.FindAnyObjectByType<FirstPersonController>());
            float[] values = settings.Select(name => revisedPlayer.FindProperty(name).floatValue).ToArray();
            EditorSceneManager.OpenScene(MissionSceneGenerator.ScenePath);
            var approved = new SerializedObject(Object.FindAnyObjectByType<FirstPersonController>());
            for (int index = 0; index < settings.Length; index++)
                Assert.That(approved.FindProperty(settings[index]).floatValue, Is.EqualTo(values[index]));
            Assert.That(Object.FindAnyObjectByType<MissionManager>().Definition, Is.Not.SameAs(definition));
        }

        [Test]
        public void AllObjectivesAndChairDestinationsAreReachableFromEntry()
        {
            List<Vector3> reached = ReachablePositions();
            foreach (Component goal in Goals())
                Assert.That(reached.Any(foot => CanSee(foot, goal)), Is.True, "Objetivo inaccesible: " + goal.name);
            foreach (CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>())
                Assert.That(reached.Any(foot => Vector3.Distance(foot, chair.Destination.position) < 0.98f &&
                    !Physics.Linecast(foot + Vector3.up * 1.62f, chair.Destination.position + Vector3.up * 0.55f,
                        Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)), Is.True, "Destino sin aproximación: " + chair.Identifier);
        }

        [Test]
        public void PlacedChairsLeaveConnectedRoutesBetweenAllZones()
        {
            foreach (CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>())
                chair.transform.SetPositionAndRotation(chair.Destination.position, chair.Destination.rotation);
            Physics.SyncTransforms();
            List<Vector3> reached = ReachablePositions();
            foreach (Vector3 zone in new[] { new Vector3(0f, 0.035f, -3.5f), new Vector3(-1f, 0.035f, 3f),
                new Vector3(2.3f, 0.035f, 2.8f), new Vector3(-2.1f, 0.035f, -1.7f), new Vector3(2.1f, 0.035f, -2.2f) })
                Assert.That(reached.Any(foot => Vector3.Distance(foot, zone) < 0.3f), Is.True, "Zona aislada al acomodar muebles: " + zone);
            foreach (Component goal in Goals())
                Assert.That(reached.Any(foot => CanSee(foot, goal)), Is.True, "Un mueble colocado bloquea el objetivo: " + goal.name);
        }

        [Test]
        public void OpenGeneratorPreservesExistingScenesAndMetadata()
        {
            string[] paths = { PrototypeSceneGenerator.ScenePath, CleaningSceneGenerator.ScenePath,
                MissionSceneGenerator.ScenePath, MissionRevisionGenerator.ScenePath };
            var snapshots = paths.SelectMany(path => new[] { path, path + ".meta" }).ToDictionary(path => path, File.ReadAllBytes);
            MissionRevisionGenerator.CreateOrOpen();
            foreach (var snapshot in snapshots)
                CollectionAssert.AreEqual(snapshot.Value, File.ReadAllBytes(snapshot.Key), snapshot.Key);
        }

        private static IEnumerable<Component> Goals()
        {
            return Object.FindObjectsByType<TrashPickup>().Cast<Component>()
                .Concat(Object.FindObjectsByType<CleanableStain>()).Concat(Object.FindObjectsByType<CarryableFurniture>());
        }

        private static bool CanSee(Vector3 foot, Component target)
        {
            Vector3 origin = foot + Vector3.up * 1.62f;
            var points = new List<Vector3> { target.GetComponent<Collider>().bounds.center };
            if (target is CleanableStain)
                foreach (float x in new[] { -.4f, -.2f, 0f, .2f, .4f })
                foreach (float y in new[] { -.4f, -.2f, 0f, .2f, .4f })
                    points.Add(target.transform.TransformPoint(new Vector3(x, y, 0f)));
            return points.Any(point =>
            {
                Vector3 delta = point - origin;
                return delta.magnitude <= 2.5f && Physics.Raycast(origin, delta.normalized, out RaycastHit hit, 2.5f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                    (hit.collider.transform == target.transform || hit.collider.transform.IsChildOf(target.transform));
            });
        }

        private static List<Vector3> ReachablePositions()
        {
            const int width = 41;
            const int depth = 43;
            const float spacing = 0.2f;
            var walkable = new bool[width, depth];
            var reached = new bool[width, depth];
            var buffer = new Collider[64];
            Transform player = Object.FindAnyObjectByType<FirstPersonController>().transform;
            Vector3 Position(int x, int z) => new Vector3(-4f + x * spacing, 0.035f, -4f + z * spacing);
            for (int x = 0; x < width; x++)
            for (int z = 0; z < depth; z++)
            {
                Vector3 foot = Position(x, z);
                int count = Physics.OverlapCapsuleNonAlloc(foot + Vector3.up * 0.3f, foot + Vector3.up * 1.5f,
                    0.28f, buffer, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                walkable[x, z] = count < buffer.Length;
                for (int index = 0; index < count; index++)
                    if (!buffer[index].transform.IsChildOf(player)) walkable[x, z] = false;
            }
            var start = new Vector2Int(Mathf.RoundToInt((player.position.x + 4f) / spacing), Mathf.RoundToInt((player.position.z + 4f) / spacing));
            Assert.That(walkable[start.x, start.y], Is.True, "La entrada está bloqueada.");
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(start); reached[start.x, start.y] = true;
            var result = new List<Vector3>();
            Vector2Int[] steps = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };
            while (queue.Count > 0)
            {
                Vector2Int point = queue.Dequeue(); result.Add(Position(point.x, point.y));
                foreach (Vector2Int step in steps)
                {
                    Vector2Int next = point + step;
                    if (next.x < 0 || next.y < 0 || next.x >= width || next.y >= depth || reached[next.x, next.y] || !walkable[next.x, next.y]) continue;
                    reached[next.x, next.y] = true; queue.Enqueue(next);
                }
            }
            return result;
        }
    }
}
