using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class MopFiberPhysicsTests
    {
        [Test] public void ReleasedCottonFallsAndRetainsInertiaWhenTheClampMoves()
        {
            var settings=ScriptableObject.CreateInstance<MopFiberSettings>();
            try
            {
                var solver=new MopFiberSolver(settings,null); Matrix4x4 pose=Matrix4x4.TRS(Vector3.up*2f,Quaternion.identity,Vector3.one); solver.Reset(pose,true);
                float before=solver[0,solver.Nodes-1].y;
                for(int step=0;step<100;step++) solver.Step(settings.fixedStep,pose);
                Assert.That(solver[0,solver.Nodes-1].y,Is.LessThan(before-.1f),"El extremo debe caer por gravedad sin animación del mango.");
                Vector3 tip=solver[0,solver.Nodes-1]; Matrix4x4 moved=Matrix4x4.TRS(new Vector3(.08f,2f,0f),Quaternion.identity,Vector3.one);
                solver.Step(settings.fixedStep,moved);
                Assert.That(Vector3.Distance(solver[0,solver.Nodes-1],tip),Is.LessThan(.06f),"El extremo libre conserva inercia mientras la abrazadera se desplaza.");
                Assert.That(Vector3.Distance(solver[0,0],moved.MultiplyPoint3x4(solver.Root(0,0))),Is.LessThan(.00001f));
                Assert.That(Vector3.Distance(solver[0,solver.Nodes-1],solver[0,0]),Is.LessThan(settings.length*1.2f));
            }
            finally { Object.DestroyImmediate(settings); }
        }
        [Test] public void FibersRestOnTheFloorAndBendAgainstFurnitureWithoutAddingBodies()
        {
            var settings=ScriptableObject.CreateInstance<MopFiberSettings>(); var owner=new GameObject("Verificación de algodón");
            GameObject floor=GameObject.CreatePrimitive(PrimitiveType.Cube),wall=GameObject.CreatePrimitive(PrimitiveType.Cube);
            try
            {
                Vector3 origin=new Vector3(1000f,0f,1000f);
                floor.transform.position=origin-Vector3.up*.1f; floor.transform.localScale=new Vector3(2f,.2f,2f);
                wall.transform.position=origin+new Vector3(.16f,.2f,0f); wall.transform.localScale=new Vector3(.04f,.4f,1f); Physics.SyncTransforms();
                var world=new MopFiberWorld(owner.transform); var solver=new MopFiberSolver(settings,world); Matrix4x4 pose=Matrix4x4.TRS(origin+Vector3.up*.004f,Quaternion.identity,Vector3.one);
                Assert.That(world.Refresh(origin,.4f),Is.True); solver.Reset(pose,true);
                for(int step=0;step<120;step++) solver.Step(settings.fixedStep,pose);
                Assert.That(solver.FloorContacts,Is.GreaterThan(0));
                for(int strand=0;strand<solver.Strands;strand++) for(int node=2;node<solver.Nodes;node++)
                {
                    Vector3 point=solver[strand,node]; Assert.That(point.y,Is.GreaterThanOrEqualTo(settings.radius-.0015f));
                    Assert.That(point.x,Is.LessThan(origin.x+.14f-settings.radius+.002f));
                    Assert.That(float.IsNaN(point.x),Is.False);
                }
                Assert.That(owner.GetComponentsInChildren<Rigidbody>(),Is.Empty);
            }
            finally { Object.DestroyImmediate(owner); Object.DestroyImmediate(floor); Object.DestroyImmediate(wall); Object.DestroyImmediate(settings); }
        }
        [Test] public void ReusableCottonHasDenseBraidsAndAProperlyConnectedBlueFerrule()
        {
            var settings=Resources.Load<MopFiberSettings>("Tools/FibrasTrapeador"); var mop=Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas").mopModel;
            Assert.That(settings,Is.Not.Null); Assert.That(mop.FiberMesh,Is.Not.Null);
            Assert.That(mop.FiberMesh.sharedMesh.vertexCount,Is.InRange(6000,20000));
            Assert.That(mop.transform.Find("Virola azul"),Is.Not.Null); Assert.That(mop.GetComponentsInChildren<Collider>(),Is.Empty);
            Assert.That(mop.FiberMesh.GetComponent<Renderer>().sharedMaterial.shader.name,Is.EqualTo("Universal Render Pipeline/Lit"));
        }
    }
}
