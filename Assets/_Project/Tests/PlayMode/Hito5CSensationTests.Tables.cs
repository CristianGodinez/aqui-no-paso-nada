#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class Hito5CSensationTests
    {
        [UnityTest] public IEnumerator IdleMopRemainsClearOfTablesWithoutCleaningThem()
        {
            string evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/RecipientesYMesas/"; Directory.CreateDirectory(evidence);
            yield return Select(3); var rig=player.GetComponent<ToolGripPresentation>();
            CleanableStain stain=mission.Stains.Items.First(item=>item.RequiredTool==ToolKind.Sponge && item.transform.position.y>.5f);
            AimStain(stain); Vector3 target=stain.transform.position;
            Collider table=Physics.RaycastAll(target+Vector3.up*.12f,Vector3.down,.3f).Where(hit=>hit.collider.GetComponentInParent<CleanableStain>()==null && hit.collider.GetComponentInParent<TrashPickup>()==null && hit.normal.y>.9f).OrderBy(hit=>hit.distance).First().collider;
            float before=stain.Progress,minimum=float.MaxValue,maximumStep=0f; int inside=0; Vector3 last=rig.CottonPhysics.Simulation[0,8];
            inputs.Press(mouse.leftButton);
            for(int frame=0;frame<90;frame++)
            {
                camera.transform.LookAt(target+new Vector3(Mathf.Sin(frame*.08f)*.24f,Mathf.Cos(frame*.09f)*.06f,0f)); yield return null;
                Assert.That(polish.Motion.HasContact,Is.False); Assert.That(feedback.LoopSource.isPlaying,Is.False);
                if(frame<20) { last=rig.CottonPhysics.Simulation[0,8]; continue; }
                var simulation=rig.CottonPhysics.Simulation;
                for(int strand=0;strand<simulation.Strands;strand++) for(int node=0;node<simulation.Nodes;node++)
                {
                    Vector3 point=simulation[strand,node]; float distance=Vector3.Distance(point,table.ClosestPoint(point)); minimum=Mathf.Min(minimum,distance);
                    if(distance<.0001f) inside++;
                }
                maximumStep=Mathf.Max(maximumStep,Vector3.Distance(last,simulation[0,8])); last=simulation[0,8];
            }
            inputs.Release(mouse.leftButton); Assert.That(stain.Progress,Is.EqualTo(before));
            using(var capture=new FpsCapture(camera,1080)) capture.Image(evidence+contract+"_TrapeadorJuntoMesa.png");
            File.WriteAllText(evidence+contract+"_Mesa.json","{\"minimumFiberClearance\":"+Invariant(minimum)+",\"insideSamples\":"+inside+",\"maximumTipStep\":"+Invariant(maximumStep)+",\"tableStainUnchanged\":true}");
            Assert.That(inside,Is.Zero,"Las mechas de reposo no deben quedar dentro de la mesa.");
            Assert.That(minimum,Is.GreaterThan(.02f),"En reposo debe quedar espacio para el algodón, sin apoyarlo en una mesa.");
            Assert.That(maximumStep,Is.LessThan(.2f),"No debe haber saltos de la punta al mirar alrededor de la mesa.");
        }
    }
}
#endif
