using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Furniture;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class PartyPropArtTests
    {
        [TestCase("Hito3_5_LaPedaDelViernes",16,7,2)]
        [TestCase("Hito4B_RevisionQuinta",28,12,24)]
        [TestCase("Hito4C_LosXVDeLaDestruccion",143,19,88)]
        public void BagsRestOnTablesWithTheirColliderAndOriginalGoalCounts(string name,int trash,int stains,int furniture)
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+name+".unity"); Physics.SyncTransforms();
            Assert.That(Object.FindObjectsByType<TrashPickup>(),Has.Length.EqualTo(trash)); Assert.That(Object.FindObjectsByType<CleanableStain>(),Has.Length.EqualTo(stains)); Assert.That(Object.FindObjectsByType<CarryableFurniture>(),Has.Length.EqualTo(furniture));
            var bags=Object.FindObjectsByType<TrashPickup>().Where(item=>item.transform.Find("BolsaPapas_Visual")!=null).ToArray(); Assert.That(bags,Has.Length.EqualTo(3));
            foreach(var bag in bags)
            {
                Transform model=bag.transform.Find("BolsaPapas_Visual"); Bounds bounds=model.GetComponentInChildren<Renderer>().bounds;
                Assert.That(Vector3.Dot(model.forward,Vector3.up),Is.GreaterThan(.99f)); Assert.That(bounds.size.y,Is.LessThan(.14f)); Assert.That(bounds.size.z,Is.GreaterThan(.44f)); Assert.That(bounds.min.y,Is.GreaterThan(.60f));
                float support=Physics.RaycastAll(bounds.center+Vector3.up*.2f,Vector3.down,1f).Where(hit=>hit.collider.GetComponentInParent<TrashPickup>()==null&&hit.collider.GetComponentInParent<CleanableStain>()==null&&hit.normal.y>.95f&&hit.point.y<=bounds.min.y+.01f).Max(hit=>hit.point.y);
                Assert.That(bounds.min.y-support,Is.InRange(.002f,.007f));
                Assert.That(Vector3.Distance(bag.InteractionPosition,bounds.center),Is.LessThan(.001f)); Assert.That(bag.GetComponent<Collider>().bounds.Contains(bounds.center),Is.True);
            }
            foreach(var renderer in Object.FindObjectsByType<Renderer>().Where(item=>item.name.Contains("Papel picado")||item.name.Contains("papel picado")||item.transform.GetComponentsInParent<Transform>(true).Any(parent=>parent.name=="Árbol de patio"||parent.name=="Inflable sin alberca"||parent.name=="Arreglo floral"))) Assert.That(renderer.enabled&&renderer.gameObject.activeInHierarchy,Is.False,renderer.name);
            foreach(var renderer in Object.FindObjectsByType<MeshRenderer>().Where(item=>item.name=="Geometría agrupada · Follaje")) Assert.That(renderer.bounds.max.y,Is.LessThan(2.5f),"No deben permanecer copas esféricas en el lote.");
        }
        [Test]
        public void TablewareHasAnOpenGlassAndNonCubicalCakeInEveryExistingPlateGroup()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity");
            var dishes=Object.FindObjectsByType<TrashPickup>().Where(item=>item.transform.Find("Vajilla_Visual")!=null).ToArray(); Assert.That(dishes.Length,Is.EqualTo(80));
            foreach(var dish in dishes)
            {
                Transform visual=dish.transform.Find("Vajilla_Visual"); var glass=visual.Find("Vaso hueco de plástico").GetComponent<Renderer>(); Assert.That(glass.sharedMaterial.GetFloat("_Surface"),Is.EqualTo(1f)); Assert.That(glass.sharedMaterial.color.a,Is.LessThan(.3f));
                Vector3 cupPosition=glass.transform.localPosition; Assert.That(new Vector2(cupPosition.x,cupPosition.z).magnitude,Is.GreaterThan(.18f),"El vaso debe quedar al lado del plato.");
                Assert.That(dish.GetComponentsInChildren<Renderer>().Where(item=>item.name=="Rebanada de pastel"||item.name=="Vaso tumbado en mesa"||item.name=="Copa de invitados").All(item=>!item.enabled),Is.True);
                Assert.That(dish.GetComponentsInChildren<MeshCollider>(),Is.Empty);
            }
        }
        [Test]
        public void PresentationAnchorDefaultsToTheHistoricalRootAndCanBeMovedIndependently()
        {
            var root=new GameObject("Prueba de representación");
            try
            {
                root.transform.position=new Vector3(7f,.02f,2f); var pickup=root.AddComponent<TrashPickup>(); Assert.That(pickup.InteractionPosition,Is.EqualTo(root.transform.position));
                var anchor=new GameObject("Modelo sobre mesa").transform; anchor.SetParent(root.transform); anchor.position=new Vector3(-3f,.8f,4f);
                var serialized=new SerializedObject(pickup); serialized.FindProperty("interactionAnchor").objectReferenceValue=anchor; serialized.ApplyModifiedPropertiesWithoutUndo();
                Assert.That(pickup.InteractionPosition,Is.EqualTo(anchor.position)); Assert.That(root.transform.position,Is.EqualTo(new Vector3(7f,.02f,2f)));
            }
            finally { Object.DestroyImmediate(root); }
        }
    }
}
