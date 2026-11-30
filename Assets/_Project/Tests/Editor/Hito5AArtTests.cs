using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed class Hito5AArtTests
    {
        [Test] public void FutureBottleFactoryUsesTheOfficialModelInsteadOfPrimitiveParts()
        {
            var root=new GameObject("Botella de generador"); root.transform.position=Vector3.one*1000f;
            try
            {
                var factory=typeof(AquiNoPasoNada.Editor.LaDesveladaInstaller).Assembly.GetType("AquiNoPasoNada.Editor.CarnitaPropBuilder");
                factory.GetMethod("Trash",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).Invoke(null,new object[]{root.transform,0});
                Assert.That(root.transform.Find("LaDesvelada_Visual"),Is.Not.Null); Assert.That(root.transform.Find("Botella de vidrio"),Is.Null);
                Assert.That(root.GetComponentInChildren<MeshFilter>().sharedMesh,Is.SameAs(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Party/LaDesvelada_Visual.prefab").GetComponentInChildren<MeshFilter>().sharedMesh));
            }
            finally { Object.DestroyImmediate(root); }
        }
        [Test] public void BottlePreservesGeneratedGeometryAndOriginalLabelWithSeparateGlassMaterial()
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Party/LaDesvelada_Visual.prefab"); Assert.That(prefab,Is.Not.Null);
            string source=AssetDatabase.FindAssets("t:Model",new[]{"Assets/_Project/Art/Models/Botellas/LaDesvelada"}).Select(AssetDatabase.GUIDToAssetPath).Single(path=>path.EndsWith(".fbx"));
            Mesh original=AssetDatabase.LoadAssetAtPath<GameObject>(source).GetComponentInChildren<MeshFilter>().sharedMesh,split=prefab.GetComponentInChildren<MeshFilter>().sharedMesh;
            CollectionAssert.AreEqual(original.vertices,split.vertices); CollectionAssert.AreEqual(original.normals,split.normals); CollectionAssert.AreEqual(original.uv,split.uv);
            var a=original.triangles; var b=split.triangles;
            CollectionAssert.AreEqual(Enumerable.Range(0,a.Length/3).Select(index=>string.Join(",",a.Skip(index*3).Take(3))).OrderBy(item=>item),Enumerable.Range(0,b.Length/3).Select(index=>string.Join(",",b.Skip(index*3).Take(3))).OrderBy(item=>item));
            Assert.That(split.subMeshCount,Is.EqualTo(2)); Material[] materials=prefab.GetComponentInChildren<MeshRenderer>().sharedMaterials;
            Assert.That(materials.Length,Is.EqualTo(2)); Assert.That(materials.All(item=>item.shader.name=="Universal Render Pipeline/Lit"),Is.True);
            Assert.That(materials[1].GetColor("_BaseColor"),Is.EqualTo(Color.white)); Assert.That(materials[0].GetTexture("_BaseMap"),Is.Null);
            Assert.That(AssetDatabase.GetAssetPath(materials[1].GetTexture("_BaseMap")),Is.EqualTo(source.Replace(".fbx",".png")));
            GameObject instance=Object.Instantiate(prefab);
            try
            {
                Bounds bounds=instance.GetComponentInChildren<MeshRenderer>().bounds; Assert.That(bounds.size.y,Is.EqualTo(.65f).Within(.001f)); Assert.That(bounds.min.y,Is.EqualTo(0f).Within(.001f));
                Assert.That(instance.GetComponentsInChildren<MonoBehaviour>(),Is.Empty);
                TestContext.WriteLine($"Modelo original compartido: {original.vertexCount} vértices, {original.triangles.Length/3} triángulos. Dimensiones: {bounds.size} m.");
            }
            finally { Object.DestroyImmediate(instance); }
        }
        [TestCase("Hito3_5_LaPedaDelViernes",16,7,2,4)]
        [TestCase("Hito4B_RevisionQuinta",28,12,24,6)]
        [TestCase("Hito4C_LosXVDeLaDestruccion",143,19,88,9)]
        public void EveryBottleSharesResourcesAndKeepsObjectiveRegistries(string scene,int trash,int stains,int furniture,int bottles)
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+scene+".unity");
            var items=Object.FindObjectsByType<TrashPickup>(); Assert.That(items.Length,Is.EqualTo(trash)); Assert.That(Object.FindObjectsByType<CleanableStain>().Length,Is.EqualTo(stains)); Assert.That(Object.FindObjectsByType<CarryableFurniture>().Length,Is.EqualTo(furniture));
            Assert.That(items.Select(item=>item.Identifier).Distinct().Count(),Is.EqualTo(items.Length));
            var selected=items.Where(item=>item.transform.Find("LaDesvelada_Visual")!=null).ToArray(); Assert.That(selected.Length,Is.EqualTo(bottles));
            Assert.That(items.Where(item=>item.name.Contains("botella")).All(item=>item.transform.Find("LaDesvelada_Visual")!=null),Is.True);
            foreach(var bottle in selected) Assert.That(bottle.GetComponentsInChildren<Transform>(true).Count(item=>item.name=="LaDesvelada_Visual"),Is.EqualTo(1));
            Assert.That(selected.Select(item=>item.transform.Find("LaDesvelada_Visual").GetComponentInChildren<MeshFilter>().sharedMesh).Distinct().Count(),Is.EqualTo(1));
            foreach(var item in selected) Assert.That(item.GetComponentsInChildren<MeshRenderer>().Where(renderer=>!renderer.transform.IsChildOf(item.transform.Find("LaDesvelada_Visual")) && new[]{"Cuerpo","Cuello","Etiqueta","Tapa","Botella de vidrio","Cuello de botella"}.Contains(renderer.name)).All(renderer=>!renderer.enabled),Is.True);
            Assert.That(Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).Where(item=>item.name=="Botella de vidrio"||item.name=="Cuello de botella").All(item=>!item.enabled),Is.True);
            var apply=typeof(AquiNoPasoNada.Editor.LaDesveladaInstaller).GetMethod("ApplyToLoadedScene",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
            Assert.That((bool)apply.Invoke(null,null),Is.False,"Una segunda integración debe conservar la escena sin duplicar botellas.");
            TestContext.WriteLine(scene+": "+selected.Length+"/"+bottles+" botellas oficiales, modelos anteriores desactivados, malla compartida y reintegración sin cambios.");
        }
        [Test] public void ApartmentWindowsHaveRealVisualOpeningsAndRetainPhysicalBoundaries()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity");
            foreach(var pair in new[]{new[]{"Pared sala","Ventana sala"},new[]{"Pared fondo","Ventana cocina"}})
            {
                Transform wall=Object.FindObjectsByType<Transform>().Single(item=>item.name==pair[0]),pane=Object.FindObjectsByType<Transform>().Single(item=>item.name==pair[1]);
                Assert.That(wall.GetComponent<BoxCollider>().enabled,Is.True); Assert.That(pane.GetComponent<MeshRenderer>().sharedMaterial.GetFloat("_Surface"),Is.EqualTo(1f));
                var probe=new GameObject("Sonda de ventana");
                try
                {
                    Vector3 shift=Vector3.right*1000f; probe.transform.SetPositionAndRotation(wall.position+shift,wall.rotation); probe.transform.localScale=wall.lossyScale;
                    var mesh=probe.AddComponent<MeshCollider>(); mesh.sharedMesh=wall.GetComponent<MeshFilter>().sharedMesh; Physics.SyncTransforms();
                    Vector3 normal=wall.lossyScale.x<wall.lossyScale.z?wall.right:wall.forward;
                    Assert.That(mesh.Raycast(new Ray(pane.position+shift+normal, -normal),out _,2f),Is.False,"La malla debe dejar pasar la vista por el hueco real.");
                    Vector3 solid=wall.TransformPoint(new Vector3(0f,-.45f,0f))+shift;
                    Assert.That(mesh.Raycast(new Ray(solid+normal,-normal),out _,2f),Is.True,"Se conserva el muro alrededor de la ventana.");
                }
                finally { Object.DestroyImmediate(probe); }
            }
            var exterior=Object.FindObjectsByType<Transform>().Single(item=>item.name=="Colonia del departamento · Hito 5A"); Assert.That(exterior.GetComponentsInChildren<Collider>(),Is.Empty);
            Assert.That(exterior.GetComponentsInChildren<TrashPickup>(),Is.Empty); Assert.That(exterior.Find("Terreno continuo exterior 320 m"),Is.Not.Null);
        }
    }
}
