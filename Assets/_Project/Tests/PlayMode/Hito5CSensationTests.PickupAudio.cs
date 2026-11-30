#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class Hito5CSensationTests
    {
        [UnityTest] public IEnumerator UploadedBagPickupSoundReplacesPreviousClipAndRespectsOptionsPauseAndRestore()
        {
            AudioClip clip=Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas").pickup;
            Assert.That(clip,Is.Not.Null); Assert.That(clip.name,Is.EqualTo("BolsaRecoger_Usuario"));
            Assert.That(clip.LoadAudioData(),Is.True); yield return null;
            Assert.That(clip.loadState,Is.EqualTo(AudioDataLoadState.Loaded)); Assert.That(clip.length,Is.GreaterThan(0f));
            var pcm=new float[clip.samples*clip.channels]; Assert.That(clip.GetData(pcm,0),Is.True); Assert.That(pcm.Any(sample=>Mathf.Abs(sample)>.01f),Is.True);
            Assert.That(session.Options.TrySave(new GameOptions{master=.7f,effects=.4f,music=.2f},player,out _),Is.True);
            Assert.That(polish.Pickup.Source.volume,Is.EqualTo(Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas").pickupVolume*.4f).Within(.001f));
            yield return Select(1); var trash=mission.Trash.Items.First(item=>item.CanInteract); AimTrash(trash); yield return null;
            int confirmations=polish.Pickup.Confirmations; inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null;
            Assert.That(trash.IsCollected,Is.True); Assert.That(polish.Pickup.Confirmations,Is.EqualTo(confirmations+1)); Assert.That(polish.Pickup.LastCount,Is.InRange(1,3)); Assert.That(polish.Pickup.Source.isPlaying,Is.True);
            yield return Escape(); Assert.That(mission.GetComponent<MissionPauseController>().IsOpen,Is.True); Assert.That(polish.Pickup.Source.isPlaying,Is.False);
            yield return Escape(); Assert.That(polish.Pickup.Source.isPlaying,Is.False);
            Assert.That(session.SaveCurrentMission(),Is.True); Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
            Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null; yield return null; Bind();
            Assert.That(polish.Pickup.Confirmations,Is.Zero); Assert.That(polish.Pickup.Source.isPlaying,Is.False);
            string evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/PickupAudio/"; Directory.CreateDirectory(evidence);
            File.WriteAllText(evidence+contract+".json",JsonUtility.ToJson(new PickupAudioResult{contract=contract,clip=clip.name,duration=clip.length,samples=clip.samples,channels=clip.channels,oneConfirmation=true,effectsVolume=true,stoppedOnPause=true,silentAfterRestore=true},true));
        }
        [System.Serializable] private sealed class PickupAudioResult
        {
            public string contract,clip; public float duration; public int samples,channels;
            public bool oneConfirmation,effectsVolume,stoppedOnPause,silentAfterRestore;
        }
    }
}
#endif
