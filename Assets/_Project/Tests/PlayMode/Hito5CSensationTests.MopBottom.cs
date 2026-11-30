#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using Unity.Collections;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class Hito5CSensationTests
    {
        [UnityTest] public IEnumerator EveryMopLevelEntersFromBottomWithFixedLengthAt1080p()
        {
            var measurements=new List<string>();
            for(int level=0;level<=3;level++)
            {
                if(level>0)
                {
                    Assert.That(session.Progress.Purchase(session.Progress.NextUpgrade(UpgradeBranch.Mop).Identifier).Success,Is.True);
                    Assert.That(session.StartContract(contract,true),Is.True); yield return null; yield return null; yield return null; Bind();
                }
                yield return Select(3); yield return new WaitForSeconds(.3f);
                Assert.That(session.Progress.UpgradeLevel(UpgradeBranch.Mop),Is.EqualTo(level));
                using(var capture=new FpsCapture(camera,1080))
                {
                    for(int scenario=0;scenario<3;scenario++)
                    {
                        CleanableStain stain=PrepareMopPose(scenario);
                        inputs.Press(mouse.leftButton);
                        for(int frame=0;frame<12;frame++) { stain=PrepareMopPose(scenario); yield return null; }
                        Assert.That(polish.Motion.HasContact,Is.True); Assert.That(stain.Progress,Is.GreaterThan(0f));
                        float distance=Vector3.Distance(camera.transform.position,cleaning.ContactPoint);
                        if(scenario==1) Assert.That(distance,Is.InRange(2.43f,2.50f));
                        float entry=AssertMopBottomEntry();
                        var rig=player.GetComponent<ToolGripPresentation>();
                        Assert.That(Mathf.Abs(rig.Mop.Head.y-cleaning.ContactPoint.y),Is.LessThan(.055f),"El cabezal permanece sobre el suelo real.");
                        Assert.That(Vector3.ProjectOnPlane(rig.Mop.Head-cleaning.ContactPoint,Vector3.up).magnitude,Is.LessThan(.12f));
                        capture.Image(Evidence+contract+"_Nivel"+level+"_Caso"+scenario+"_1080.png");
                        measurements.Add("{\"level\":"+level+",\"scenario\":"+scenario+",\"distance\":"+Invariant(distance)+",\"bottomEntry\":"+Invariant(entry)+",\"handleLength\":"+Invariant(rig.Mop.Shaft.lossyScale.y*2f)+"}");
                        inputs.Release(mouse.leftButton); yield return new WaitForSeconds(.35f);
                    }
                }
                if(contract=="contrato-02" && level==0) yield return CaptureBottomMopClip();
            }
            File.WriteAllText(Evidence+contract+"_Encuadre1080.json","["+string.Join(",",measurements)+"]");
        }
        private CleanableStain PrepareMopPose(int scenario,CleanableStain preferred=null,bool clearShaft=false,bool required=true)
        {
            foreach(CleanableStain stain in mission.Stains.Items.Where(item=>item.RequiredTool==ToolKind.Mop && !item.IsCompleted && (preferred==null || item==preferred)).OrderBy(item=>clearShaft?item.Progress:0f))
            {
                var data=stain.CaptureCheckpoint(); int center=data.resolution/2;
                int cell=Enumerable.Range(0,data.density.Length).Where(i=>data.density[i]>.3f).OrderBy(i=>Mathf.Abs(i%data.resolution-center)+Mathf.Abs(i/data.resolution-center)).DefaultIfEmpty(-1).First();
                if(cell<0) continue;
                Vector3 point=stain.transform.TransformPoint(new Vector3((cell%data.resolution+.5f)/data.resolution-.5f,(cell/data.resolution+.5f)/data.resolution-.5f,0f));
                if(scenario==2 && !Physics.OverlapCapsule(point+Vector3.up*.15f,point+Vector3.up, .85f).Any(item=>!item.transform.IsChildOf(player.transform) && item.bounds.max.y>point.y+.35f && item.bounds.max.y<point.y+2.2f && item.GetComponentInParent<TrashPickup>()==null && item.GetComponentInParent<CleanableStain>()==null)) continue;
                float height=camera.transform.position.y-player.transform.position.y+.035f;
                float radius=scenario==1?Mathf.Sqrt(2.48f*2.48f-height*height):scenario==0?.6f:.8f;
                for(int step=0;step<64;step++)
                {
                    float angle=step*Mathf.PI/32f;
                    Vector3 stand=point+new Vector3(Mathf.Sin(angle),0f,Mathf.Cos(angle))*radius; stand.y=player.transform.position.y;
                    if(!Free(stand)) continue; Teleport(stand); camera.transform.LookAt(point); Physics.SyncTransforms();
                    if(clearShaft)
                    {
                        Vector3 start=point+Vector3.up*.115f,delta=camera.ViewportToWorldPoint(new Vector3(.79f,0f,.5f))-start;
                        if(Physics.SphereCastAll(start,.018f,delta.normalized,delta.magnitude,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).Any(hit=>!hit.collider.transform.IsChildOf(player.transform) && hit.collider.GetComponentInParent<TrashPickup>()==null && hit.collider.GetComponentInParent<CleanableStain>()==null)) continue;
                    }
                    if(Physics.Raycast(camera.transform.position,camera.transform.forward,out RaycastHit hit,2.5f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<CleanableStain>()==stain) return stain;
                }
            }
            if(required) Assert.Fail("No existe contacto físico accesible para el caso "+scenario+" en "+contract); return null;
        }
        private float AssertMopBottomEntry()
        {
            var rig=player.GetComponent<ToolGripPresentation>(); var settings=Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas");
            Vector3 start=rig.Mop.Shaft.position-rig.Mop.Shaft.up*rig.Mop.Shaft.lossyScale.y;
            Vector3 a=camera.WorldToViewportPoint(start),b=camera.WorldToViewportPoint(rig.MopNearEnd);
            float x=Mathf.LerpUnclamped(a.x,b.x,a.y/(a.y-b.y));
            Assert.That(x,Is.InRange(.75f,.80f),"El primer cruce del mango debe ser por el borde inferior al 75–80 %.");
            Assert.That(b.y,Is.LessThan(0f)); Assert.That(b.x,Is.InRange(0f,1f));
            Assert.That(Vector3.Distance(start,rig.MopNearEnd),Is.LessThanOrEqualTo(settings.mopFirstPersonHandleLength+.002f),"El mango de longitud fija debe alcanzar el borde inferior.");
            Assert.That(rig.Mop.Shaft.lossyScale.y*2f,Is.EqualTo(settings.mopFirstPersonHandleLength).Within(.001f));
            Assert.That(rig.Mop.Shaft.lossyScale.x,Is.EqualTo(settings.mopHandleDiameter).Within(.0001f));
            Assert.That(rig.ShadowMop.Shaft.lossyScale.x,Is.EqualTo(settings.mopHandleDiameter).Within(.0001f));
            Assert.That(Object.FindObjectsByType<FirstPersonHands>(FindObjectsInactive.Include),Is.Empty);
            return x;
        }
        private IEnumerator CaptureBottomMopClip()
        {
            string directory="C:/Proyectos/AquiNoPasoNada/Logs/TrapeadorFisico/Frames"; Directory.CreateDirectory(directory);
            var samples=new List<float>(); int channels=AudioSettings.speakerMode==AudioSpeakerMode.Mono?1:2,rate=AudioSettings.outputSampleRate;
            using(var capture=new FpsCapture(camera,1080))
            {
                Time.captureFramerate=30; Assert.That(AudioRenderer.Start(),Is.True);
                try
                {
                    for(int scenario=0;scenario<3;scenario++)
                    {
                        CleanableStain stain=PrepareMopPose(scenario,null,true); Quaternion floor=camera.transform.rotation; bool finished=false;
                        Quaternion front=Quaternion.LookRotation(Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up));
                        for(int frame=0;frame<90;frame++)
                        {
                            if(frame==0) camera.transform.rotation=front;
                            if(frame==18) camera.transform.rotation=floor;
                            if(frame==24) inputs.Press(mouse.leftButton);
                            if(frame>=24 && frame%8==0 && !stain.IsCompleted && !finished)
                            {
                                Vector3 position=player.transform.position; Quaternion rotation=camera.transform.rotation;
                                if(PrepareMopPose(scenario,stain,true,false)==null) { Teleport(position); camera.transform.rotation=rotation; inputs.Release(mouse.leftButton); finished=true; }
                            }
                            yield return null;
                            if(frame>32 && polish.Motion.HasContact) AssertMopBottomEntry();
                            capture.Image(Path.Combine(directory,(scenario*90+frame).ToString("D4")+".png"));
                            int count=AudioRenderer.GetSampleCountForCaptureFrame();
                            using(var buffer=new NativeArray<float>(count*channels,Allocator.Temp)) { Assert.That(AudioRenderer.Render(buffer),Is.True); samples.AddRange(buffer.ToArray()); }
                        }
                        inputs.Release(mouse.leftButton); yield return null;
                    }
                }
                finally { AudioRenderer.Stop(); Time.captureFramerate=0; inputs.Release(mouse.leftButton); }
            }
            using(var writer=new BinaryWriter(File.Create(Evidence+"Trapeador1080.wav")))
            {
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); writer.Write(36+samples.Count*2); writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16); writer.Write((short)1); writer.Write((short)channels); writer.Write(rate); writer.Write(rate*channels*2); writer.Write((short)(channels*2)); writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(samples.Count*2); foreach(float value in samples) writer.Write((short)(Mathf.Clamp(value,-1f,1f)*short.MaxValue));
            }
            TestContext.WriteLine("Clip 1920x1080: 270 frames/30 fps, reposo/contacto/pasadas en mancha cercana, límite de alcance y junto a un mueble; audio nativo "+rate+"Hz.");
        }
        private static string Invariant(float value)=>value.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
#endif
