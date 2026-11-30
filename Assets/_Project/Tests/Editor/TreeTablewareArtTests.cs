using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class TreeTablewareArtTests
    {
        [Test] public void TreeUsesOriginalSharedFbxAndUrpWithGroundPivot()
        {
            GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(ShadeTreeAssets.PrefabPath); Assert.That(prefab,Is.Not.Null);
            MeshFilter part=prefab.GetComponentInChildren<MeshFilter>(); Assert.That(AssetDatabase.GetAssetPath(part.sharedMesh),Does.StartWith(ShadeTreeAssets.Source).And.EndWith(".fbx"));
            Assert.That(part.sharedMesh.triangles.Length/3,Is.EqualTo(6307)); Assert.That(prefab.GetComponentsInChildren<MeshCollider>(),Is.Empty);
            Material material=part.GetComponent<Renderer>().sharedMaterial; Assert.That(material.shader.name,Is.EqualTo("Universal Render Pipeline/Lit")); Assert.That(material.color,Is.EqualTo(Color.white));
            Assert.That(AssetDatabase.GetAssetPath(material.GetTexture("_BaseMap")),Does.StartWith(ShadeTreeAssets.Source)); Assert.That(material.GetTexture("_BumpMap"),Is.Not.Null);
            GameObject instance=Object.Instantiate(prefab);
            try { Bounds bounds=instance.GetComponentInChildren<Renderer>().bounds; Assert.That(bounds.min.y,Is.EqualTo(0f).Within(.001f)); Assert.That(bounds.size.y,Is.EqualTo(5f).Within(.001f)); }
            finally { Object.DestroyImmediate(instance); }
        }
        [TestCase("Hito3_5_LaPedaDelViernes")]
        [TestCase("Hito4B_RevisionQuinta")]
        [TestCase("Hito4C_LosXVDeLaDestruccion")]
        public void TreeInstancesReplaceAllArchivedLocationsWithoutOldSphereCanopies(string scene)
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+scene+".unity");
            var old=Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Where(item=>item.name=="Árbol de patio"||item.name=="Ubicación para árbol con modelo").ToArray();
            Transform root=GameObject.Find("Árboles Meshy · colonia").transform; Assert.That(root.childCount,Is.EqualTo(old.Length).And.GreaterThan(0));
            Mesh shared=AssetDatabase.LoadAssetAtPath<GameObject>(ShadeTreeAssets.PrefabPath).GetComponentInChildren<MeshFilter>().sharedMesh;
            foreach(Transform tree in root)
            {
                Assert.That(tree.GetComponentInChildren<MeshFilter>().sharedMesh,Is.SameAs(shared)); Assert.That(old.Any(item=>Vector3.Distance(item.position,tree.position)<.001f),Is.True);
                Assert.That(tree.GetComponentsInChildren<MeshCollider>(),Is.Empty);
            }
            foreach(var previous in old) Assert.That(previous.GetComponentsInChildren<Renderer>(true).Any(renderer=>renderer.enabled&&renderer.gameObject.activeInHierarchy),Is.False);
        }
        [Test] public void LargerDishesHaveMixedCupStatesDirectionsAndAccuratePerPartHitboxes()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity"); Physics.SyncTransforms();
            var goals=Object.FindObjectsByType<TrashPickup>().Where(item=>item.transform.Find("Vajilla_Visual")!=null).ToArray(); Assert.That(goals,Has.Length.EqualTo(80));
            int standing=0,fallen=0; var headings=new System.Collections.Generic.HashSet<int>();
            foreach(var goal in goals)
            {
                Transform visual=goal.transform.Find("Vajilla_Visual"),plate=visual.Find("Plato con borde y cavidad"),cup=visual.Find("Vaso hueco de plástico");
                Assert.That(RecipientesCampanaRevision.VisualBounds(plate.gameObject).size.x,Is.EqualTo(.38f).Within(.004f)); Assert.That(cup.TransformVector(Vector3.up*.122f).magnitude,Is.EqualTo(.22f).Within(.001f));
                float vertical=Mathf.Abs(Vector3.Dot(cup.up,Vector3.up)); if(vertical>.95f) standing++; else { fallen++; Assert.That(vertical,Is.LessThan(.15f)); headings.Add(Mathf.RoundToInt(cup.eulerAngles.y)); }
                Assert.That(cup.GetComponent<Collider>().enabled,Is.True); Assert.That(goal.GetComponent<BoxCollider>().size.x,Is.LessThan(.45f)); Assert.That(goal.GetComponentsInChildren<MeshCollider>(),Is.Empty);
                float bottom=RecipientesCampanaRevision.VisualBounds(cup.gameObject).min.y,plateBottom=RecipientesCampanaRevision.VisualBounds(plate.gameObject).min.y;
                Assert.That(bottom-plateBottom,Is.EqualTo(.001f).Within(.002f));
            }
            Assert.That(standing,Is.EqualTo(30)); Assert.That(fallen,Is.EqualTo(50)); Assert.That(headings.Count,Is.GreaterThan(30));
        }
    }
}
