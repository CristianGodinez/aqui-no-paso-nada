using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Furniture;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed class LataMeshyArtTests
    {
        [TestCase("CarnitaPropBuilder","Trash",1)]
        [TestCase("CarnitaPropBuilder","Trash",2)]
        [TestCase("RevisedObjectivesBuilder","Can",0)]
        [TestCase("RevisedObjectivesBuilder","Cup",0)]
        public void CampaignBuildersUseTheSharedModel(string builder,string method,int kind)
        {
            var root=new GameObject("Comprobación de generador de lata"); root.transform.position=Vector3.up*1000f;
            try
            {
                var type=typeof(LataMeshyAssets).Assembly.GetType("AquiNoPasoNada.Editor."+builder);
                var action=type.GetMethod(method,System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic);
                action.Invoke(null,method=="Trash"?new object[]{root.transform,kind}:new object[]{root.transform});
                Transform visual=root.transform.Find("LataModeloEspecial_Visual"); Assert.That(visual,Is.Not.Null);
                Assert.That(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(visual.gameObject),Is.EqualTo(LataMeshyAssets.PrefabPath));
                Assert.That(root.GetComponentsInChildren<MeshRenderer>().Length,Is.EqualTo(1));
            }
            finally { Object.DestroyImmediate(root); }
        }
        [Test] public void OriginalMeshLabelAndProportionsAreShared()
        {
            GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(LataMeshyAssets.PrefabPath);
            Assert.That(prefab,Is.Not.Null); Assert.That(prefab.GetComponentsInChildren<MonoBehaviour>(),Is.Empty); Assert.That(prefab.GetComponentsInChildren<Collider>(),Is.Empty);
            MeshFilter filter=prefab.GetComponentInChildren<MeshFilter>();
            Assert.That(AssetDatabase.GetAssetPath(filter.sharedMesh),Does.StartWith(LataMeshyAssets.Source).And.EndWith(".fbx"));
            Material material=prefab.GetComponentInChildren<MeshRenderer>().sharedMaterial;
            Assert.That(material.shader.name,Is.EqualTo("Universal Render Pipeline/Lit")); Assert.That(material.GetColor("_BaseColor"),Is.EqualTo(Color.white));
            Assert.That(AssetDatabase.GetAssetPath(material.GetTexture("_BaseMap")),Does.StartWith(LataMeshyAssets.Source).And.EndWith("_texture.png"));
            Assert.That(material.GetTexture("_MetallicGlossMap"),Is.Not.Null); Assert.That(material.GetTexture("_BumpMap"),Is.Not.Null);
            GameObject instance=Object.Instantiate(prefab);
            try
            {
                MeshFilter part=instance.GetComponentInChildren<MeshFilter>(); Vector3[] points=part.sharedMesh.vertices.Select(vertex=>part.transform.TransformPoint(vertex)).ToArray();
                Bounds bounds=new Bounds(points[0],Vector3.zero); foreach(Vector3 point in points.Skip(1)) bounds.Encapsulate(point);
                Assert.That(bounds.size.y,Is.EqualTo(.30f).Within(.0001f)); Assert.That(bounds.min.y,Is.EqualTo(0f).Within(.0001f));
                Assert.That(bounds.size.x,Is.InRange(.142f,.158f)); Assert.That(bounds.size.z,Is.InRange(.142f,.158f));
                TestContext.WriteLine("Dimensiones de pie: "+bounds.size+". Malla original: "+filter.sharedMesh.vertexCount+" vértices.");
                System.IO.File.WriteAllText("C:/Proyectos/AquiNoPasoNada/Documentation/Verification/LataMeshy/ModelBounds.json",JsonUtility.ToJson(new BoundsData{size=bounds.size,minimum=bounds.min,maximum=bounds.max},true));
            }
            finally { Object.DestroyImmediate(instance); }
        }
        [TestCase("Hito4B_RevisionQuinta",10,28,12,24)]
        [TestCase("Hito3_5_LaPedaDelViernes",8,16,7,2)]
        [TestCase("Hito4C_LosXVDeLaDestruccion",16,143,19,88)]
        public void AllCanVisualsAreReplacedAndSupported(string scene,int cans,int trash,int stains,int chairs)
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+scene+".unity"); Physics.SyncTransforms();
            TrashPickup[] items=Object.FindObjectsByType<TrashPickup>();
            Assert.That(items.Length,Is.EqualTo(trash)); Assert.That(Object.FindObjectsByType<CleanableStain>().Length,Is.EqualTo(stains)); Assert.That(Object.FindObjectsByType<CarryableFurniture>().Length,Is.EqualTo(chairs));
            var selected=items.Where(item=>item.transform.Find("LataModeloEspecial_Visual")!=null).ToArray(); Assert.That(selected.Length,Is.EqualTo(cans));
            Assert.That(selected.Select(item=>item.Identifier).Distinct().Count(),Is.EqualTo(cans));
            Assert.That(selected.Select(item=>item.transform.Find("LataModeloEspecial_Visual").GetComponentInChildren<MeshFilter>().sharedMesh).Distinct().Count(),Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).Where(item=>item.name.StartsWith("Lata ") || item.name=="Banda de lata" || item.name=="Anilla de lata" || item.name=="Vaso rojo").All(item=>!item.enabled),Is.True);
            int lying=0;
            foreach(var item in selected)
            {
                Transform visual=item.transform.Find("LataModeloEspecial_Visual"); Assert.That(item.GetComponentsInChildren<Transform>(true).Count(child=>child.name==visual.name),Is.EqualTo(1));
                MeshFilter mesh=visual.GetComponentInChildren<MeshFilter>();
                float bottom=mesh.sharedMesh.vertices.Min(vertex=>mesh.transform.TransformPoint(vertex).y);
                Assert.That(bottom-LataMeshyInstaller.Support(item.transform),Is.EqualTo(.002f).Within(.0001f));
                if(Mathf.Abs(Vector3.Dot(visual.up,Vector3.up))<.1f) lying++;
            }
            Assert.That(lying,Is.GreaterThan(0).And.LessThan(cans));
            Assert.That(LataMeshyInstaller.ApplyToLoadedScene(),Is.Zero,"Reintegrar no debe duplicar ni modificar las latas.");
        }
        [System.Serializable] private sealed class BoundsData { public Vector3 size,minimum,maximum; }
    }
}
