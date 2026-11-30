#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed partial class ColoniaReviewTests
    {
        [Order(1)] [UnityTest] public IEnumerator ReviewColoniaArtHudAndPreviousCheckpoints()
        {
            var results=new List<string>();
            foreach(string contract in new[]{"contrato-02","contrato-01","contrato-03"})
            {
                string manifest=Work+contract+"_Before.json"; Assert.That(File.Exists(manifest),Is.True,"Falta la captura anterior real.");
                var before=JsonUtility.FromJson<Before>(File.ReadAllText(manifest)); string profile=CloneProfile(before.profile); yield return Enter(profile,contract);
                Assert.That(session.ActiveMission.World.Signature,Is.EqualTo(before.signature));
                Assert.That(mission.Trash.Total,Is.EqualTo(contract=="contrato-01"?16:contract=="contrato-02"?28:143));
                Assert.That(mission.Trash.Items.Single(item=>item.Identifier==before.collected).IsCollected,Is.True);
                Assert.That(mission.Stains.Items.Single(item=>item.Identifier==before.stain).CaptureCheckpoint().density,Is.EqualTo(before.mask));
                Assert.That(mission.Furniture.Items.Single(item=>item.Identifier==before.furniture).IsPlaced,Is.True);
                Assert.That(session.Progress.Balance,Is.EqualTo(1000)); Assert.That(session.Progress.Owns("esponja-reforzada"),Is.True);
                var bags=mission.Trash.Items.Where(item=>item.transform.Find("BolsaPapas_Visual")!=null).ToArray(); Assert.That(bags.Length,Is.EqualTo(3));
                Assert.That(bags.Select(item=>item.Identifier),Is.EquivalentTo(before.snacks));
                foreach(View view in before.views)
                {
                    Assert.That(Free(view.foot),Is.True,"El encuadre anterior debe seguir libre: "+view.name);
                    var capsule=player.GetComponent<CharacterController>(); capsule.enabled=false; player.transform.SetPositionAndRotation(view.foot,view.body); capsule.enabled=true;
                    camera.transform.SetPositionAndRotation(view.position,view.rotation); camera.fieldOfView=view.fov; Physics.SyncTransforms(); yield return null;
                    Assert.That(Vector3.Distance(camera.transform.position,view.position),Is.LessThan(.0001f)); Assert.That(Quaternion.Angle(camera.transform.rotation,view.rotation),Is.LessThan(.01f));
                    Capture(view.name+"_Despues.png",1080);
                }
                var notifications=mission.GetComponent<MissionNotifications>(); Time.timeScale=20f; yield return new WaitForSeconds(22f); Time.timeScale=1f; yield return null;
                Assert.That(notifications.CurrentMessage,Is.Empty);
                var hud=Object.FindAnyObjectByType<MissionHud>(); Assert.That(hud.IsCompact,Is.True); Assert.That(hud.transform.Find("Controles").gameObject.activeSelf,Is.False);
                foreach(int height in new[]{1080,720})
                {
                    SetGameViewSize(height); yield return null; yield return null; Assert.That(Screen.height,Is.EqualTo(height)); Assert.That(Screen.width,Is.EqualTo(height*16/9));
                    camera.transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up)); yield return null;
                    yield return new WaitForSeconds(1.7f);
                    Capture(contract+"_HUD_"+height+"_Reposo.png",height);
                    ScreenCapture.CaptureScreenshot(Evidence+contract+"_GameView_"+height+"_Reposo.png"); yield return null; yield return null;
                    inputs.Press(keyboard.tabKey); yield return null; inputs.Release(keyboard.tabKey); yield return null; Assert.That(hud.ObjectivesVisible,Is.True);
                    foreach(TMP_Text text in hud.GetComponentsInChildren<TMP_Text>().Where(item=>item.gameObject.activeInHierarchy && item.transform.IsChildOf(hud.transform.Find("Panel de objetivos"))))
                    {
                        text.ForceMeshUpdate(); Assert.That(text.preferredHeight,Is.LessThanOrEqualTo(text.rectTransform.rect.height+4f),text.name+" desborda el panel de objetivos.");
                    }
                    Capture(contract+"_HUD_"+height+"_Tab.png",height);
                    ScreenCapture.CaptureScreenshot(Evidence+contract+"_GameView_"+height+"_Tab.png"); yield return null; yield return null;
                    inputs.Press(keyboard.tabKey); yield return null; inputs.Release(keyboard.tabKey); yield return null;
                    inputs.Press(keyboard.digit2Key); yield return null; inputs.Release(keyboard.digit2Key); yield return null;
                    var stain=mission.Stains.Items.First(item=>item.RequiredTool==ToolKind.Sponge&&!item.IsCompleted); AimStain(stain); yield return null;
                    Assert.That(hud.transform.Find("Progreso de mancha").gameObject.activeSelf,Is.False); float progress=stain.Progress;
                    inputs.Press(mouse.leftButton); yield return new WaitForSeconds(.06f); Assert.That(stain.Progress,Is.GreaterThan(progress));
                    Assert.That(hud.transform.Find("Progreso de mancha").gameObject.activeSelf,Is.True); Capture(contract+"_HUD_"+height+"_Limpieza.png",height);
                    ScreenCapture.CaptureScreenshot(Evidence+contract+"_GameView_"+height+"_Limpieza.png"); yield return null; yield return null;
                    inputs.Release(mouse.leftButton); yield return null;
                    inputs.Press(keyboard.escapeKey); yield return null; inputs.Release(keyboard.escapeKey); yield return null; Assert.That(mission.Activity.IsPaused,Is.True);
                    var app=Object.FindAnyObjectByType<SinRastroApp>(); app.View.Help.onClick.Invoke(); yield return null; Assert.That(app.HasModal,Is.True);
                    Assert.That(app.View.HelpPanel.GetComponentInChildren<TMP_Text>().text,Does.Contain("Ayuda"));
                    Capture(contract+"_Ayuda_"+height+".png",height); app.View.CloseHelp.onClick.Invoke(); yield return null; Assert.That(app.HasModal,Is.False);
                    inputs.Press(keyboard.escapeKey); yield return null; inputs.Release(keyboard.escapeKey); yield return null; Assert.That(mission.Activity.IsPaused,Is.False);
                    Assert.That(player.GetComponent<ToolCleaningController>().IsCleaning,Is.False);
                }
                inputs.Press(keyboard.digit1Key); yield return null; inputs.Release(keyboard.digit1Key); yield return null;
                TrashPickup pending=bags.First(item=>!item.IsCollected); AimTrash(pending); yield return null;
                Capture(contract+"_BolsaPapas.png",1080);
                inputs.Press(keyboard.rKey); yield return null; inputs.Release(keyboard.rKey); yield return null;
                var highlighter=mission.GetComponent<ObjectiveHighlighter>(); Assert.That(highlighter.IsHighlighting,Is.True);
                Assert.That(highlighter.Targets.Single(item=>item.Objective.HighlightRoot==pending.transform).IsPending,Is.True);
                Capture(contract+"_BolsaResaltada.png",1080);
                foreach(TrashPickup bag in bags.Where(item=>!item.IsCollected))
                {
                    AimTrash(bag); yield return null; int count=mission.Trash.Collected;
                    inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null;
                    Assert.That(bag.IsCollected,Is.True); Assert.That(mission.Trash.Collected,Is.EqualTo(count+1)); Assert.That(bag.gameObject.activeSelf,Is.False);
                }
                CarryableFurniture chair=mission.Furniture.Items.Where(item=>!item.IsPlaced).OrderByDescending(item=>contract=="contrato-02"&&item.Stack!=null).First();
                Aim(chair.transform,chair.GetComponentsInChildren<Collider>().First(item=>item.enabled).bounds.center,hit=>hit.collider.GetComponentInParent<CarryableFurniture>()==chair); yield return null;
                inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null; Assert.That(player.GetComponent<FurnitureCarryController>().Current,Is.SameAs(chair));
                yield return PlaceWithE(chair); Assert.That(chair.IsPlaced,Is.True);
                string chairId=chair.Identifier;
                if(contract=="contrato-02")
                {
                    yield return new WaitForSeconds(3.5f);
                    var key=Object.FindAnyObjectByType<BonusObjectives>().Items.First(item=>item.DisplayName.IndexOf("Llaves",StringComparison.OrdinalIgnoreCase)>=0);
                    Aim(key.transform,key.GetComponentsInChildren<Collider>().First().bounds.center,hit=>hit.collider.GetComponentInParent<BonusPickup>()==key); yield return null; Capture("Quinta_LlavesAccesibles.png",1080);
                    inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null; Assert.That(key.IsCollected,Is.True);
                    SetFoot(new Vector3(8.1f,.035f,6.1f)); camera.transform.LookAt(new Vector3(9.5f,.88f,6.0f)); yield return null; Capture("Quinta_Lavadero.png",1080);
                    SetFoot(new Vector3(-8.1f,.035f,7.8f)); camera.transform.LookAt(new Vector3(-9.15f,.25f,7.6f)); yield return null; Capture("Quinta_CajaRefrescos.png",1080);
                    SetFoot(new Vector3(6.4f,.035f,-9.4f)); camera.transform.LookAt(GameObject.Find("Dirección visual de colonia/Modelos aportados/Vocho").transform.position+Vector3.up*.8f); yield return null; Capture("Quinta_VochoDesdePorton.png",1080);
                }
                if(contract=="contrato-01")
                {
                    yield return new WaitForSeconds(3.5f);
                    SetFoot(new Vector3(-2.3f,.035f,3.4f)); camera.transform.LookAt(new Vector3(-3.7f,1.05f,3.85f)); yield return null; Capture("Departamento_Ventilador.png",1080);
                    SetFoot(new Vector3(-1.2f,.035f,1.85f)); camera.transform.LookAt(new Vector3(-8.5f,2f,1.9f)); yield return null; Capture("Departamento_VentanaColonia.png",1080);
                }
                if(contract=="contrato-03")
                {
                    yield return new WaitForSeconds(3.5f);
                    SetFoot(new Vector3(5.8f,.035f,-10.2f)); camera.transform.LookAt(new Vector3(0f,1.5f,2f)); yield return null; Capture("Salon_RecepcionHaciaPista.png",1080);
                    File.WriteAllText(Work+"ReceptionView.json",JsonUtility.ToJson(new View{foot=player.transform.position,body=player.transform.rotation,position=camera.transform.position,rotation=camera.transform.rotation,fov=camera.fieldOfView}));
                    SetFoot(new Vector3(0f,.035f,-20f)); camera.transform.LookAt(new Vector3(0f,3.2f,-13.5f)); yield return null; Capture("Salon_LasBugambilias.png",1080);
                }
                Assert.That(session.SaveCurrentMission(),Is.True,session.LastError); Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null; Object.Destroy(session.gameObject); yield return null;
                yield return Enter(profile,contract); Assert.That(mission.Trash.Items.Where(item=>before.snacks.Contains(item.Identifier)).All(item=>item.IsCollected&&!item.gameObject.activeSelf),Is.True);
                Assert.That(mission.Furniture.Items.Single(item=>item.Identifier==chairId).IsPlaced,Is.True);
                results.Add(contract+": misma huella, máscaras previas, tres bolsas con IDs existentes, R, E, guardado, mueble y HUD 720/1080.");
                File.WriteAllLines(Evidence+"PlayReview.txt",results);
                Object.Destroy(session.gameObject); yield return null;
            }
        }
        private static string CloneProfile(string profile)
        {
            if(!File.Exists(profile)) Assert.Ignore("El perfil histórico temporal ya no existe; no se puede verificar esa migración con datos anteriores reales.");
            string destination=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests","ColoniaClone-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(destination); string source=Path.GetDirectoryName(profile);
            foreach(string path in Directory.GetFiles(source,"*",SearchOption.AllDirectories))
            {
                string target=Path.Combine(destination,Path.GetRelativePath(source,path)); Directory.CreateDirectory(Path.GetDirectoryName(target)); File.Copy(path,target);
            }
            return Path.Combine(destination,Path.GetFileName(profile));
        }
        private void AimTrash(TrashPickup item)
        {
            Transform visual=item.transform.Find("BolsaPapas_Visual"); Vector3 point=visual!=null?visual.GetComponentInChildren<Renderer>().bounds.center:item.GetComponentsInChildren<Collider>().First().bounds.center;
            Aim(item.transform,point,hit=>hit.collider.GetComponentInParent<TrashPickup>()==item);
        }
        private void AimStain(CleanableStain stain)
        {
            var data=stain.CaptureCheckpoint(); int index=Enumerable.Range(0,data.density.Length).OrderByDescending(value=>data.density[value]).First();
            Vector3 point=stain.transform.TransformPoint(new Vector3((index%data.resolution+.5f)/data.resolution-.5f,(index/data.resolution+.5f)/data.resolution-.5f,0f));
            Aim(stain.transform,point,hit=>hit.collider.GetComponentInParent<CleanableStain>()==stain);
        }
        private void Aim(Transform root,Vector3 target,Func<RaycastHit,bool> match)
        {
            for(int ring=0;ring<6;ring++) for(int angle=0;angle<32;angle++)
            {
                Vector3 point=new Vector3(target.x,root.position.y,target.z)+new Vector3(Mathf.Sin(angle*Mathf.PI/16f),0f,Mathf.Cos(angle*Mathf.PI/16f))*(.85f+ring*.18f);
                float[] floors=Physics.RaycastAll(point+Vector3.up*3f,Vector3.down,6f).Where(hit=>hit.normal.y>.9f&&hit.point.y<=Mathf.Min(root.position.y+.05f,.55f)&&hit.collider.GetComponentInParent<TrashPickup>()==null&&hit.collider.GetComponentInParent<CleanableStain>()==null&&!hit.collider.transform.IsChildOf(player.transform)).Select(hit=>hit.point.y).OrderBy(value=>value).ToArray();
                foreach(float floor in floors)
                {
                    point.y=floor+.035f; if(!Free(point)) continue; SetFoot(point); camera.transform.LookAt(target); Physics.SyncTransforms();
                    if(Physics.Raycast(camera.transform.position,camera.transform.forward,out RaycastHit hit,2.5f)&&match(hit)) return;
                }
            }
            Assert.Fail("No hay una aproximación física libre a "+root.name);
        }
        private IEnumerator PlaceWithE(CarryableFurniture chair)
        {
            Vector3 target=chair.Destination.position;
            for(int index=0;index<32;index++)
            {
                Vector3 point=target+new Vector3(Mathf.Sin(index*Mathf.PI/16f),0f,Mathf.Cos(index*Mathf.PI/16f))*1.2f; point.y=.035f; if(!Free(point)) continue;
                SetFoot(point); camera.transform.LookAt(target+Vector3.up*.45f); yield return null;
                if(!player.GetComponent<FurnitureCarryController>().ReadyToPlace) continue;
                inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null; yield break;
            }
            Assert.Fail("No hay una aproximación válida al destino de "+chair.name);
        }
    }
}
#endif
