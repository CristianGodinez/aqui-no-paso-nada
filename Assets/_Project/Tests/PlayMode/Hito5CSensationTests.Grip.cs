#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class Hito5CSensationTests
    {
        [UnityTest] public IEnumerator HandlessToolsKeepOffscreenHandleAndIndependentGrippedShadow()
        {
            ToolGripPresentation rig=player.GetComponent<ToolGripPresentation>();
            Assert.That(rig,Is.Not.Null); yield return Select(3); yield return new WaitForSeconds(.25f);
            var stain=mission.Stains.Items.First(item=>item.RequiredTool==ToolKind.Mop); AimStain(stain); inputs.Press(mouse.leftButton);
            for(int frame=0;frame<18;frame++)
            {
                if(frame%6==0) AimStain(stain,true); yield return null;
                Assert.That(Object.FindObjectsByType<FirstPersonHands>(),Is.Empty);
                Vector3 end=camera.WorldToViewportPoint(rig.MopNearEnd);
                Assert.That(end.x,Is.InRange(.75f,.82f),"El mango entra desde abajo, no desde el lateral.");
                Assert.That(end.y,Is.LessThan(0f));
                Assert.That(end.z,Is.GreaterThan(camera.nearClipPlane));
                Assert.That(rig.Mop.Shaft.lossyScale.y*2f,Is.EqualTo(Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas").mopFirstPersonHandleLength).Within(.001f));
                Transform body=player.GetComponent<PlayerShadow>().Body.transform;
                Assert.That(Vector3.Distance(body.Find("Mano izquierda").position,rig.ShadowMop.UpperGrip),Is.LessThan(.001f));
                Assert.That(Vector3.Distance(body.Find("Mano derecha").position,rig.ShadowMop.LowerGrip),Is.LessThan(.001f));
            }
            Assert.That(rig.Mop.GetComponentsInChildren<Renderer>().All(item=>item.shadowCastingMode==ShadowCastingMode.Off),Is.True);
            Assert.That(rig.ShadowMop.GetComponentsInChildren<Renderer>().All(item=>item.shadowCastingMode==ShadowCastingMode.ShadowsOnly),Is.True);
            foreach(ToolKind kind in new[]{ToolKind.TrashBag,ToolKind.Sponge,ToolKind.Mop}) Assert.That(tools.ViewFor(kind).GetComponentsInChildren<Renderer>(true).All(item=>item.shadowCastingMode==ShadowCastingMode.Off),Is.True);
            Assert.That(rig.Mop.GetComponentsInChildren<Collider>(),Is.Empty);
            Capture("11_TrapeadorSinManos"); yield return CaptureConnectedShadow("14_SombraTrapeando"); inputs.Release(mouse.leftButton); yield return new WaitForSeconds(.4f);
            Vector3 hand=player.GetComponent<PlayerShadow>().Body.transform.Find("Mano derecha").position;
            camera.transform.rotation=Quaternion.LookRotation(Vector3.up,Vector3.forward); yield return null;
            Assert.That(Vector3.Angle(player.GetComponent<PlayerShadow>().Body.transform.up,Vector3.up),Is.LessThan(.01f));
            Assert.That(Vector3.Distance(hand,player.GetComponent<PlayerShadow>().Body.transform.Find("Mano derecha").position),Is.LessThan(.015f));
            yield return Select(1); yield return null;
            Vector3 palm=player.GetComponent<PlayerShadow>().Body.transform.Find("Mano derecha").position;
            Bounds cap=rig.ShadowBag.GetComponentsInChildren<Renderer>().OrderByDescending(item=>item.bounds.max.y).First().bounds; cap.Expand(.006f);
            Assert.That(cap.Contains(palm),Is.True,"La boca de la bolsa debe estar dentro de la mano de la sombra.");
            Assert.That(rig.ShadowBag.GetComponentsInChildren<Renderer>().All(item=>item.shadowCastingMode==ShadowCastingMode.ShadowsOnly),Is.True);
            TestContext.WriteLine(contract+": sin manos FPS, extremo del mango fuera de cuadro, cuerpo de sombra conectado a los agarres, bolsa dentro de la mano y cero sombras de vistas FPS.");
        }
        private IEnumerator CaptureConnectedShadow(string suffix)
        {
            var rig=player.GetComponent<ToolGripPresentation>(); bool rigEnabled=rig.enabled; float scale=Time.timeScale;
            var frame=player.gameObject.AddComponent<ShadowCaptureFrame>(); frame.Rig=rig;
            while(!frame.Captured) yield return null;
            Transform body=player.GetComponent<PlayerShadow>().Body.transform;
            Light sun=Object.FindObjectsByType<Light>().First(item=>item.type==LightType.Directional);
            Vector3 direction=Vector3.ProjectOnPlane(sun.transform.forward,Vector3.up).normalized;
            Vector3 oldPosition=camera.transform.position; Quaternion oldRotation=camera.transform.rotation; int mask=camera.cullingMask;
            var canvases=Object.FindObjectsByType<Canvas>(); bool[] states=canvases.Select(item=>item.enabled).ToArray();
            foreach(Canvas canvas in canvases) canvas.enabled=false;
            var target=new RenderTexture(1280,720,24); target.Create(); RenderTexture oldTarget=camera.targetTexture,active=RenderTexture.active;
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false);
            Renderer[] casters=player.GetComponentsInChildren<Renderer>().Where(item=>item.enabled && item.shadowCastingMode==ShadowCastingMode.ShadowsOnly).ToArray();
            int[] layers=casters.Select(item=>item.gameObject.layer).ToArray();
            int lightMask=sun.cullingMask; bool occlusion=camera.useOcclusionCulling;
            rig.enabled=false; Time.timeScale=0f; sun.cullingMask|=(1<<28)|(1<<29); camera.useOcclusionCulling=false;
            var plane=new GameObject("Superficie aislada de verificación de sombra"); plane.layer=28; plane.transform.position=body.position-Vector3.up*.035f;
            var mesh=new Mesh(); mesh.vertices=new[]{new Vector3(-6f,0f,-6f),new Vector3(6f,0f,-6f),new Vector3(6f,0f,6f),new Vector3(-6f,0f,6f)}; mesh.triangles=new[]{0,2,1,0,3,2}; mesh.RecalculateNormals();
            plane.AddComponent<MeshFilter>().sharedMesh=mesh;
            var material=new Material(Shader.Find("Universal Render Pipeline/Lit")); material.color=new Color(.78f,.78f,.78f); plane.AddComponent<MeshRenderer>().sharedMaterial=material;
            foreach(Renderer caster in casters) caster.gameObject.layer=29;
            try
            {
                Vector3 center=body.position+direction*.8f;
                camera.transform.position=center+Vector3.up*3.8f+Vector3.Cross(Vector3.up,direction)*.8f; camera.transform.LookAt(center);
                camera.cullingMask=(1<<28)|(1<<29); camera.targetTexture=target;
                yield return null;
                camera.Render(); RenderTexture.active=target; image.ReadPixels(new Rect(0f,0f,1280,720),0,0); image.Apply(); Color32[] shadow=image.GetPixels32();
                File.WriteAllBytes(Evidence+contract+"_"+suffix+".png",image.EncodeToPNG());
                foreach(Renderer caster in casters) caster.enabled=false;
                yield return null;
                camera.Render(); RenderTexture.active=target; image.ReadPixels(new Rect(0f,0f,1280,720),0,0); image.Apply(); Color32[] floor=image.GetPixels32();
                var pending=new HashSet<int>();
                for(int index=0;index<shadow.Length;index++)
                    if(Mathf.Abs(shadow[index].r-floor[index].r)+Mathf.Abs(shadow[index].g-floor[index].g)+Mathf.Abs(shadow[index].b-floor[index].b)>=3) pending.Add(index);
                int total=pending.Count,largest=0; var queue=new Queue<int>();
                while(pending.Count>0)
                {
                    int start=pending.First(),count=0; pending.Remove(start); queue.Enqueue(start);
                    while(queue.Count>0)
                    {
                        int pixel=queue.Dequeue(); count++; int x=pixel%1280,y=pixel/1280;
                        for(int dy=-1;dy<=1;dy++) for(int dx=-1;dx<=1;dx++)
                        {
                            int nx=x+dx,ny=y+dy; if(nx<0 || nx>=1280 || ny<0 || ny>=720) continue;
                            int next=ny*1280+nx; if(pending.Remove(next)) queue.Enqueue(next);
                        }
                    }
                    largest=Mathf.Max(largest,count);
                }
                float ratio=total>0?largest/(float)total:0f;
                File.WriteAllText(Evidence+contract+"_"+suffix+".json","{\"pixelDeltaThreshold\":3,\"shadowPixels\":"+total+",\"connectedPixels\":"+largest+",\"connectedRatio\":"+ratio.ToString(System.Globalization.CultureInfo.InvariantCulture)+"}");
                Assert.That(total,Is.GreaterThan(100));
                Assert.That(total,Is.LessThan(shadow.Length/10),"El muestreo no debe confundir ruido del fondo con una sombra.");
                Assert.That(ratio,Is.GreaterThan(.97f),"La sombra del cuerpo y la herramienta debe formar una silueta continua.");
            }
            finally
            {
                for(int index=0;index<casters.Length;index++) if(casters[index]!=null) { casters[index].enabled=true; casters[index].gameObject.layer=layers[index]; }
                camera.transform.SetPositionAndRotation(oldPosition,oldRotation); camera.cullingMask=mask; camera.targetTexture=oldTarget; RenderTexture.active=active;
                camera.useOcclusionCulling=occlusion; sun.cullingMask=lightMask; Time.timeScale=scale; rig.enabled=rigEnabled;
                for(int index=0;index<canvases.Length;index++) canvases[index].enabled=states[index]; target.Release(); Object.Destroy(target); Object.Destroy(image); Object.Destroy(plane); Object.Destroy(mesh); Object.Destroy(material); Object.Destroy(frame);
            }
        }
    }
}
#endif
