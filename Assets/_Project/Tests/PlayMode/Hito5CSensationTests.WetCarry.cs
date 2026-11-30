#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class Hito5CSensationTests
    {
        [UnityTest] public IEnumerator WetCottonStaysCalmDuringRealWalkingAndCameraMovement()
        {
            yield return Select(3); yield return new WaitForSeconds(.5f); SetWetWalkStart();
            player.enabled=true; player.Configure(player.CameraPivot,mission.Activity);
            Vector3 start=player.transform.position,forward=player.transform.forward; float turn=0f; Vector3 walked=start;
            var physics=player.GetComponent<ToolGripPresentation>().CottonPhysics;
            bool record=contract=="contrato-02"; string directory="C:/Proyectos/AquiNoPasoNada/Logs/TrapeadorMojado/Frames";
            if(record) Directory.CreateDirectory(directory);
            var samples=new List<float>(); int channels=AudioSettings.speakerMode==AudioSpeakerMode.Mono?1:2,rate=AudioSettings.outputSampleRate;
            int carried=0,cleaningFrames=0; float yaw=0f,pitch=0f;
            CleanableStain stain=mission.Stains.Items.First(item=>item.RequiredTool==ToolKind.Mop);
            using(var capture=record?new FpsCapture(camera,1080):null)
            {
                Time.captureFramerate=30; if(record) Assert.That(AudioRenderer.Start(),Is.True);
                try
                {
                    for(int frame=0;frame<240;frame++)
                    {
                        if(frame==30) inputs.Press(keyboard.wKey);
                        if(frame==45) inputs.Release(keyboard.wKey);
                        if(frame==90) { walked=player.transform.position; player.enabled=false; AimStain(stain); }
                        if(frame==105) inputs.Press(mouse.leftButton);
                        if(frame>=105 && frame<180 && frame%8==1 && !stain.IsCompleted) AimStain(stain,true);
                        if(frame==180)
                        {
                            inputs.Release(mouse.leftButton);
                            camera.transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up));
                        }
                        if(frame<90)
                        {
                            float desiredYaw=frame<30 || frame>=60?Mathf.Sin(frame*.10f)*20f:0f;
                            float desiredPitch=frame<30 || frame>=60?Mathf.Sin(frame*.13f)*8f:0f;
                            InputSystem.QueueDeltaStateEvent(mouse.delta,new Vector2((desiredYaw-yaw)/player.Sensitivity,-(desiredPitch-pitch)/player.Sensitivity)); yaw=desiredYaw; pitch=desiredPitch;
                        }
                        yield return null;
                        if(frame<90) turn=Mathf.Max(turn,Vector3.Angle(forward,player.transform.forward));
                        if(frame>5)
                        {
                            Assert.That(physics.IsCarriedResponse,Is.EqualTo(!polish.Motion.HasContact));
                            if(physics.IsCarriedResponse) carried++; else cleaningFrames++;
                        }
                        if(record)
                        {
                            capture.Image(Path.Combine(directory,frame.ToString("D4")+".png"));
                            int count=AudioRenderer.GetSampleCountForCaptureFrame();
                            using(var buffer=new NativeArray<float>(count*channels,Allocator.Temp)) { Assert.That(AudioRenderer.Render(buffer),Is.True); samples.AddRange(buffer.ToArray()); }
                        }
                    }
                }
                finally { if(record) AudioRenderer.Stop(); Time.captureFramerate=0; inputs.Release(keyboard.wKey); inputs.Release(mouse.leftButton); player.enabled=false; }
            }
            Assert.That(Vector3.ProjectOnPlane(walked-start,Vector3.up).magnitude,Is.GreaterThan(.5f),"W debe mover realmente el CharacterController.");
            Assert.That(turn,Is.GreaterThan(10f),"El Mouse debe girar realmente la cámara.");
            Assert.That(carried,Is.GreaterThan(60)); Assert.That(cleaningFrames,Is.GreaterThan(0)); Assert.That(stain.Progress,Is.GreaterThan(0f));
            if(record)
            {
                using(var writer=new BinaryWriter(File.Create(Evidence+"Mojado1080.wav")))
                {
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); writer.Write(36+samples.Count*2); writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                    writer.Write(16); writer.Write((short)1); writer.Write((short)channels); writer.Write(rate); writer.Write(rate*channels*2); writer.Write((short)(channels*2)); writer.Write((short)16);
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(samples.Count*2); foreach(float value in samples) writer.Write((short)(Mathf.Clamp(value,-1f,1f)*short.MaxValue));
                }
            }
            File.WriteAllText(Evidence+contract+"_CaminarYGirar.json","{\"walkedMeters\":"+Invariant(Vector3.ProjectOnPlane(walked-start,Vector3.up).magnitude)+",\"cameraTurnDegrees\":"+Invariant(turn)+",\"carriedFrames\":"+carried+",\"cleaningFrames\":"+cleaningFrames+"}");
        }
        private void SetWetWalkStart()
        {
            for(int x=-3;x<=3;x++) for(int z=-4;z<=2;z++)
            {
                Vector3 position=new Vector3(x,.035f,z);
                if(!Free(position) || !Physics.Raycast(position+Vector3.up*.1f,Vector3.down,.3f)) continue;
                foreach(Vector3 direction in new[]{Vector3.forward,Vector3.back,Vector3.left,Vector3.right})
                {
                    bool free=true;
                    for(int step=1;step<=8;step++)
                    {
                        Vector3 point=position+direction*(step*.4f);
                        if(!Free(point) || !Physics.Raycast(point+Vector3.up*.1f,Vector3.down,.3f)) { free=false; break; }
                    }
                    if(!free) continue;
                    Teleport(position); player.transform.rotation=Quaternion.LookRotation(direction); player.CameraPivot.localRotation=Quaternion.identity;
                    camera.transform.localRotation=Quaternion.identity; return;
                }
            }
            Assert.Fail("No hay un tramo libre para caminar con el trapeador en "+contract);
        }
    }
}
#endif
