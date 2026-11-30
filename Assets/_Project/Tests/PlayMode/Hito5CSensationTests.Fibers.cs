#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class Hito5CSensationTests
    {
        [UnityTest] public IEnumerator CottonPhysicsDrapesOnContactAndFreezesDuringPause()
        {
            yield return Select(3); yield return new WaitForSeconds(.7f);
            var rig=player.GetComponent<ToolGripPresentation>(); var physics=rig.CottonPhysics;
            Assert.That(physics,Is.Not.Null); Assert.That(physics.Simulation,Is.Not.Null);
            var simulation=physics.Simulation; Assert.That(simulation.Steps,Is.GreaterThan(0));
            Assert.That(simulation[0,simulation.Nodes-1].y,Is.LessThan(simulation[0,0].y-.09f),"En reposo el algodón cuelga de la abrazadera por gravedad.");
            var stain=mission.Stains.Items.First(item=>item.RequiredTool==ToolKind.Mop); AimStain(stain); inputs.Press(mouse.leftButton);
            int floorContacts=0;
            for(int frame=0;frame<30;frame++)
            {
                if(frame%5==0 && !stain.IsCompleted) AimStain(stain,true); yield return null;
                floorContacts=Mathf.Max(floorContacts,simulation.FloorContacts);
            }
            Assert.That(stain.Progress,Is.GreaterThan(0f)); Assert.That(floorContacts,Is.GreaterThan(0));
            Assert.That(rig.Mop.FiberMesh.sharedMesh.vertexCount,Is.GreaterThan(6000));
            Assert.That(rig.Mop.FiberMesh.sharedMesh,Is.Not.SameAs(rig.ShadowMop.FiberMesh.sharedMesh),"La sombra tiene su apoyo físico propio.");
            using(var capture=new FpsCapture(camera,1080)) capture.Image(Evidence+contract+"_AlgodonFisico1080.png");
            yield return Escape(); Assert.That(mission.Activity.IsPaused,Is.True);
            int ticks=simulation.Steps; Vector3 tip=simulation[0,simulation.Nodes-1];
            yield return new WaitForSecondsRealtime(.12f);
            Assert.That(simulation.Steps,Is.EqualTo(ticks)); Assert.That(simulation[0,simulation.Nodes-1],Is.EqualTo(tip));
            inputs.Release(mouse.leftButton); yield return Escape(); yield return new WaitForSeconds(.3f);
            Assert.That(polish.Motion.HasContact,Is.False); Assert.That(feedback.LoopSource.isPlaying,Is.False);
            for(int strand=0;strand<simulation.Strands;strand++)
            {
                Vector3 end=simulation[strand,simulation.Nodes-1],root=simulation[strand,0];
                Assert.That(float.IsNaN(end.x),Is.False); Assert.That(Vector3.Distance(end,root),Is.LessThan(.5f));
            }
            ticks=simulation.Steps; yield return Select(1); yield return null; int hidden=simulation.Steps;
            yield return null; Assert.That(simulation.Steps,Is.EqualTo(hidden));
            yield return Select(3); yield return new WaitForSeconds(.1f); Assert.That(simulation.Steps,Is.GreaterThan(ticks));
            TestContext.WriteLine(contract+": algodón con gravedad, contacto físico y malla propia por vista/sombra; Esc congela la simulación, reanudar/cambiar no conserva impulsos antiguos.");
        }
    }
}
#endif
