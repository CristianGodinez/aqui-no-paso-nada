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
        [UnityTest]
        public IEnumerator LongFrictionSoundsVaryTheirEntryAndDoNotRestartForBriefContactGaps()
        {
            foreach(ToolKind kind in new[]{ToolKind.Sponge,ToolKind.Mop})
            {
                yield return Select(kind==ToolKind.Sponge?2:3);
                var stain=mission.Stains.Items.First(item=>item.RequiredTool==kind); AimStain(stain);
                inputs.Press(mouse.leftButton); yield return new WaitForSeconds(.11f);
                Assert.That(feedback.LoopSource.isPlaying,Is.True); Assert.That(feedback.LoopSource.clip.length,Is.GreaterThan(12f));
                Assert.That(feedback.LoopSource.time,Is.GreaterThan(.25f));
                int starts=feedback.LoopStarts;
                cleaning.Tick(0f,false); cleaning.Tick(.001f,true);
                Assert.That(feedback.LoopStarts,Is.EqualTo(starts),"Una interrupción breve del contacto no debe reiniciar la textura de sonido.");
                inputs.Release(mouse.leftButton); yield return new WaitForSeconds(.1f);
                Assert.That(feedback.LoopSource.isPlaying,Is.False);
                inputs.Press(mouse.leftButton); yield return new WaitForSeconds(.08f);
                Assert.That(feedback.LoopStarts,Is.GreaterThan(starts)); Assert.That(feedback.LoopSource.isPlaying,Is.True);
                inputs.Release(mouse.leftButton); yield return new WaitForSeconds(.1f);
                yield return Escape(); Assert.That(feedback.LoopSource.isPlaying,Is.False); yield return Escape();
                Assert.That(feedback.LoopSource.isPlaying,Is.False);
            }
        }
    }
}
#endif
