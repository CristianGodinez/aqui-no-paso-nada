#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using Unity.Collections;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class Hito5CSensationTests
    {
        [UnityTest] public IEnumerator FramingAt720And1080FromFrontFloorAndWall()
        {
            Vector3 initial=player.transform.position;
            Vector3 forward=Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up).normalized;
            foreach(int height in new[]{720,1080})
            {
                using(var capture=new FpsCapture(camera,height))
                {
                    foreach(int number in new[]{1,2,3})
                    {
                        Teleport(initial); camera.transform.rotation=Quaternion.LookRotation(forward); yield return Select(number); yield return new WaitForSeconds(.5f);
                        AssertHandlessFraming(number); capture.Image(Evidence+contract+"_"+height+"_"+number+"_Frente.png");
                        camera.transform.rotation=Quaternion.LookRotation(forward*.25f+Vector3.down); yield return new WaitForSeconds(.25f);
                        AssertHandlessFraming(number); capture.Image(Evidence+contract+"_"+height+"_"+number+"_Piso.png");
                        ApproachWall(); yield return new WaitForSeconds(.25f);
                        if(number==1)
                        {
                            Vector3 mouth=player.GetComponent<ToolGripPresentation>().OpenBag.transform.position;
                            Vector3 delta=mouth-camera.transform.position;
                            Assert.That(Physics.Raycast(camera.transform.position,delta.normalized,delta.magnitude),Is.False,"La pared no debe ocultar la boca de la bolsa.");
                        }
                        AssertHandlessFraming(number); capture.Image(Evidence+contract+"_"+height+"_"+number+"_Pared.png");
                    }
                    foreach(int number in new[]{2,3})
                    {
                        yield return Select(number); var stain=mission.Stains.Items.First(item=>item.RequiredTool==tools.Selected.Kind); AimStain(stain); inputs.Press(mouse.leftButton);
                        yield return new WaitForSeconds(.25f); Assert.That(polish.Motion.HasContact,Is.True); AssertHandlessFraming(number);
                        capture.Image(Evidence+contract+"_"+height+"_"+number+"_Contacto.png");
                        if(number==3)
                        {
                            Vector3 point=cleaning.ContactPoint;
                            Vector3 near=point+Vector3.ProjectOnPlane(player.transform.position-point,Vector3.up).normalized*.32f; near.y=player.transform.position.y;
                            Assert.That(Free(near),Is.True,"El contacto cerca de los pies requiere un espacio real libre.");
                            Teleport(near); camera.transform.LookAt(point); yield return new WaitForSeconds(.25f);
                            Assert.That(polish.Motion.HasContact,Is.True); AssertHandlessFraming(number);
                            Assert.That(player.GetComponent<ToolGripPresentation>().MopStrokeScale,Is.LessThan(.5f));
                            capture.Image(Evidence+contract+"_"+height+"_3_Pies.png");
                        }
                        inputs.Release(mouse.leftButton); yield return new WaitForSeconds(.4f);
                    }
                }
            }
            TestContext.WriteLine(contract+": tres herramientas, frente/piso/pared y contacto a 1280x720 y 1920x1080 desde SinRastro, sin anatomía FPS ni segunda sombra.");
        }
        private void AssertHandlessFraming(int number)
        {
            Assert.That(Object.FindObjectsByType<FirstPersonHands>(FindObjectsInactive.Include),Is.Empty);
            var rig=player.GetComponent<ToolGripPresentation>();
            if(number==3)
            {
                Vector3 end=camera.WorldToViewportPoint(rig.MopNearEnd);
                Assert.That(end.x,Is.InRange(.75f,.82f)); Assert.That(end.y,Is.LessThan(0f)); Assert.That(end.z,Is.GreaterThan(camera.nearClipPlane));
                if(!polish.Motion.HasContact) Assert.That(camera.WorldToViewportPoint(rig.Mop.Head).y,Is.LessThan(.33f));
            }
            if(number==1)
            {
                Assert.That(rig.OpenBag,Is.Not.Null);
                Vector3 mouth=camera.WorldToViewportPoint(rig.OpenBag.transform.position);
                Assert.That(mouth.x,Is.InRange(.90f,1.10f)); Assert.That(mouth.y,Is.InRange(.20f,.32f));
                Assert.That(rig.OpenBag.GetComponentsInChildren<Collider>(),Is.Empty);
            }
        }
        private void ApproachWall()
        {
            Vector3 origin=camera.transform.position;
            for(int step=0;step<64;step++)
            {
                Vector3 direction=Quaternion.Euler(0f,step*360f/64f,0f)*Vector3.forward;
                if(!Physics.Raycast(origin,direction,out RaycastHit hit,20f) || Mathf.Abs(hit.normal.y)>.1f || hit.collider.bounds.size.y<2f) continue;
                Vector3 stand=hit.point+hit.normal*.65f; stand.y=player.transform.position.y;
                if(!Free(stand)) continue;
                Teleport(stand); camera.transform.rotation=Quaternion.LookRotation(-hit.normal); return;
            }
            Assert.Fail("No se encontró una pared accesible para verificar el encuadre.");
        }
        [UnityTest] public IEnumerator CaptureSeparateToolClipsWithNativeAudio()
        {
            if(contract!="contrato-02") yield break;
            foreach(int number in new[]{1,2,3})
            {
                yield return Select(number); yield return new WaitForSeconds(.4f);
                string name=number==1?"Bolsa":number==2?"Esponja":"Trapeador";
                string directory="C:/Proyectos/AquiNoPasoNada/Logs/Hito5CFps/Frames/"+name; Directory.CreateDirectory(directory);
                CleanableStain stain=number==1?null:mission.Stains.Items.First(item=>item.RequiredTool==tools.Selected.Kind);
                if(number==1) AimTrash(mission.Trash.Items.First(item=>item.CanInteract)); else AimStain(stain);
                Quaternion floor=camera.transform.rotation,front=Quaternion.LookRotation(Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up));
                var samples=new List<float>(); int channels=AudioSettings.speakerMode==AudioSpeakerMode.Mono?1:2,rate=AudioSettings.outputSampleRate;
                using(var capture=new FpsCapture(camera,720))
                {
                    Time.captureFramerate=30; Assert.That(AudioRenderer.Start(),Is.True);
                    try
                    {
                        for(int frame=0;frame<150;frame++)
                        {
                            if(frame==0) camera.transform.rotation=front;
                            if(frame==15) camera.transform.rotation=floor;
                            if(number==1 && frame==30) inputs.Press(keyboard.eKey);
                            if(number==1 && frame==31) inputs.Release(keyboard.eKey);
                            if(number!=1 && frame==30) inputs.Press(mouse.leftButton);
                            if(number!=1 && frame>=30 && frame<90 && frame%8==0) AimStain(stain,true);
                            if(frame==90 && number!=1) { mission.GetComponent<MissionPauseController>().Open(); inputs.Release(mouse.leftButton); }
                            if(frame==108 && number!=1) mission.GetComponent<MissionPauseController>().Resume();
                            if(frame==123 && number!=1) { AimStain(stain,true); inputs.Press(mouse.leftButton); }
                            if(frame==140) inputs.Release(mouse.leftButton);
                            yield return null;
                            capture.Image(Path.Combine(directory,frame.ToString("D4")+".png"));
                            int count=AudioRenderer.GetSampleCountForCaptureFrame();
                            using(var buffer=new NativeArray<float>(count*channels,Allocator.Temp)) { Assert.That(AudioRenderer.Render(buffer),Is.True); samples.AddRange(buffer.ToArray()); }
                            if(number!=1 && frame==115) { Assert.That(polish.Motion.HasContact,Is.False); Assert.That(feedback.LoopSource.isPlaying,Is.False); }
                        }
                    }
                    finally { AudioRenderer.Stop(); Time.captureFramerate=0; inputs.Release(mouse.leftButton); inputs.Release(keyboard.eKey); }
                }
                Assert.That(samples.Any(value=>Mathf.Abs(value)>.001f),Is.True);
                using(var writer=new BinaryWriter(File.Create(Evidence+name+".wav")))
                {
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); writer.Write(36+samples.Count*2); writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                    writer.Write(16); writer.Write((short)1); writer.Write((short)channels); writer.Write(rate); writer.Write(rate*channels*2); writer.Write((short)(channels*2)); writer.Write((short)16);
                    writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(samples.Count*2); foreach(float value in samples) writer.Write((short)(Mathf.Clamp(value,-1f,1f)*short.MaxValue));
                }
                TestContext.WriteLine(name+": 150 frames, 30fps, 1280x720, HUD y audio nativo "+rate+"Hz, "+channels+" canales.");
            }
        }
        private sealed class FpsCapture:System.IDisposable
        {
            private readonly Camera camera;
            private readonly RenderTexture target,prior;
            private readonly Texture2D image;
            private readonly Canvas[] canvases;
            private readonly RenderMode[] modes;
            private readonly float oldAspect;
            public FpsCapture(Camera view,int height)
            {
                camera=view; oldAspect=camera.aspect; prior=camera.targetTexture;
                target=new RenderTexture(height*16/9,height,24); target.Create(); camera.targetTexture=target; camera.aspect=16f/9f;
                image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
                canvases=Object.FindObjectsByType<Canvas>(); modes=canvases.Select(item=>item.renderMode).ToArray();
                foreach(Canvas canvas in canvases) { canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=.2f; }
            }
            public void Image(string path)
            {
                Transform hint=Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).FirstOrDefault(item=>item.name=="Cursor liberado");
                bool visible=hint!=null && hint.gameObject.activeSelf; if(hint!=null) hint.gameObject.SetActive(false);
                Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture active=RenderTexture.active; RenderTexture.active=target;
                image.ReadPixels(new Rect(0f,0f,target.width,target.height),0,0); image.Apply(); File.WriteAllBytes(path,image.EncodeToPNG()); RenderTexture.active=active;
                if(visible) hint.gameObject.SetActive(true);
            }
            public void Dispose()
            {
                for(int index=0;index<canvases.Length;index++) if(canvases[index]!=null) canvases[index].renderMode=modes[index];
                camera.targetTexture=prior; camera.aspect=oldAspect; target.Release(); Object.Destroy(target); Object.Destroy(image);
            }
        }
    }
}
#endif
