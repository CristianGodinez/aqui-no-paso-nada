#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    [TestFixture("contrato-01")]
    [TestFixture("contrato-02")]
    [TestFixture("contrato-03")]
    public sealed partial class Hito5CSensationTests
    {
        private const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/RecipientesYMesas/";
        private readonly string contract;
        private InputTestFixture inputs;
        private Keyboard keyboard;
        private Mouse mouse;
        private CampaignSession session;
        private MissionManager mission;
        private FirstPersonController player;
        private Camera camera;
        private ToolInventory tools;
        private ToolCleaningController cleaning;
        private MissionPolish polish;
        private CleaningFeedback feedback;
        private string folder;
        public Hito5CSensationTests(string id) { contract=id; }
        [UnitySetUp] public IEnumerator Setup()
        {
            inputs=new InputTestFixture(); inputs.Setup(); keyboard=InputSystem.AddDevice<Keyboard>(); mouse=InputSystem.AddDevice<Mouse>();
            folder=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests","Hito5C-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
            string path=Path.Combine(folder,"company.json");
            File.WriteAllText(path,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"],\"purchasedUpgrades\":[\"bolsa-reforzada\",\"bolsa-grande\",\"bolsa-industrial\"]}");
            CampaignSession.SavePathOverride=path; EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4A_SinRastro.unity",new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session=CampaignSession.Current; session.EnterApp(); Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null; yield return null;
            Bind(); Directory.CreateDirectory(Evidence);
        }
        private void Bind()
        {
            mission=Object.FindAnyObjectByType<MissionManager>(); player=mission.Activity.GetComponent<FirstPersonController>(); player.enabled=false;
            mission.Activity.SetCaptureState(new Captured()); camera=player.GetComponentInChildren<Camera>(); camera.aspect=16f/9f;
            tools=player.GetComponent<ToolInventory>(); cleaning=player.GetComponent<ToolCleaningController>(); polish=mission.GetComponent<MissionPolish>(); feedback=Object.FindAnyObjectByType<CleaningFeedback>();
            Assert.That(polish.Motion,Is.Not.Null); Assert.That(session.ActiveMission.IsReady,Is.True,session.ActiveMission.Error);
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1f; AudioListener.pause=false; AudioListener.volume=1f;
            if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject); CampaignSession.SavePathOverride=null;
            Scene old=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("Hito5CCleanup")); yield return SceneManager.UnloadSceneAsync(old); yield return null;
            Time.timeScale=1f; AudioListener.pause=false; inputs.TearDown();
            string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(folder).StartsWith(allowed,StringComparison.OrdinalIgnoreCase)) Directory.Delete(folder,true);
        }
        [UnityTest] public IEnumerator RealContactPauseToolsPickupPlacementAndPartialCheckpoint()
        {
            CleanableStain sponge=mission.Stains.Items.First(item=>item.RequiredTool==ToolKind.Sponge);
            yield return Select(2); yield return new WaitForSeconds(.45f);
            Vector3 idle=tools.ViewFor(ToolKind.Sponge).localPosition; AimStain(sponge);
            var before=sponge.CaptureCheckpoint(); Quaternion aim=camera.transform.rotation;
            inputs.Press(mouse.leftButton);
            for(int frame=0;frame<8 && sponge.Progress==0f;frame++) yield return null;
            Assert.That(sponge.Progress,Is.GreaterThan(0f).And.LessThan(1f)); Assert.That(polish.Motion.HasContact,Is.True);
            Assert.That(feedback.LoopSource.isPlaying,Is.True); Assert.That(tools.ViewFor(ToolKind.Sponge).localPosition,Is.Not.EqualTo(idle));
            Assert.That(Quaternion.Angle(camera.transform.rotation,aim),Is.LessThan(.001f));
            Vector3 contact=cleaning.ContactPoint; Assert.That(Vector3.Distance(feedback.transform.position,contact),Is.LessThan(.03f));
            AssertLocalMaskOnly(before,sponge.CaptureCheckpoint(),sponge,contact);
            Capture("01_Esponja");
            inputs.Release(mouse.leftButton); yield return new WaitForSeconds(.45f);
            Assert.That(polish.Motion.HasContact,Is.False); Assert.That(feedback.LoopSource.isPlaying,Is.False);
            Assert.That(Vector3.Distance(tools.ViewFor(ToolKind.Sponge).localPosition,idle),Is.LessThan(.01f));
            inputs.Press(mouse.leftButton); yield return new WaitForSeconds(.06f);
            camera.transform.rotation=Quaternion.LookRotation(Vector3.up,Vector3.forward); yield return new WaitForSeconds(.08f);
            Assert.That(polish.Motion.HasContact,Is.False); Assert.That(feedback.LoopSource.isPlaying,Is.False);
            camera.transform.rotation=aim; yield return new WaitForSeconds(.06f);
            Assert.That(feedback.LoopSource.isPlaying,Is.True);
            yield return Escape(); var pause=mission.GetComponent<MissionPauseController>(); Assert.That(pause.IsOpen,Is.True);
            Assert.That(feedback.LoopSource.isPlaying,Is.False); Assert.That(polish.Motion.HasContact,Is.False); Assert.That(polish.Motion.ContactWeight,Is.Zero);
            float pausedProgress=sponge.Progress; yield return new WaitForSecondsRealtime(.12f); Assert.That(sponge.Progress,Is.EqualTo(pausedProgress)); Capture("02_PausaSinAudio");
            inputs.Release(mouse.leftButton); yield return Escape(); yield return new WaitForSeconds(.09f);
            Assert.That(pause.IsOpen,Is.False); Assert.That(feedback.LoopSource.isPlaying,Is.False);
            AimStain(sponge,true); inputs.Press(mouse.leftButton); yield return new WaitForSeconds(.07f); Assert.That(feedback.LoopSource.isPlaying,Is.True);
            inputs.Release(mouse.leftButton); yield return null;
            AudioClip spongeClip=feedback.LoopSource.clip;
            yield return Select(3); CleanableStain mop=mission.Stains.Items.First(item=>item.RequiredTool==ToolKind.Mop); AimStain(mop);
            inputs.Press(mouse.leftButton); yield return new WaitForSeconds(.15f);
            Assert.That(polish.Motion.HasContact,Is.True); Assert.That(mop.Progress,Is.GreaterThan(0f)); Assert.That(feedback.LoopSource.clip,Is.Not.EqualTo(spongeClip));
            Vector3 head=player.GetComponent<ToolGripPresentation>().Mop.Head; Assert.That(Vector3.Distance(head,cleaning.ContactPoint),Is.LessThan(.4f)); Capture("03_Trapeador");
            inputs.Release(mouse.leftButton); yield return new WaitForSeconds(.4f);
            Assert.That(feedback.LoopSource.isPlaying,Is.False);
            yield return Select(1); TrashPickup trash=mission.Trash.Items.First(item=>item.CanInteract); AimTrash(trash);
            int count=mission.Trash.Collected,pulses=polish.Motion.PickupPulses;
            inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null;
            Assert.That(mission.Trash.Collected,Is.GreaterThan(count)); Assert.That(polish.Motion.PickupPulses,Is.EqualTo(pulses+1)); Assert.That(polish.Pickup.Confirmations,Is.EqualTo(1)); Capture("04_Recogida");
            var placement=Object.FindAnyObjectByType<FurniturePlacementFeedback>();
            CarryableFurniture chair=mission.Furniture.Items.First(item=>item.Stack==null); Assert.That(chair.Interact(),Is.True); ApproachDestination(chair); yield return null;
            inputs.Press(keyboard.eKey); yield return null; inputs.Release(keyboard.eKey); yield return null;
            Assert.That(chair.IsPlaced,Is.True); Assert.That(placement.Confirmations,Is.EqualTo(1));
            Assert.That(placement.Confirmation,Is.Not.EqualTo(Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas").furnitureImpact)); Capture("05_MuebleColocado");
            string id=sponge.Identifier,chairId=chair.Identifier; float[] density=sponge.CaptureCheckpoint().density; string signature=session.ActiveMission.World.Signature;
            Assert.That(session.SaveCurrentMission(),Is.True); Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
            Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null; yield return null; Bind();
            Assert.That(session.ActiveMission.World.Signature,Is.EqualTo(signature)); CollectionAssert.AreEqual(density,mission.Stains.Items.Single(item=>item.Identifier==id).CaptureCheckpoint().density);
            Assert.That(feedback.Confirmations,Is.Zero); Assert.That(polish.Pickup.Confirmations,Is.Zero); Assert.That(feedback.LoopSource.isPlaying,Is.False); Assert.That(polish.Motion.HasContact,Is.False);
            Assert.That(Object.FindAnyObjectByType<FurniturePlacementFeedback>().Confirmations,Is.Zero);
            Assert.That(mission.Furniture.Items.Single(item=>item.Identifier==chairId).IsPlaced,Is.True);
            Assert.That(session.Progress.Balance,Is.EqualTo(1000));
            TestContext.WriteLine(contract+": esponja/trapeador por contacto real, E, Esc durante frotado, máscara parcial exacta y mueble persistente; sin audio reactivado al cargar.");
        }
        [UnityTest] public IEnumerator CompletionDropImpactOptionsAndRestartDoNotReplayEffects()
        {
            var settings=Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas");
            Assert.That(session.Options.TrySave(new GameOptions{master=.7f,effects=.4f,music=.2f},player,out _),Is.True);
            Assert.That(feedback.LoopSource.volume,Is.EqualTo(.12f).Within(.001f)); Assert.That(feedback.ConfirmationSource.volume,Is.EqualTo(.14f).Within(.001f));
            Assert.That(polish.Pickup.Source.volume,Is.EqualTo(settings.pickupVolume*.4f).Within(.001f));
            CleanableStain stain=mission.Stains.Items.First(item=>item.RequiredTool==ToolKind.Sponge); tools.Select(ToolKind.Sponge); AimStain(stain);
            ToolDefinition tool=tools.Selected;
            for(int pass=0;pass<12 && !stain.IsCompleted;pass++) for(int y=0;y<=12 && !stain.IsCompleted;y++) for(int x=0;x<=12 && !stain.IsCompleted;x++) stain.TryClean(tool,new Vector2(x/12f,y/12f),.12f,tools.CleaningSpeedMultiplier,tools.CleaningRadiusMultiplier);
            Assert.That(stain.IsCompleted,Is.True); Assert.That(feedback.Confirmations,Is.EqualTo(1));
            cleaning.Tick(.02f,true); Assert.That(polish.Motion.HasContact,Is.False); Assert.That(feedback.LoopSource.isPlaying,Is.False); Capture("06_ManchaTerminada");
            tools.Select(ToolKind.TrashBag); CarryableFurniture chair=mission.Furniture.Items.First(item=>item.Stack==null); Assert.That(chair.Interact(),Is.True);
            var carrier=player.GetComponent<FurnitureCarryController>(); Assert.That(carrier.TryDropCurrent(),Is.True); yield return new WaitForSeconds(1.7f);
            var impact=chair.GetComponent<FurnitureImpactFeedback>(); Assert.That(impact.Impacts,Is.GreaterThan(0)); Assert.That(mission.Furniture.Placed,Is.Zero);
            Assert.That(Object.FindAnyObjectByType<FurniturePlacementFeedback>().Confirmations,Is.Zero); Capture("07_CaidaFisica");
            Assert.That(impact.Source.volume,Is.EqualTo(settings.impactVolume*.4f).Within(.001f));
            string finished=stain.Identifier,dropped=chair.Identifier;
            Assert.That(session.SaveCurrentMission(),Is.True); Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
            Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null; yield return null; Bind();
            Assert.That(mission.Stains.Items.Single(item=>item.Identifier==finished).IsCompleted,Is.True);
            Assert.That(feedback.Confirmations,Is.Zero); Assert.That(feedback.ConfirmationSource.isPlaying,Is.False); Assert.That(feedback.LoopSource.isPlaying,Is.False);
            yield return new WaitForSeconds(.2f);
            Assert.That(mission.Furniture.Items.Single(item=>item.Identifier==dropped).GetComponent<FurnitureImpactFeedback>().Impacts,Is.Zero);
            Assert.That(session.StartContract(contract,true),Is.True); yield return null; yield return null; yield return null; Bind();
            Assert.That(feedback.LoopSource.isPlaying,Is.False); Assert.That(feedback.Confirmations,Is.Zero); Assert.That(polish.Pickup.Confirmations,Is.Zero);
            Assert.That(mission.Stains.Cleaned,Is.Zero); Assert.That(mission.Furniture.Placed,Is.Zero);
            TestContext.WriteLine(contract+": final de mancha una vez, golpe físico sin colocación, canales de Opciones y reinicio sin repetir confirmaciones.");
        }
        private IEnumerator Select(int number)
        {
            var key=number==1?keyboard.digit1Key:number==2?keyboard.digit2Key:keyboard.digit3Key;
            inputs.Press(key); yield return null; inputs.Release(key); yield return null;
            Assert.That(tools.Selected.Kind,Is.EqualTo((ToolKind)(number-1)));
        }
        private IEnumerator Escape() { inputs.Press(keyboard.escapeKey); yield return null; inputs.Release(keyboard.escapeKey); yield return null; }
        private void AimStain(CleanableStain stain,bool preservePosition=false)
        {
            var data=stain.CaptureCheckpoint();
            Func<bool> valid=()=>
            {
                cleaning.Tick(0f,false); if(cleaning.FocusedStain!=stain || tools.Selected.Kind==stain.RequiredTool && !cleaning.CanCleanFocusedStain) return false;
                Vector3 delta=cleaning.ContactPoint-camera.transform.position;
                if(delta.sqrMagnitude>2.5f*2.5f) return false;
                if(!stain.GetComponent<Collider>().Raycast(new Ray(camera.transform.position,delta.normalized),out RaycastHit hit,2.55f)) return false;
                int x=Mathf.Clamp((int)(hit.textureCoord.x*data.resolution),0,data.resolution-1),y=Mathf.Clamp((int)(hit.textureCoord.y*data.resolution),0,data.resolution-1);
                return data.density[y*data.resolution+x]>.3f;
            };
            var samples=Enumerable.Range(0,7).SelectMany(x=>Enumerable.Range(0,7).Select(y=>new Vector2(.08f+x*.14f,.08f+y*.14f))).OrderBy(value=>(value-Vector2.one*.5f).sqrMagnitude);
            foreach(Vector2 uv in samples)
            {
                int index=Mathf.Clamp((int)(uv.y*data.resolution),0,data.resolution-1)*data.resolution+Mathf.Clamp((int)(uv.x*data.resolution),0,data.resolution-1); if(data.density[index]<=.3f) continue;
                Vector3 point=stain.transform.TransformPoint(new Vector3(uv.x-.5f,uv.y-.5f,0f));
                if(preservePosition) { camera.transform.LookAt(point); Physics.SyncTransforms(); if(valid()) return; }
                if(TryApproach(point,valid)) return;
            }
            Assert.Fail("No hay superficie sucia visible de "+stain.Identifier);
        }

        private void AimTrash(TrashPickup trash) { Vector3 point=trash.GetComponentsInChildren<Collider>().First(item=>item.enabled).bounds.center; Approach(point,()=>Physics.Raycast(camera.transform.position,camera.transform.forward,out RaycastHit hit,3.3f)&&hit.collider.GetComponentInParent<TrashPickup>()==trash); }
        private void Approach(Vector3 target,Func<bool> valid)
        {
            if(!TryApproach(target,valid)) Assert.Fail("No hay vista física accesible de "+target);
        }
        private bool TryApproach(Vector3 target,Func<bool> valid)
        {
            for(int ring=0;ring<8;ring++) for(int step=0;step<32;step++)
            {
                float angle=step*Mathf.PI/16f; Vector3 point=target+new Vector3(Mathf.Sin(angle),0f,Mathf.Cos(angle))*(.7f+ring*.25f);
                float floor=Physics.RaycastAll(point+Vector3.up*3f,Vector3.down,5f).Where(hit=>hit.normal.y>.9f && hit.point.y<=Mathf.Min(target.y+.05f,.55f) && hit.collider.GetComponentInParent<CleanableStain>()==null && hit.collider.GetComponentInParent<TrashPickup>()==null && !hit.collider.transform.IsChildOf(player.transform)).Select(hit=>hit.point.y).DefaultIfEmpty(float.NegativeInfinity).Max();
                if(float.IsNegativeInfinity(floor)) continue; point.y=floor+.035f;
                if(!Free(point)) continue; Teleport(point); camera.transform.LookAt(target); Physics.SyncTransforms(); if(valid()) return true;
            }
            return false;
        }
        private bool Free(Vector3 point)=>!Physics.OverlapCapsule(point+Vector3.up*.31f,point+Vector3.up*1.49f,.29f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).Any(item=>!item.transform.IsChildOf(player.transform));
        private void Teleport(Vector3 point) { var capsule=player.GetComponent<CharacterController>(); capsule.enabled=false; player.transform.position=point; capsule.enabled=true; Physics.SyncTransforms(); }
        private void ApproachDestination(CarryableFurniture chair)
        {
            Vector3 target=chair.Destination.position;
            for(int x=-8;x<=8;x++) for(int z=-8;z<=8;z++)
            {
                Vector3 point=target+new Vector3(x*.18f,0f,z*.18f); float distance=Vector3.Distance(point,target); if(distance<.8f || distance>1.5f) continue;
                float floor=Physics.RaycastAll(point+Vector3.up*2.5f,Vector3.down,4f).Where(hit=>hit.normal.y>.9f && hit.point.y<=target.y+.2f && hit.collider.GetComponentInParent<CarryableFurniture>()==null && hit.collider.GetComponentInParent<TrashPickup>()==null && !hit.collider.transform.IsChildOf(player.transform)).Select(hit=>hit.point.y).DefaultIfEmpty(float.NegativeInfinity).Max();
                if(float.IsNegativeInfinity(floor)) continue; point.y=floor+.035f; if(!Free(point)) continue;
                Teleport(point); camera.transform.LookAt(target+Vector3.up*(chair.PlacementSize.y*.5f+.025f)); if(player.GetComponent<FurnitureCarryController>().ReadyToPlace) return;
            }
            Assert.Fail("No hay destino libre para "+chair.Identifier);
        }
        private static void AssertLocalMaskOnly(StainCheckpoint before,StainCheckpoint after,CleanableStain stain,Vector3 contact)
        {
            Vector3 local=stain.transform.InverseTransformPoint(contact); int changed=0;
            for(int index=0;index<before.density.Length;index++)
            {
                if(before.density[index]==after.density[index]) continue; changed++;
                float u=(index%before.resolution+.5f)/before.resolution-.5f,v=(index/before.resolution+.5f)/before.resolution-.5f;
                float distance=Vector2.Distance(new Vector2(u*stain.transform.lossyScale.x,v*stain.transform.lossyScale.y),new Vector2(local.x*stain.transform.lossyScale.x,local.y*stain.transform.lossyScale.y));
                Assert.That(distance,Is.LessThan(.23f),"La animación no debe desplazar el pincel.");
            }
            Assert.That(changed,Is.GreaterThan(0));
        }
        private void Capture(string suffix)
        {
            var hint=Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).FirstOrDefault(item=>item.name=="Cursor liberado");
            bool hintVisible=hint!=null && hint.gameObject.activeSelf; if(hintVisible) hint.gameObject.SetActive(false);
            var target=new RenderTexture(1280,720,24); target.Create(); RenderTexture prior=camera.targetTexture,active=RenderTexture.active;
            camera.targetTexture=target; camera.aspect=16f/9f;
            var canvases=Object.FindObjectsByType<Canvas>(); var modes=canvases.Select(item=>item.renderMode).ToArray();
            for(int index=0;index<canvases.Length;index++) { canvases[index].renderMode=RenderMode.ScreenSpaceCamera; canvases[index].worldCamera=camera; canvases[index].planeDistance=.2f; }
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target;
            var image=new Texture2D(1280,720,TextureFormat.RGB24,false); image.ReadPixels(new Rect(0f,0f,1280,720),0,0); image.Apply(); File.WriteAllBytes(Evidence+contract+"_"+suffix+".png",image.EncodeToPNG()); Object.Destroy(image);
            for(int index=0;index<canvases.Length;index++) canvases[index].renderMode=modes[index]; camera.targetTexture=prior; RenderTexture.active=active; target.Release(); Object.Destroy(target);
            if(hintVisible) hint.gameObject.SetActive(true);
        }
        private sealed class Captured:IPlayerControlState { public bool IsCaptured=>true; }
    }
}
#endif
