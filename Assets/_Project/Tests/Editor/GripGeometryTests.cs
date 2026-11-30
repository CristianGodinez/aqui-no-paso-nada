using System.Collections.Generic;
using System.Linq;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Tests
{
    public sealed class GripGeometryTests
    {
        [TestCase(1.8f,0f,0f,0f)]
        [TestCase(1.8f,1.57f,1f,0f)]
        [TestCase(1.8f,4.71f,1.5f,0f)]
        [TestCase(1.05f,1.2f,.5f,0f)]
        [TestCase(1.8f,2.4f,.4f,1f)]
        public void ActualLimbMeshesHavePositiveOverlapAcrossTheWholeBody(float height,float phase,float movement,float airborne)
        {
            var instance=Object.Instantiate(Resources.Load<GameObject>("Player/SombraJugador"));
            try
            {
                var body=instance.GetComponent<PlayerShadowBody>(); body.Pose(height,phase,movement,airborne,Vector2.up);
                AssertConnected(body);
            }
            finally { Object.DestroyImmediate(instance); }
        }
        [Test] public void OpenBagAndMopUseSharedMeshesWithoutPhysicsOrFirstPersonShadows()
        {
            var settings=Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas");
            Assert.That(settings.mopModel,Is.Not.Null); Assert.That(settings.openBagModel,Is.Not.Null);
            foreach(GameObject prefab in new[]{settings.mopModel.gameObject,settings.openBagModel})
            {
                Assert.That(prefab.GetComponentsInChildren<Collider>(),Is.Empty);
                Assert.That(prefab.GetComponentsInChildren<Renderer>().All(item=>item.shadowCastingMode==ShadowCastingMode.Off),Is.True);
                Assert.That(prefab.GetComponentsInChildren<MeshFilter>().All(item=>item.sharedMesh!=null),Is.True);
            }
            var mop=Object.Instantiate(settings.mopModel);
            try
            {
                mop.Pose(Vector3.zero,Vector3.up,Vector3.forward,new Vector3(.2f,1.4f,-.4f),settings.mopHandleLength);
                Assert.That(Vector3.Distance(mop.UpperGrip,mop.LowerGrip),Is.InRange(.18f,.30f));
                Assert.That(mop.Shaft.lossyScale.y*2f,Is.EqualTo(settings.mopHandleLength).Within(.001f));
                Assert.That(mop.GetComponentsInChildren<Renderer>().Min(item=>item.bounds.min.y),Is.GreaterThan(-.02f));
            }
            finally { Object.DestroyImmediate(mop.gameObject); }
        }
        [TestCase(.126f)]
        [TestCase(.4f)]
        [TestCase(.7f)]
        [TestCase(1f)]
        public void ShaftRemainsInsideTheHeadConnectorWhenFramingShrinksNearWalls(float scale)
        {
            var mop=Object.Instantiate(Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas").mopModel);
            try
            {
                mop.SetHeadScale(scale); mop.Pose(Vector3.zero,Vector3.up,Vector3.forward,new Vector3(.8f,.5f,-.3f),1.2f);
                Renderer connector=mop.GetComponentsInChildren<Renderer>().Single(item=>item.name=="Unión del mango");
                Vector3 start=mop.Shaft.position-mop.Shaft.up*mop.Shaft.lossyScale.y;
                Assert.That(connector.bounds.Contains(start),Is.True,"El mango no puede separarse del cabezal al reducir el tamaño visual.");
            }
            finally { Object.DestroyImmediate(mop.gameObject); }
        }
        public static void AssertConnected(PlayerShadowBody body)
        {
            var meshes=body.GetComponentsInChildren<MeshFilter>();
            var copies=new List<GameObject>(); var colliders=new List<MeshCollider>();
            try
            {
                foreach(MeshFilter mesh in meshes)
                {
                    var copy=new GameObject(mesh.name+" · prueba geométrica"); copies.Add(copy);
                    copy.transform.SetPositionAndRotation(mesh.transform.position+Vector3.one*1000f,mesh.transform.rotation); copy.transform.localScale=mesh.transform.lossyScale;
                    var collider=copy.AddComponent<MeshCollider>(); collider.sharedMesh=mesh.sharedMesh; collider.convex=true; colliders.Add(collider);
                }
                Physics.SyncTransforms(); var visited=new HashSet<int>{0}; bool found=true;
                while(found)
                {
                    found=false;
                    foreach(int from in visited.ToArray()) for(int to=0;to<colliders.Count;to++)
                    {
                        if(visited.Contains(to)) continue;
                        Collider a=colliders[from],b=colliders[to];
                        if(Physics.ComputePenetration(a,a.transform.position,a.transform.rotation,b,b.transform.position,b.transform.rotation,out _,out float depth) && depth>.001f)
                        { visited.Add(to); found=true; }
                    }
                }
                Assert.That(visited.Count,Is.EqualTo(meshes.Length),"Partes sin unión de volumen: "+string.Join(", ",Enumerable.Range(0,meshes.Length).Where(index=>!visited.Contains(index)).Select(index=>meshes[index].name)));
            }
            finally { foreach(GameObject copy in copies) Object.DestroyImmediate(copy); }
        }
    }
}
