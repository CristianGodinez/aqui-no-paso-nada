using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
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
    public sealed class CarnitaSceneTests
    {
        [SetUp]
        public void OpenPatio()
        {
            EditorSceneManager.OpenScene(CarnitaSceneGenerator.ScenePath); Physics.SyncTransforms();
        }

        [Test]
        public void PatioHasExactCountsIndependentDataAndApprovedToolBalance()
        {
            Assert.That(Object.FindObjectsByType<TrashPickup>(), Has.Length.EqualTo(28));
            Assert.That(Object.FindObjectsByType<CleanableStain>(), Has.Length.EqualTo(12));
            Assert.That(Object.FindObjectsByType<CleanableStain>().Count(item => item.RequiredTool == ToolKind.Sponge), Is.EqualTo(6));
            Assert.That(Object.FindObjectsByType<CleanableStain>().Count(item => item.RequiredTool == ToolKind.Mop), Is.EqualTo(6));
            Assert.That(Object.FindObjectsByType<CarryableFurniture>(), Has.Length.EqualTo(4));
            Assert.That(Object.FindObjectsByType<BonusPickup>(FindObjectsInactive.Include), Has.Length.EqualTo(5));
            Assert.That(Object.FindObjectsByType<BonusPickup>(), Is.Empty);
            Assert.That(Object.FindObjectsByType<Rigidbody>(), Is.Empty);
            Assert.That(Object.FindObjectsByType<CampaignMissionBridge>(), Has.Length.EqualTo(1));
            MissionDefinition data = Object.FindAnyObjectByType<MissionManager>().Definition;
            Assert.That(data.Identifier, Is.EqualTo("contrato-02")); Assert.That(data.ScenePath, Is.EqualTo(CarnitaSceneGenerator.ScenePath));
            Assert.That(data.TheoreticalPayment, Is.EqualTo(850)); Assert.That(data.TutorialEnabled, Is.False);
            Assert.That(data.CategoryWeights, Is.EqualTo(new Vector3(.4f,.4f,.2f)));
            Assert.That(Object.FindAnyObjectByType<ToolInventory>().CleaningSpeedMultiplier, Is.EqualTo(2f));
            var catalog = AssetDatabase.LoadAssetAtPath<CampaignCatalog>(CampaignAssetsPath);
            Assert.That(catalog.Upgrade("esponja-reforzada").SpeedMultiplier, Is.EqualTo(1.75f));
            Assert.That(catalog.Upgrade("esponja-reforzada").RadiusMultiplier, Is.EqualTo(1.1f));
            Assert.That(catalog.Upgrade("trapeador-profesional").SpeedMultiplier, Is.EqualTo(1.25f));
            Assert.That(catalog.Upgrade("trapeador-profesional").RadiusMultiplier, Is.EqualTo(1f));
            Assert.That(EditorBuildSettings.scenes.Any(item => item.enabled && item.path == CarnitaSceneGenerator.ScenePath), Is.True);
            Assert.That(EditorBuildSettings.scenes[0].path, Is.EqualTo(AquiNoPasoNada.UI.TitleScreen.ScenePath));
            Assert.That(EditorBuildSettings.scenes.Any(item => item.enabled && item.path == SinRastroSceneGenerator.ScenePath), Is.True);
        }

        private const string CampaignAssetsPath = "Assets/_Project/ScriptableObjects/Campaign/CatalogoSinRastro.asset";

        [Test]
        public void AllFortyNineTargetsAndFourDestinationsHaveConnectedApproaches()
        {
            VerifyAccess();
        }

        [Test]
        public void PlacedChairsKeepAllFourZonesAndRemainingGoalsAccessible()
        {
            foreach (CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>())
                chair.transform.SetPositionAndRotation(chair.Destination.position, chair.Destination.rotation);
            Physics.SyncTransforms(); VerifyAccess();
        }

        [Test]
        public void OpeningExistingPatioDoesNotRewriteAnySceneOrMetadata()
        {
            string[] files = Directory.GetFiles("Assets/_Project/Scenes", "*.unity").SelectMany(path => new[] { path, path + ".meta" }).ToArray();
            var originals = files.ToDictionary(path => path, File.ReadAllBytes);
            CarnitaSceneGenerator.CreateOrOpen();
            foreach (var original in originals) CollectionAssert.AreEqual(original.Value, File.ReadAllBytes(original.Key), original.Key);
        }

        private static void VerifyAccess()
        {
            BonusObjectives extras = Object.FindAnyObjectByType<BonusObjectives>(FindObjectsInactive.Include);
            extras.gameObject.SetActive(true); Physics.SyncTransforms();
            List<Vector3> reached = Reachable();
            var goals = Object.FindObjectsByType<TrashPickup>().Cast<Component>().Concat(Object.FindObjectsByType<CleanableStain>())
                .Concat(Object.FindObjectsByType<CarryableFurniture>()).Concat(Object.FindObjectsByType<BonusPickup>());
            foreach (Component goal in goals)
                Assert.That(reached.Any(foot => Visible(foot, goal)), Is.True, "Objetivo sin acceso: " + goal.name);
            foreach (CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>())
                Assert.That(reached.Any(foot => Vector3.Distance(foot, chair.Destination.position) > .76f &&
                    Vector3.Distance(foot, chair.Destination.position) < .99f &&
                    (!Physics.Linecast(foot + Vector3.up * 1.62f, chair.Destination.position + Vector3.up * .55f, out RaycastHit hit,
                        Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || hit.collider.transform.IsChildOf(chair.transform))),
                    Is.True, "Destino bloqueado: " + chair.Identifier);
            foreach (Vector3 zone in new[] { new Vector3(0f,.035f,-4.6f), new Vector3(-1f,.035f,-.4f),
                new Vector3(2.5f,.035f,-.4f), new Vector3(-3.5f,.035f,2f), new Vector3(3f,.035f,3.5f) })
                Assert.That(reached.Any(foot => Vector3.Distance(foot, zone) < .3f), Is.True,
                    "Zona desconectada: " + zone + " · Distancia a ruta: " + reached.Min(foot => Vector3.Distance(foot, zone)) +
                    " · Colisiones: " + string.Join(", ", Physics.OverlapCapsule(zone + Vector3.up * .3f, zone + Vector3.up * 1.5f, .3f,
                        Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore).Select(item => item.name + " " + item.bounds)));
        }

        private static bool Visible(Vector3 foot, Component goal)
        {
            Vector3 origin = foot + Vector3.up * 1.62f;
            Vector3 delta = goal.GetComponent<Collider>().bounds.center - origin;
            return delta.magnitude <= 2.5f && Physics.Raycast(origin, delta.normalized, out RaycastHit hit, 2.5f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && hit.collider.transform.IsChildOf(goal.transform);
        }

        private static List<Vector3> Reachable()
        {
            const int width = 65, depth = 57; const float spacing = .2f;
            var free = new bool[width, depth]; var visited = new bool[width, depth]; var buffer = new Collider[64];
            Transform player = Object.FindAnyObjectByType<FirstPersonController>().transform;
            Vector3 Position(int x, int z) => new Vector3(-6.4f + x * spacing, .035f, -5f + z * spacing);
            for (int x = 0; x < width; x++)
            for (int z = 0; z < depth; z++)
            {
                Vector3 foot = Position(x,z);
                int count = Physics.OverlapCapsuleNonAlloc(foot + Vector3.up * .3f, foot + Vector3.up * 1.5f, .3f,
                    buffer, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                free[x,z] = count < buffer.Length;
                for (int i = 0; i < count; i++) if (!buffer[i].transform.IsChildOf(player)) free[x,z] = false;
            }
            var start = new Vector2Int(Mathf.RoundToInt((player.position.x + 6.4f) / spacing), Mathf.RoundToInt((player.position.z + 5f) / spacing));
            Assert.That(free[start.x,start.y], Is.True, "Entrada bloqueada");
            var queue = new Queue<Vector2Int>(); var result = new List<Vector3>(); queue.Enqueue(start); visited[start.x,start.y] = true;
            Vector2Int[] directions = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };
            while (queue.Count > 0)
            {
                Vector2Int point = queue.Dequeue(); result.Add(Position(point.x,point.y));
                foreach (Vector2Int step in directions)
                {
                    Vector2Int next = point + step;
                    if (next.x < 0 || next.y < 0 || next.x >= width || next.y >= depth || visited[next.x,next.y] || !free[next.x,next.y]) continue;
                    visited[next.x,next.y] = true; queue.Enqueue(next);
                }
            }
            return result;
        }
    }
}
