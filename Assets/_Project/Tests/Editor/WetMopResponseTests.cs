using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEngine;

namespace AquiNoPasoNada.Tests
{
    public sealed class WetMopResponseTests
    {
        [Test] public void WiderHandleKeepsItsLengthAndTheFerruleFitsAroundIt()
        {
            var settings=Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas"); var mop=Object.Instantiate(settings.mopModel);
            try
            {
                mop.SetHandleDiameter(settings.mopHandleDiameter); mop.Pose(Vector3.zero,Vector3.up,Vector3.forward,new Vector3(.3f,1.4f,-.4f),settings.mopFirstPersonHandleLength);
                Assert.That(mop.Shaft.lossyScale.x,Is.EqualTo(.036f).Within(.0001f)); Assert.That(mop.Shaft.lossyScale.z,Is.EqualTo(.036f).Within(.0001f));
                Assert.That(mop.Shaft.lossyScale.y*2f,Is.EqualTo(settings.mopFirstPersonHandleLength).Within(.0001f));
                Assert.That(mop.transform.Find("Virola azul").lossyScale.x,Is.GreaterThan(mop.Shaft.lossyScale.x));
            }
            finally { Object.DestroyImmediate(mop.gameObject); }
        }
        [Test] public void WetCarriedCottonHasLessDeflectionDuringWalkingAndYaw()
        {
            var settings=ScriptableObject.CreateInstance<MopFiberSettings>();
            try
            {
                var old=new MopFiberSolver(settings,null); var wet=new MopFiberSolver(settings,null); var rest=new MopFiberSolver(settings,null);
                Matrix4x4 previous=Matrix4x4.TRS(Vector3.up*2f,Quaternion.identity,Vector3.one);
                old.Reset(previous,false); wet.Reset(previous,false); rest.Reset(previous,false);
                for(int step=0;step<120;step++) { old.Step(settings.fixedStep,previous); wet.Step(settings.fixedStep,previous,true); rest.Step(settings.fixedStep,previous); }
                Vector3[] reference=new Vector3[rest.Strands]; for(int strand=0;strand<rest.Strands;strand++) reference[strand]=previous.inverse.MultiplyPoint3x4(rest[strand,rest.Nodes-1]);
                float oldPeak=0f,wetPeak=0f;
                for(int step=0;step<180;step++)
                {
                    float t=step*settings.fixedStep;
                    Matrix4x4 frame=Matrix4x4.TRS(new Vector3(t,.025f*Mathf.Sin(t*12f)+2f,.18f*Mathf.Sin(t*5f)),Quaternion.Euler(0f,Mathf.Sin(t*7f)*55f,0f),Vector3.one);
                    old.Step(settings.fixedStep,frame); wet.Carry(frame*previous.inverse,settings.carriedMotionFollow); wet.Step(settings.fixedStep,frame,true);
                    float oldMean=0f,wetMean=0f;
                    for(int strand=0;strand<rest.Strands;strand++)
                    {
                        oldMean+=Vector3.Distance(frame.inverse.MultiplyPoint3x4(old[strand,old.Nodes-1]),reference[strand]);
                        wetMean+=Vector3.Distance(frame.inverse.MultiplyPoint3x4(wet[strand,wet.Nodes-1]),reference[strand]);
                    }
                    oldPeak=Mathf.Max(oldPeak,oldMean/rest.Strands); wetPeak=Mathf.Max(wetPeak,wetMean/rest.Strands); previous=frame;
                }
                Assert.That(wetPeak,Is.LessThan(oldPeak*.6f),"Caminar y girar no deben provocar el latigazo anterior.");
                TestContext.WriteLine("Desviación media máxima: anterior="+oldPeak+" m; mojado="+wetPeak+" m.");
            }
            finally { Object.DestroyImmediate(settings); }
        }
        [Test] public void WetCarryParametersDoNotChangeTheApprovedCleaningSimulation()
        {
            var normal=ScriptableObject.CreateInstance<MopFiberSettings>(); var changed=Object.Instantiate(normal);
            try
            {
                changed.carriedDamping=100f; changed.carriedMaximumSpeed=.1f; changed.carriedMotionFollow=0f;
                var a=new MopFiberSolver(normal,null); var b=new MopFiberSolver(changed,null); Matrix4x4 frame=Matrix4x4.TRS(Vector3.up*2f,Quaternion.identity,Vector3.one);
                a.Reset(frame,false); b.Reset(frame,false);
                for(int step=0;step<90;step++)
                {
                    frame=Matrix4x4.TRS(new Vector3(Mathf.Sin(step*.2f)*.08f,2f,0f),Quaternion.identity,Vector3.one);
                    a.Step(normal.fixedStep,frame); b.Step(normal.fixedStep,frame,false);
                }
                for(int strand=0;strand<a.Strands;strand++) for(int node=0;node<a.Nodes;node++) Assert.That(b[strand,node],Is.EqualTo(a[strand,node]));
            }
            finally { Object.DestroyImmediate(normal); Object.DestroyImmediate(changed); }
        }
    }
}
