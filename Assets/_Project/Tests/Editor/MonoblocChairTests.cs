using System.IO;
using System.Linq;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Furniture;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class MonoblocChairTests
    {
        [Test]
        public void TransportablePrefabUsesOnlyTheSuppliedMeshyFbxAndOneSimpleCollider()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(MeshyChairAssets.PrefabPath);
            Assert.That(prefab, Is.Not.Null);
            Assert.That(prefab.name, Is.EqualTo("SillaPlasticoMexicana_Transportable"));
            Bounds bounds = MeshyChairAssets.VisualBounds(prefab);
            Assert.That(Vector3.Distance(bounds.size, new Vector3(.56f, .82f, .55f)), Is.LessThan(.0001f));
            Assert.That(bounds.min.y, Is.EqualTo(0f).Within(.0001f));
            Assert.That(Mathf.Abs(bounds.center.x) + Mathf.Abs(bounds.center.z), Is.LessThan(.0001f));
            Assert.That(prefab.GetComponent<CarryableFurniture>(), Is.Not.Null);
            Assert.That(prefab.GetComponentsInChildren<Collider>(true), Has.Length.EqualTo(1));
            Assert.That(prefab.GetComponent<BoxCollider>().size, Is.EqualTo(MeshyChairAssets.Size));
            Assert.That(prefab.GetComponent<BoxCollider>().center, Is.EqualTo(Vector3.up * .41f));
            MeshFilter[] filters = prefab.GetComponentsInChildren<MeshFilter>(true);
            Assert.That(filters, Has.Length.EqualTo(1));
            Assert.That(AssetDatabase.GetAssetPath(filters[0].sharedMesh), Is.EqualTo(MeshyChairAssets.ModelPath));
            var importer = (ModelImporter)AssetImporter.GetAtPath(MeshyChairAssets.ModelPath);
            Assert.That(importer.indexFormat, Is.EqualTo(ModelImporterIndexFormat.UInt32));
            Assert.That(importer.addCollider || importer.importAnimation, Is.False);
            foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>(true))
                Assert.That(renderer.sharedMaterial.shader.name, Is.EqualTo("Universal Render Pipeline/Lit"));
        }

        [Test]
        public void MeshySeatIsApproximatelyFortyFourCentimetersAndFourFeetReachTheBase()
        {
            GameObject model = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(MeshyChairAssets.VisualPath));
            try
            {
                MeshFilter filter = model.GetComponentInChildren<MeshFilter>();
                MeshCollider surface = filter.gameObject.AddComponent<MeshCollider>(); surface.sharedMesh = filter.sharedMesh;
                Physics.SyncTransforms();
                foreach (float x in new[] { -.08f, .08f })
                {
                    Assert.That(surface.Raycast(new Ray(new Vector3(x, .7f, .06f), Vector3.down), out RaycastHit hit, .6f), Is.True);
                    Assert.That(hit.point.y, Is.InRange(.425f, .455f));
                    Assert.That(hit.normal.y, Is.GreaterThan(.9f));
                }
                Vector3[] feet = filter.sharedMesh.vertices.Select(point => model.transform.InverseTransformPoint(filter.transform.TransformPoint(point)))
                    .Where(point => point.y < .1f).ToArray();
                float split = (feet.Min(point => point.z) + feet.Max(point => point.z)) * .5f;
                foreach (float x in new[] { -1f, 1f })
                foreach (float z in new[] { -1f, 1f })
                    Assert.That(feet.Where(point => point.x * x > .05f && (point.z - split) * z > .01f).Min(point => point.y), Is.InRange(-.0001f, .01f));
            }
            finally { Object.DestroyImmediate(model); }
        }

        [Test]
        public void OfficialContractHasFourNativePrefabInstancesAndMatchingCollisionFreeMarkers()
        {
            Assert.That(LevelTwoChairCorrection.OfficialScenePath, Is.EqualTo(QuintaRevisionGenerator.ScenePath));
            EditorSceneManager.OpenScene(LevelTwoChairCorrection.OfficialScenePath);
            CarryableFurniture[] chairs = Object.FindObjectsByType<CarryableFurniture>().OrderBy(item => int.Parse(item.Identifier.Split('-').Last())).ToArray();
            Assert.That(chairs, Has.Length.EqualTo(24));
            CollectionAssert.AreEquivalent(chairs, Object.FindAnyObjectByType<FurnitureCounter>().Items);
            for (int i = 0; i < chairs.Length; i++)
            {
                CarryableFurniture chair = chairs[i];
                Assert.That(chair.Identifier, Is.EqualTo("carnita-silla-" + (i + 1)));
                Assert.That(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(chair.gameObject), Is.EqualTo(MeshyChairAssets.PrefabPath));
                Assert.That(chair.transform.localScale, Is.EqualTo(Vector3.one * 1.4f));
                Assert.That(Vector3.Distance(chair.PlacementSize, new Vector3(.62f, .88f, .61f) * 1.4f), Is.LessThan(.00001f));
                Assert.That(chair.GetComponentsInChildren<Collider>(true), Has.Length.EqualTo(1));
                Assert.That(chair.GetComponent<BoxCollider>().enabled && !chair.GetComponent<BoxCollider>().isTrigger, Is.True);
                Assert.That(chair.GetComponent<BoxCollider>().size, Is.EqualTo(MeshyChairAssets.Size));
                Assert.That(chair.Destination.GetComponentsInChildren<Collider>(true), Is.Empty);
                Assert.That(chair.Destination.GetComponentInChildren<MeshFilter>(true).sharedMesh, Is.SameAs(chair.GetComponentInChildren<MeshFilter>().sharedMesh));
                Assert.That(chair.Destination.GetComponentInChildren<Renderer>(true).sharedMaterial.name, Is.EqualTo("DestinoSillas"));
                Assert.That(chair.Destination.GetComponentsInChildren<Transform>(true).All(part => part.gameObject.layer == 2), Is.True);
                var data = new SerializedObject(chair);
                Assert.That(data.FindProperty("carrier").objectReferenceValue, Is.SameAs(Object.FindAnyObjectByType<FurnitureCarryController>()));
                Assert.That(data.FindProperty("destinationMarker").objectReferenceValue, Is.SameAs(chair.Destination.gameObject));
            }
        }

        [Test]
        public void NoLegacyChairOrBakedChairGeometryRemainsInTheOfficialScene()
        {
            EditorSceneManager.OpenScene(LevelTwoChairCorrection.OfficialScenePath);
            Assert.That(Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Any(item => item.name.Contains("Silla apilada") || item.name.Contains("Silla VIP") || item.name.Contains("Huella de sillas")), Is.False);
            string[] dependencies = AssetDatabase.GetDependencies(LevelTwoChairCorrection.OfficialScenePath, true);
            Assert.That(dependencies, Does.Not.Contain("Assets/_Project/Prefabs/Furniture/SillaMonobloque.prefab"));
            Assert.That(dependencies, Does.Not.Contain("Assets/_Project/Art/Furniture/SillaMonobloque.asset"));
            MeshFilter[] imported = Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include).Where(item => AssetDatabase.GetAssetPath(item.sharedMesh) == MeshyChairAssets.ModelPath).ToArray();
            Assert.That(imported, Has.Length.EqualTo(48));
            Assert.That(imported.Count(item => item.gameObject.activeInHierarchy && item.GetComponent<Renderer>().enabled), Is.EqualTo(24));
            foreach (string material in new[] { "PlasticoMarfil", "RojoFiesta" })
            {
                Transform world = Object.FindObjectsByType<Transform>().Single(item => item.name == "Quinta mexicana · Revisión Hito 4B.5");
                var renderers = world.GetComponentsInChildren<MeshRenderer>(true);
                Mesh combined = renderers.Single(item => item.name == "Geometría agrupada · " + material).GetComponent<MeshFilter>().sharedMesh;
                var sources = renderers.Where(item => !item.name.StartsWith("Geometría agrupada") && !item.name.StartsWith("Huella") && item.sharedMaterial.name == material &&
                    item.GetComponent<TMPro.TMP_Text>() == null && item.GetComponent<MeshFilter>() != null && item.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off);
                Assert.That(combined.vertexCount, Is.EqualTo(sources.Sum(item => item.GetComponent<MeshFilter>().sharedMesh.vertexCount)), material);
            }
        }

        [Test]
        public void ChairsAndDestinationsRestOnTheVisibleFloor()
        {
            EditorSceneManager.OpenScene(LevelTwoChairCorrection.OfficialScenePath);
            var surfaces = new System.Collections.Generic.List<GameObject>();
            try
            {
                foreach (MeshFilter filter in Object.FindObjectsByType<MeshFilter>().Where(item => item.name.StartsWith("Geometría agrupada")))
                {
                    var surface = new GameObject("Suelo visual para prueba");
                    surface.transform.SetPositionAndRotation(filter.transform.position, filter.transform.rotation);
                    surface.transform.localScale = filter.transform.lossyScale;
                    surface.AddComponent<MeshCollider>().sharedMesh = filter.sharedMesh; surfaces.Add(surface);
                }
                Physics.SyncTransforms();
                foreach (CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>())
                foreach (Transform root in new[] { chair.transform, chair.Destination })
                {
                    float minimum = float.MaxValue;
                    foreach (float x in new[] { -.24f, .24f })
                    foreach (float z in new[] { -.23f, .23f })
                    {
                        Vector3 foot = root.TransformPoint(new Vector3(x, MeshyChairAssets.VisualBounds(root.gameObject).min.y, z)); float top = float.MinValue;
                        foreach (GameObject surface in surfaces)
                            if (surface.GetComponent<MeshCollider>().Raycast(new Ray(foot + Vector3.up * .1f, Vector3.down), out RaycastHit hit, .2f)) top = Mathf.Max(top, hit.point.y);
                        Assert.That(top, Is.GreaterThan(float.MinValue));
                        float clearance = foot.y - top;
                        Assert.That(clearance, Is.InRange(-.001f, .013f), root.name); minimum = Mathf.Min(minimum, clearance);
                    }
                    Assert.That(minimum, Is.InRange(0f, .002f), root.name);
                }
            }
            finally { foreach (GameObject surface in surfaces) Object.DestroyImmediate(surface); }
        }

        [Test]
        public void NewAndLegacyEditorCommandsKeepTheFixedSceneAndHistoricalScenesIntact()
        {
            var files = Directory.GetFiles("Assets/_Project/Scenes", "*.unity").SelectMany(path => new[] { path, path + ".meta" }).ToDictionary(path => path, File.ReadAllBytes);
            EditorSceneManager.OpenScene(LevelTwoChairCorrection.OfficialScenePath);
            Assert.That(LevelTwoChairCorrection.ApplyToLoadedScene(), Is.False);
            Assert.That(MonoblocChairAssets.ApplyToLoadedScene(), Is.False);
            foreach (var file in files) CollectionAssert.AreEqual(file.Value, File.ReadAllBytes(file.Key), file.Key);
        }
    }
}
