using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed class XvChaosTests
    {
        [SetUp]
        public void Setup()=>EditorSceneManager.OpenScene(XvSceneGenerator.ScenePath);
        [Test]
        public void EveryDisorderedChairIsAnActualObjectiveWithAUniqueDestination()
        {
            Transform dressing=Object.FindObjectsByType<Transform>().Single(item=>item.name==XvChaosDressing.RootName);
            Transform[] children=dressing.GetComponentsInChildren<Transform>();
            Assert.That(children.Count(item=>item.name.StartsWith("Mesa redonda adicional")),Is.EqualTo(4));
            Assert.That(children.SelectMany(item=>item.GetComponents<MonoBehaviour>()).OfType<IHighlightObjective>(),Is.Empty);
            Assert.That(dressing.GetComponentsInChildren<MeshCollider>(),Is.Empty);
            CarryableFurniture[] chairs=Object.FindObjectsByType<CarryableFurniture>(); Assert.That(chairs,Has.Length.EqualTo(88));
            Assert.That(chairs.Select(item=>item.Destination.position).Distinct().Count(),Is.EqualTo(88));
            Assert.That(chairs.Count(item=>item.name.StartsWith("Silla caída acomodable")),Is.EqualTo(8));
            foreach(Transform chair in chairs.Where(item=>item.name.StartsWith("Silla caída acomodable")).Select(item=>item.transform))
            {
                Bounds bounds=chair.GetComponentsInChildren<Renderer>()[0].bounds;
                foreach(Renderer renderer in chair.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
                Assert.That(bounds.min.y,Is.EqualTo(.012f).Within(.001f));
            }
        }
        [Test]
        public void ExtraDebrisBelongsToExistingTrashAndAddsNoCollidersOrObjectives()
        {
            TrashPickup[] trash=Object.FindObjectsByType<TrashPickup>(); Assert.That(trash,Has.Length.EqualTo(143));
            foreach(TrashPickup item in trash.Where(item=>item.transform.Find("Grupo de restos recogibles")!=null))
            {
                Transform scraps=item.transform.Find("Grupo de restos recogibles"); Assert.That(scraps,Is.Not.Null,item.name);
                Assert.That(scraps.GetComponentsInChildren<Collider>(),Is.Empty);
                Assert.That(scraps.GetComponentsInChildren<MonoBehaviour>().OfType<IHighlightObjective>(),Is.Empty);
                Assert.That(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(scraps),Does.Contain("RestosFiestaXV_"));
            }
            Assert.That(trash.Count(item=>item.transform.Find("Grupo de restos recogibles")!=null),Is.EqualTo(42));
            Assert.That(Object.FindObjectsByType<CleanableStain>(),Has.Length.EqualTo(19));
        }
        [Test]
        public void EveryLooseDecorationBelongsToACollectibleAndStaticBatchesHaveNoGhostCopies()
        {
            string[] names={"Caja vacía de proveedor","Solapa de cartón abierta","Bolsa de adornos desmontados","Listón arrancado de pared","Plato con pastel abandonado","Rebanada de pastel","Vaso tumbado en mesa","Plato de banquete","Copa de invitados","Rayón de invitados","Daño permanente de cocina"};
            foreach(Transform item in Object.FindObjectsByType<Transform>().Where(item=>names.Contains(item.name))) Assert.That(item.GetComponentInParent<TrashPickup>(),Is.Not.Null,item.name);
            Assert.That(Object.FindObjectsByType<Transform>().Any(item=>item.name=="Daño chamuscado de pared" || item.name=="Silla decorativa caída" || item.name=="Silla con funda y moño" || item.name=="Silla decorativa desacomodada"),Is.False);
            Assert.That(Object.FindObjectsByType<CleanableStain>().Single(item=>item.Identifier=="xv-mancha-19").RequiredTool,Is.EqualTo(AquiNoPasoNada.Tools.ToolKind.Sponge));
            foreach(string path in new[]{MissionRevisionGenerator.ScenePath,QuintaRevisionGenerator.ScenePath,XvSceneGenerator.ScenePath})
            {
                EditorSceneManager.OpenScene(path);
                foreach(MeshRenderer batch in Object.FindObjectsByType<MeshRenderer>().Where(ProjectGameAudit.IsEnvironmentBatch))
                {
                    Transform root=batch.transform.parent;
                    Vector3[] expected=ProjectGameAudit.CurrentBatchSources(batch).SelectMany(source=>source.GetComponent<MeshFilter>().sharedMesh.vertices.Select(vertex=>(root.worldToLocalMatrix*source.transform.localToWorldMatrix).MultiplyPoint3x4(vertex))).ToArray();
                    Vector3[] actual=batch.GetComponent<MeshFilter>().sharedMesh.vertices;
                    Assert.That(actual.Length,Is.EqualTo(expected.Length),path+" / "+batch.name);
                    for(int index=0;index<actual.Length;index++) Assert.That(Vector3.Distance(actual[index],expected[index]),Is.LessThan(.0001f),batch.name+" · vértice "+index);
                }
            }
        }
        [Test]
        public void FixedGeometryLeavesEveryChairDestinationClear()
        {
            Physics.SyncTransforms();
            foreach(CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>())
            {
                Vector3 center=chair.Destination.position+Vector3.up*(chair.PlacementSize.y*.5f+.025f);
                Collider[] blockers=Physics.OverlapBox(center,chair.PlacementSize*.5f-Vector3.one*.025f,chair.Destination.rotation);
                Assert.That(blockers.Where(item=>!item.transform.IsChildOf(chair.transform) && item.GetComponentInParent<TrashPickup>()==null),Is.Empty,chair.Identifier);
            }
        }
        [Test]
        public void AddedStainTintsPreserveTheApprovedTransparentShader()
        {
            Material template=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Cleaning/ManchaSuelo.mat");
            foreach(CleanableStain stain in Object.FindObjectsByType<CleanableStain>())
            {
                Material material=stain.GetComponent<MeshRenderer>().sharedMaterial;
                Assert.That(material.shader,Is.EqualTo(template.shader));
                Assert.That(material.renderQueue,Is.EqualTo(template.renderQueue));
                Assert.That(material.GetFloat("_ZWrite"),Is.Zero);
            }
        }
        [Test]
        public void DressingCanBeAppliedAgainWithoutDuplicatingOrRewritingScene()
        {
            byte[] scene=File.ReadAllBytes(XvSceneGenerator.ScenePath),meta=File.ReadAllBytes(XvSceneGenerator.ScenePath+".meta");
            Assert.That(XvChaosDressing.ApplyToLoadedScene(),Is.False);
            Assert.That(XvCompleteCleanupBuilder.ApplyToLoadedScene(),Is.False);
            CollectionAssert.AreEqual(scene,File.ReadAllBytes(XvSceneGenerator.ScenePath)); CollectionAssert.AreEqual(meta,File.ReadAllBytes(XvSceneGenerator.ScenePath+".meta"));
        }
    }
}
