using System.Collections.Generic;
using System.Linq;
using AquiNoPasoNada.Editor;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class UsabilityRevisionTests
    {
        [Test]
        public void TerraceAndConcreteMeetWithoutCoplanarOverlap()
        {
            var scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity");
            var all=scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).ToArray();
            Transform concrete=all.Single(item=>item.name=="Firme de patio y pasos"),tile=all.Single(item=>item.name=="Vitropiso bajo terraza");
            Assert.That(concrete.TransformPoint(Vector3.forward*.5f).z,Is.EqualTo(tile.TransformPoint(Vector3.back*.5f).z).Within(.0001f));
            Assert.That(concrete.localScale.z,Is.EqualTo(9.05f).Within(.0001f));
        }

        [Test]
        public void BothWhiteBoardsAndTheirFourLegsAreRemovedWithoutRemovingObjectives()
        {
            var scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity");
            var parts=scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).Where(item=>new[]{"Cartel de bienvenida","Caballete de bienvenida","Cartel de recepción","Caballete de recepción"}.Contains(item.name)).ToArray();
            Assert.That(parts,Has.Length.EqualTo(6));
            Assert.That(parts.All(item=>!item.gameObject.activeInHierarchy),Is.True);
            Assert.That(Object.FindObjectsByType<CarryableFurniture>(),Has.Length.EqualTo(88));
        }

        [TestCase("Sponge",13.7f)]
        [TestCase("Mop",15.3f)]
        public void FrictionClipsAreLongNonTonalTexturesWithPreservedCompletionSound(string kind,float seconds)
        {
            ToolDefinition definition=AssetDatabase.LoadAssetAtPath<ToolDefinition>("Assets/_Project/ScriptableObjects/Tools/"+kind+".asset");
            AudioClip clip=definition.CleaningLoop;
            Assert.That(clip.length,Is.EqualTo(seconds).Within(.02f)); Assert.That(clip.LoadAudioData(),Is.True);
            var samples=new float[clip.samples*clip.channels]; Assert.That(clip.GetData(samples,0),Is.True);
            Assert.That(samples.Max(value=>Mathf.Abs(value)),Is.InRange(.01f,.8f));
            float difference=0f;
            for(int index=0;index<44100;index+=53) difference+=Mathf.Abs(samples[index]-samples[index+44100]);
            Assert.That(difference,Is.GreaterThan(1f));
            Assert.That(definition.CompletionSound.name,Is.EqualTo("ManchaLimpia"));
        }

        [Test]
        public void WalkableRouteGoesAroundAWallAndDoesNotDrawAnImpossibleShortcut()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var floor=GameObject.CreatePrimitive(PrimitiveType.Cube); floor.transform.position=new Vector3(0f,-.1f,0f); floor.transform.localScale=new Vector3(20f,.2f,20f);
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position=Vector3.up; wall.transform.localScale=new Vector3(.4f,2f,4f);
            Physics.SyncTransforms();
            var planner=new FurnitureWalkableRoute(); var points=new List<Vector3>();
            Assert.That(planner.Find(new Vector3(-3f,.01f,0f),new Vector3(3f,0f,0f),null,null,Physics.DefaultRaycastLayers,points),Is.True);
            Assert.That(points.Count,Is.GreaterThan(2)); Assert.That(points.Max(point=>Mathf.Abs(point.z)),Is.GreaterThan(2f));
            for(int index=0;index<points.Count-1;index++)
                Assert.That(Physics.Linecast(points[index]+Vector3.up*.8f,points[index+1]+Vector3.up*.8f),Is.False);
            Assert.That(planner.VisitedNodes,Is.LessThanOrEqualTo(1000));
            Object.DestroyImmediate(floor); Object.DestroyImmediate(wall);
        }

        [Test]
        public void RouteToADestinationBesideAWallEndsOnItsVisibleSide()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var floor=GameObject.CreatePrimitive(PrimitiveType.Cube); floor.transform.position=new Vector3(0f,-.1f,0f); floor.transform.localScale=new Vector3(20f,.2f,20f);
            var wall=GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position=Vector3.up; wall.transform.localScale=new Vector3(.4f,2f,6f); Physics.SyncTransforms();
            var planner=new FurnitureWalkableRoute(); var points=new List<Vector3>();
            Assert.That(planner.Find(new Vector3(-2f,.01f,0f),new Vector3(.65f,0f,0f),null,null,Physics.DefaultRaycastLayers,points),Is.True);
            Assert.That(points.Last().x,Is.GreaterThan(.48f),"El rastro debe rodear el muro y llegar al lado desde el que se ve el destino.");
            Assert.That(points.Max(point=>Mathf.Abs(point.z)),Is.GreaterThan(3f));
            Object.DestroyImmediate(floor); Object.DestroyImmediate(wall);
        }

        [Test]
        public void ChairClearanceUsesActualMeshyColliderInsteadOfOversizedLegacyBox()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Furniture/SillaPlasticoMexicana_Transportable.prefab");
            GameObject instance=Object.Instantiate(prefab); instance.transform.position=new Vector3(20f,0f,20f); instance.transform.localScale=Vector3.one*1.4f;
            var item=instance.GetComponent<CarryableFurniture>(); var target=new GameObject("Destino de prueba"); item.Configure("usability-test",null,target.transform,null);
            var clearance=new FurniturePlacementClearance(); clearance.Capture(item);
            Assert.That(clearance.LocalBounds.size.x,Is.EqualTo(.56f*1.4f).Within(.001f));
            GameObject blocker=GameObject.CreatePrimitive(PrimitiveType.Cube); blocker.transform.position=new Vector3(.46f,.5f,0f); blocker.transform.localScale=new Vector3(.04f,.6f,.2f); Physics.SyncTransforms();
            Assert.That(clearance.IsClear(item,Physics.DefaultRaycastLayers),Is.True,"El obstáculo está fuera del ancho real de la silla.");
            blocker.transform.position=new Vector3(.2f,.5f,0f); Physics.SyncTransforms();
            Assert.That(clearance.IsClear(item,Physics.DefaultRaycastLayers),Is.False);
            Object.DestroyImmediate(instance); Object.DestroyImmediate(target); Object.DestroyImmediate(blocker);
        }
    }
}
