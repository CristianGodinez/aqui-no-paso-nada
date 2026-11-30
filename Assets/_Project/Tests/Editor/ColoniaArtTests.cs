using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;

namespace AquiNoPasoNada.Tests
{
    public sealed class ColoniaArtTests
    {
        [TestCase("Ventilador",14000)]
        [TestCase("CajaRefrescos",10818)]
        [TestCase("Botanas",32000)]
        [TestCase("Vocho",42000)]
        [TestCase("Lavadero",16000)]
        [TestCase("Block",2000)]
        public void ImportedPropsShareOptimizedMeshesAndUrpMaterials(string kind,int triangles)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(ColoniaAssetPipeline.Prefabs+"/"+kind+".prefab"); Assert.That(prefab,Is.Not.Null);
            Mesh mesh=prefab.GetComponentInChildren<MeshFilter>().sharedMesh; Assert.That(mesh.triangles.Length/3,Is.EqualTo(triangles)); Assert.That(mesh.uv.Length,Is.EqualTo(mesh.vertexCount));
            Assert.That(prefab.GetComponentsInChildren<MeshCollider>(),Is.Empty);
            foreach(Material material in prefab.GetComponentInChildren<Renderer>().sharedMaterials)
            {
                Assert.That(material.shader.name,Is.EqualTo("Universal Render Pipeline/Lit")); Assert.That(material.GetFloat("_Surface"),Is.EqualTo(0f));
            }
            if(kind=="CajaRefrescos")
            {
                Assert.That(mesh.subMeshCount,Is.EqualTo(2)); Assert.That(mesh.GetIndexCount(1),Is.GreaterThan(300));
                var materials=prefab.GetComponentInChildren<Renderer>().sharedMaterials; Assert.That(materials[0].GetTexture("_BaseMap"),Is.Not.Null);
                Assert.That(materials[0].color,Is.EqualTo(Color.white)); Assert.That(materials[1].color.g,Is.GreaterThan(materials[1].color.r));
            }
            var instance=Object.Instantiate(prefab);
            try
            {
                Bounds bounds=instance.GetComponentInChildren<Renderer>().bounds; Assert.That(bounds.min.y,Is.EqualTo(0f).Within(.0001f));
                float dimension=kind=="Vocho"?bounds.size.z:kind=="Block"||kind=="Lavadero"?bounds.size.x:bounds.size.y;
                float target=kind=="Vocho"?4.05f:kind=="Block"?.4f:kind=="Lavadero"?1.4f:kind=="Ventilador"?1.35f:kind=="CajaRefrescos"?.42f:PartyPropRevision.SnackHeight;
                Assert.That(dimension,Is.EqualTo(target).Within(.001f));
            }
            finally { Object.DestroyImmediate(instance); }
        }
        [TestCase("Hito3_5_LaPedaDelViernes",16,7,2)]
        [TestCase("Hito4B_RevisionQuinta",28,12,24)]
        [TestCase("Hito4C_LosXVDeLaDestruccion",143,19,88)]
        public void ScenesKeepCountsAndReuseThreeExistingTrashGroups(string scene,int trash,int stains,int furniture)
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+scene+".unity");
            Assert.That(Object.FindObjectsByType<TrashPickup>(),Has.Length.EqualTo(trash)); Assert.That(Object.FindObjectsByType<CleanableStain>(),Has.Length.EqualTo(stains));
            Assert.That(Object.FindObjectsByType<CarryableFurniture>(),Has.Length.EqualTo(furniture));
            var bags=Object.FindObjectsByType<TrashPickup>().Where(item=>item.transform.Find("BolsaPapas_Visual")!=null).ToArray(); Assert.That(bags,Has.Length.EqualTo(3));
            Assert.That(bags.Select(item=>item.Identifier).Distinct().Count(),Is.EqualTo(3));
            Mesh shared=AssetDatabase.LoadAssetAtPath<GameObject>(ColoniaAssetPipeline.Prefabs+"/Botanas.prefab").GetComponentInChildren<MeshFilter>().sharedMesh;
            foreach(var bag in bags)
            {
                Assert.That(bag.transform.Find("BolsaPapas_Visual").GetComponentInChildren<MeshFilter>().sharedMesh,Is.SameAs(shared));
                Assert.That(bag.GetComponent<Collider>(),Is.Not.Null); Assert.That(bag.gameObject.activeSelf,Is.True);
            }
        }
        [Test]
        public void VochoDoesNotIntersectAnObjectiveAndOldCarHasNoVisibleMeshOrCollider()
        {
            EditorSceneManager.OpenScene(QuintaRevisionGenerator.ScenePath); Physics.SyncTransforms();
            Transform root=GameObject.Find("Dirección visual de colonia").transform,car=root.Find("Modelos aportados/Vocho"); Assert.That(car,Is.Not.Null);
            var collider=car.GetComponent<BoxCollider>();
            foreach(Collider other in Object.FindObjectsByType<Collider>().Where(item=>item.enabled&&!item.isTrigger&&(item.GetComponentInParent<TrashPickup>()!=null||item.GetComponentInParent<CarryableFurniture>()!=null||item.GetComponentInParent<BonusPickup>()!=null)))
                Assert.That(Physics.ComputePenetration(collider,car.position,car.rotation,other,other.transform.position,other.transform.rotation,out _,out _),Is.False,"El Vocho invade "+other.name);
            Transform old=Object.FindObjectsByType<Transform>().Single(item=>item.name=="Automóvil estacionado");
            Assert.That(old.GetComponentsInChildren<Renderer>().All(item=>!item.enabled),Is.True); Assert.That(old.GetComponentsInChildren<Collider>().All(item=>!item.enabled),Is.True);
            Assert.That(root.Find("Arquitectura y acabados/Barda oriente"),Is.Not.Null);
        }
        [Test]
        public void SalonDecorativeSignsRemainHiddenAfterTheRequestedCleanup()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity");
            var labels=Object.FindObjectsByType<TextMeshPro>(FindObjectsInactive.Include).Where(item=>item.text=="Las Bugambilias"||item.name=="Recepción de Marisol"||item.name=="Acceso de servicio").ToArray();
            Assert.That(labels,Has.Length.EqualTo(3));
            foreach(var label in labels)
            {
                Assert.That(label.gameObject.activeInHierarchy,Is.False,label.name);
                Assert.That(label.GetComponent<Renderer>().enabled,Is.False,label.name);
            }
        }
    }
}
