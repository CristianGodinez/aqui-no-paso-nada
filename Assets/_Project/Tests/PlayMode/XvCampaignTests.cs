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
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed class XvCampaignTests
    {
        private const string Home="Assets/_Project/Scenes/Hito4A_SinRastro.unity";
        private const string Salon="Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity";
        private InputTestFixture inputs;
        private Mouse mouse;
        private CampaignSession session;
        private FirstPersonController player;
        private string directory;
        private string path;

        [UnitySetUp]
        public IEnumerator Setup()
        {
            inputs=new InputTestFixture(); inputs.Setup(); InputSystem.AddDevice<Keyboard>(); mouse=InputSystem.AddDevice<Mouse>();
            directory=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests",Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
            path=Path.Combine(directory,"campaign.json");
            File.WriteAllText(path,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"],\"purchasedUpgrades\":[\"esponja-reforzada\",\"trapeador-profesional\"]}");
            CampaignSession.SavePathOverride=path;
            EditorSceneManager.LoadSceneInPlayMode(Home,new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session=CampaignSession.Current; Assert.That(session.SaveFilePath,Is.EqualTo(path));
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject);
            CampaignSession.SavePathOverride=null;
            Scene active=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("XvTestCleanup"));
            yield return SceneManager.UnloadSceneAsync(active); yield return null; inputs.TearDown();
            string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(directory).StartsWith(allowed,StringComparison.OrdinalIgnoreCase)) Directory.Delete(directory,true);
        }

        [UnityTest]
        public IEnumerator FullContractUsesEveryTargetLocalizedBrushAndReturnsToCompletedCampaign()
        {
            yield return Enter();
            MissionManager mission=Object.FindAnyObjectByType<MissionManager>();
            MissionNotifications messages=Object.FindAnyObjectByType<MissionNotifications>();
            Assert.That(messages.CurrentMessage,Does.Contain("Marisol"));
            int completions=0; mission.Completed+=()=>completions++;
            foreach(BonusPickup extra in Object.FindObjectsByType<BonusPickup>())
            {
                Assert.That(extra.Prompt,Does.Contain("$100")); Approach(extra);
                Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(),Is.True,extra.name);
                Assert.That(extra.Interact(),Is.False);
            }
            Assert.That(mission.Progress.Fraction,Is.EqualTo(0d));
            foreach(TrashPickup trash in Object.FindObjectsByType<TrashPickup>())
            {
                Approach(trash); Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(),Is.True,trash.name);
            }
            Assert.That(Object.FindObjectsByType<Transform>().Any(item=>item.name=="Confeti de fiesta"),Is.False);
            Assert.That(mission.Progress.Fraction,Is.EqualTo(.4d).Within(.0001d));
            int moved=0;
            foreach(CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>().OrderBy(item=>item.Identifier))
            {
                Approach(chair); Assert.That(player.GetComponent<PlayerInteractor>().TryInteract(),Is.True,chair.Identifier);
                Assert.That(player.GetComponent<PlayerActivityState>().CanUseTools,Is.False);
                Place(chair); moved++;
                Assert.That(chair.IsPlaced,Is.True); Assert.That(chair.Interact(),Is.False);
                if(moved==44) Assert.That(messages.CurrentMessage,Does.Contain("mesa se niega"));
            }
            Assert.That(mission.Progress.Fraction,Is.EqualTo(.6d).Within(.0001d));
            foreach(CleanableStain stain in Object.FindObjectsByType<CleanableStain>())
                yield return Clean(stain);
            Assert.That(mission.IsCompleted,Is.True); Assert.That(completions,Is.EqualTo(1));
            Assert.That(mission.Progress.Fraction,Is.EqualTo(1d));
            Assert.That(Object.FindObjectsByType<CarryableFurniture>().All(item=>item.IsPlaced && Vector3.Dot(item.transform.up,Vector3.up)>.999f),Is.True);
            Assert.That(Object.FindObjectsByType<Transform>().Any(item=>item.name=="Caja vacía de proveedor" || item.name=="Bolsa de adornos desmontados" || item.name=="Vaso tumbado en mesa" || item.name=="Listón arrancado de pared" || item.name=="Plato de banquete" || item.name=="Copa de invitados"),Is.False);
            Assert.That(messages.CurrentMessage,Does.Contain("Impecable"));
            Assert.That(session.Progress.PendingAmount("contrato-03"),Is.EqualTo(2100));
            Assert.That(Text("Resumen del contrato").text,Does.Contain("143/143"));
            yield return Click("Cobrar contrato");
            Assert.That(session.Progress.Balance,Is.EqualTo(3100));
            Assert.That(session.Progress.Claim("contrato-03").Success,Is.False);
            yield return Click("Volver al inicio");
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(Home));
            Assert.That(Text("Datos de empresa").gameObject.activeInHierarchy,Is.True);
            Assert.That(Text("Datos de empresa").text,Does.Contain("3/3"));
            Assert.That(Text("Datos de empresa").text,Does.Contain("CAMPAÑA COMPLETADA"));
            Assert.That(Text("Datos de empresa").text,Does.Contain("Doña Chayo"));
            yield return ColdReload();
            Assert.That(session.Progress.Balance,Is.EqualTo(3100)); Assert.That(session.Progress.IsPaid("contrato-03"),Is.True);
            Assert.That(session.Progress.HasMessage("chayo-final"),Is.True);
            Assert.That(session.Progress.Snapshot.claimedBonuses.Count,Is.EqualTo(5));
            Assert.That(session.Progress.Owns("esponja-reforzada") && session.Progress.Owns("trapeador-profesional"),Is.True);
            Assert.That(session.Progress.Snapshot.version,Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator CancelAndRestartRestoreAllChairsMasksExtrasAndAllCounters()
        {
            yield return Enter();
            CarryableFurniture chair=Object.FindObjectsByType<CarryableFurniture>()[0];
            Vector3 origin=chair.transform.position; Vector3 scale=chair.transform.localScale;
            Approach(chair); Assert.That(chair.Interact(),Is.True);
            Assert.That(chair.transform.localScale.x,Is.EqualTo(.78f).Within(.0001f));
            player.GetComponent<FurnitureCarryController>().Cancel();
            Assert.That(chair.transform.position,Is.EqualTo(origin)); Assert.That(chair.transform.localScale,Is.EqualTo(scale));
            Assert.That(chair.GetComponent<Collider>().enabled,Is.True);
            Assert.That(chair.Interact(),Is.True); Place(chair);
            Object.FindObjectsByType<TrashPickup>()[0].Interact(); Object.FindObjectsByType<BonusPickup>()[0].Interact();
            CleanableStain stain=Object.FindObjectsByType<CleanableStain>()[0]; Approach(stain);
            player.GetComponent<ToolInventory>().Select(stain.RequiredTool); player.GetComponent<ToolCleaningController>().Tick(.08f,true);
            Object.FindAnyObjectByType<MissionSession>().Restart(); yield return null; yield return null; Prepare();
            Assert.That(Object.FindAnyObjectByType<TrashCounter>().Collected,Is.Zero);
            Assert.That(Object.FindAnyObjectByType<StainCounter>().Cleaned,Is.Zero);
            Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Placed,Is.Zero);
            Assert.That(Object.FindAnyObjectByType<FurnitureCounter>().Total,Is.EqualTo(88));
            Assert.That(Object.FindAnyObjectByType<BonusObjectives>().Collected,Is.Zero);
            Assert.That(Object.FindObjectsByType<CleanableStain>().All(item=>item.Progress==0f),Is.True);
            Assert.That(Object.FindObjectsByType<Transform>().Count(item=>item.name=="Confeti de fiesta"),Is.EqualTo(65));
            Assert.That(player.GetComponent<PlayerShadow>().Body,Is.Not.Null);
            Assert.That(session.Progress.Balance,Is.EqualTo(1000)); Assert.That(session.Progress.IsCompleted("contrato-03"),Is.False);
        }

        [UnityTest]
        public IEnumerator BaseRewardSurvivesReturnAndReloadAndReplayCannotAddAnyMoney()
        {
            yield return Enter(); FinishQuickly(); yield return null;
            Assert.That(session.Progress.PendingAmount("contrato-03"),Is.EqualTo(1600));
            Assert.That(Object.FindObjectsByType<BonusPickup>().All(item=>!item.CanInteract),Is.True);
            yield return Click("Volver al inicio"); yield return ColdReload(); yield return Click("Continuar partida");
            yield return Click("Acción contrato 3");
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(Home));
            Assert.That(session.Progress.Balance,Is.EqualTo(2600));
            yield return Click("Acción contrato 3"); Prepare();
            Assert.That(Object.FindObjectsByType<BonusPickup>().All(item=>item.Prompt.Contains("Sin pago")),Is.True);
            foreach(BonusPickup extra in Object.FindObjectsByType<BonusPickup>()) extra.Interact();
            FinishQuickly(); yield return null;
            Assert.That(session.Progress.PendingAmount("contrato-03"),Is.Zero);
            Assert.That(Button("Cobrar contrato").interactable,Is.False);
            Assert.That(session.Progress.Balance,Is.EqualTo(2600));
            Assert.That(session.Progress.Claim("contrato-03").Success,Is.False);
        }

        [UnityTest]
        public IEnumerator ApprovedFpsWalksFromParkingIntoTheHallAndClimbsStageRampWithoutJumping()
        {
            yield return Enter();
            player.enabled=true; player.Configure(player.CameraPivot,player.GetComponent<PlayerActivityState>());
            player.transform.rotation=Quaternion.identity;
            inputs.Press(Keyboard.current.wKey); yield return new WaitForSeconds(5.7f); inputs.Release(Keyboard.current.wKey);
            Assert.That(player.transform.position.z,Is.GreaterThan(-.5f),"El pasillo principal debe conectar acceso, recepción y pista.");
            Teleport(new Vector3(0f,.035f,5f));
            inputs.Press(Keyboard.current.wKey); yield return new WaitForSeconds(1.3f); inputs.Release(Keyboard.current.wKey);
            yield return new WaitForSeconds(.15f);
            Assert.That(player.transform.position.z,Is.GreaterThan(8.6f));
            Assert.That(player.transform.position.y,Is.InRange(.43f,.55f));
            Assert.That(player.GetComponent<CharacterController>().isGrounded,Is.True);
        }

        [UnityTest]
        public IEnumerator NineteenMasksReuseTexturesAndKeepPurchasedToolMultipliers()
        {
            yield return Enter();
            var tools=player.GetComponent<ToolInventory>(); tools.Select(ToolKind.Sponge);
            Assert.That(tools.CleaningSpeedMultiplier,Is.EqualTo(3.5f)); Assert.That(tools.CleaningRadiusMultiplier,Is.EqualTo(1.1f));
            tools.Select(ToolKind.Mop); Assert.That(tools.CleaningSpeedMultiplier,Is.EqualTo(2.5f)); Assert.That(tools.CleaningRadiusMultiplier,Is.EqualTo(1f));
            CleanableStain[] stains=Object.FindObjectsByType<CleanableStain>(); Texture2D[] masks=stains.Select(item=>item.RuntimeMask).ToArray();
            Assert.That(stains,Has.Length.EqualTo(19));
            long bytes=stains.Sum(item=>(long)item.RuntimeMask.width*item.RuntimeMask.height*4);
            Assert.That(bytes,Is.LessThanOrEqualTo(19L*128*128*4));
            double total=0d,maximum=0d; int samples=0;
            foreach(TrashPickup trash in Object.FindObjectsByType<TrashPickup>()) trash.Interact();
            foreach(BonusPickup extra in Object.FindObjectsByType<BonusPickup>()) extra.Interact();
            foreach(CleanableStain stain in stains)
            {
                Approach(stain); tools.Select(stain.RequiredTool);
                for(int frame=0;frame<20;frame++)
                {
                    player.GetComponentInChildren<Camera>().transform.LookAt(stain.transform.TransformPoint(new Vector3((frame%5-2)*.12f,(frame/5-1.5f)*.12f,0f)));
                    long start=System.Diagnostics.Stopwatch.GetTimestamp(); player.GetComponent<ToolCleaningController>().Tick(1f/60f,true);
                    double elapsed=(System.Diagnostics.Stopwatch.GetTimestamp()-start)*1000d/System.Diagnostics.Stopwatch.Frequency;
                    total+=elapsed; maximum=Math.Max(maximum,elapsed); samples++; yield return null;
                }
            }
            CollectionAssert.AreEqual(masks,stains.Select(item=>item.RuntimeMask));
            string report=JsonUtility.ToJson(new Metrics{samples=samples,maskCount=stains.Length,textureBytes=bytes,meanCpuMilliseconds=total/samples,maximumCpuMilliseconds=maximum},true);
            TestContext.Out.WriteLine(report);
            string output=Environment.GetEnvironmentVariable("AQUI_TEST_REPORT_DIR");
            if(!string.IsNullOrEmpty(output)) File.WriteAllText(Path.Combine(output,"Hito4CMasksPerformance.json"),report);
        }

        private IEnumerator Enter()
        {
            yield return Click("Continuar partida"); Assert.That(Button("Acción contrato 3").interactable,Is.True);
            yield return Click("Acción contrato 3"); Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(Salon)); Prepare();
        }

        private void Prepare()
        {
            player=Object.FindAnyObjectByType<FirstPersonController>(); player.enabled=false;
            player.GetComponent<PlayerActivityState>().SetCaptureState(new ActiveCapture());
        }

        private IEnumerator ColdReload()
        {
            Object.Destroy(session.gameObject); yield return null; CampaignSession.SavePathOverride=path;
            EditorSceneManager.LoadSceneInPlayMode(Home,new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session=CampaignSession.Current; Assert.That(session.SaveFilePath,Is.EqualTo(path));
        }

        private IEnumerator Click(string name)
        {
            SinRastroApp current=Object.FindAnyObjectByType<SinRastroApp>();
            if(current!=null && name.StartsWith("Acción contrato ")) { current.SelectContract(int.Parse(name.Substring("Acción contrato ".Length))-1); yield return null; }
            if(current!=null && name.StartsWith("Comprar mejora ")) { current.SelectUpgrade(int.Parse(name.Substring("Comprar mejora ".Length))-1); yield return null; }
            Button button=Button(name); Assert.That(button.isActiveAndEnabled && button.interactable,Is.True,name);
            ScrollRect scroll=button.GetComponentInParent<ScrollRect>();
            if(scroll!=null) { scroll.verticalNormalizedPosition=name.EndsWith("3")?0f:1f; Canvas.ForceUpdateCanvases(); yield return null; }
            inputs.Set(mouse.position,RectTransformUtility.WorldToScreenPoint(null,button.transform.position)); yield return null;
            inputs.Press(mouse.leftButton); yield return null; inputs.Release(mouse.leftButton); yield return null; yield return null;
            SinRastroApp app=Object.FindAnyObjectByType<SinRastroApp>();
            if(app!=null && app.HasModal && (name.StartsWith("Comprar mejora") || name.StartsWith("Acción contrato"))) yield return Click("Confirmar operación");
        }

        private static Button Button(string name)=>Object.FindObjectsByType<Button>(FindObjectsInactive.Include).Single(item=>item.name==name);
        private static TMP_Text Text(string name)=>Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include).Single(item=>item.name==name);

        private void Teleport(Vector3 point)
        {
            CharacterController character=player.GetComponent<CharacterController>(); character.enabled=false; player.transform.position=point; character.enabled=true; Physics.SyncTransforms();
        }

        private static float Floor(float x,float z)
        {
            return Physics.RaycastAll(new Vector3(x,2f,z),Vector3.down,3f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                .Where(hit=>hit.normal.y>.9f && (hit.collider.name=="Suelo principal 32 x 27" || hit.collider.name=="Base continua del recinto" || hit.collider.name=="Tarima principal" || hit.collider.name=="Escalón de escenario" || hit.collider.name=="Rampa de escenario"))
                .Select(hit=>hit.point.y).DefaultIfEmpty(float.NegativeInfinity).Max();
        }

        private bool Clear(Vector3 foot)=>Physics.OverlapCapsule(foot+Vector3.up*.3f,foot+Vector3.up*1.5f,.3f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).All(item=>item.transform.IsChildOf(player.transform));

        private void Approach(Component goal)
        {
            Vector3 target=goal.GetComponent<Collider>().bounds.center; float best=float.MaxValue; Vector3 chosen=Vector3.zero;
            for(int x=-11;x<=11;x++) for(int z=-11;z<=11;z++)
            {
                float px=target.x+x*.2f,pz=target.z+z*.2f; float floor=Floor(px,pz);
                if(float.IsNegativeInfinity(floor)) continue;
                Vector3 foot=new Vector3(px,floor+.035f,pz); Vector3 delta=target-(foot+Vector3.up*1.62f);
                if(delta.magnitude>2.25f || delta.sqrMagnitude>=best || !Clear(foot)) continue;
                if(!Physics.Raycast(foot+Vector3.up*1.62f,delta.normalized,out RaycastHit hit,2.25f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) || !hit.collider.transform.IsChildOf(goal.transform)) continue;
                chosen=foot; best=delta.sqrMagnitude;
            }
            Assert.That(best,Is.LessThan(float.MaxValue),"Sin aproximación: "+goal.name);
            Teleport(chosen); player.GetComponentInChildren<Camera>().transform.LookAt(target);
        }

        private void Place(CarryableFurniture chair)
        {
            for(int x=-5;x<=5;x++) for(int z=-5;z<=5;z++)
            {
                float px=chair.Destination.position.x+x*.18f,pz=chair.Destination.position.z+z*.18f; float floor=Floor(px,pz);
                if(float.IsNegativeInfinity(floor)) continue;
                Vector3 foot=new Vector3(px,floor+.035f,pz); float distance=Vector3.Distance(foot,chair.Destination.position);
                if(distance<.78f || distance>.98f || !Clear(foot)) continue;
                Teleport(foot); player.GetComponentInChildren<Camera>().transform.LookAt(chair.Destination.position+Vector3.up*(chair.PlacementSize.y*.5f+.025f));
                if(player.GetComponent<FurnitureCarryController>().TryPlaceCurrent()) return;
            }
            Vector3 center=chair.Destination.position+chair.Destination.rotation*Vector3.up*(chair.PlacementSize.y*.5f+.025f);
            string blockers=string.Join("; ",Physics.OverlapBox(center,chair.PlacementSize*.5f-Vector3.one*.025f,chair.Destination.rotation).Select(item=>item.name+" "+item.transform.position+" "+item.GetComponentInParent<CarryableFurniture>()?.Identifier));
            Camera camera=player.GetComponentInChildren<Camera>(); Vector3 sight=center-camera.transform.position;
            string hits=string.Join("; ",Physics.RaycastAll(camera.transform.position,sight.normalized,sight.magnitude,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).Select(item=>item.collider.name));
            Assert.Fail("No se pudo colocar "+chair.Identifier+" destino "+chair.Destination.position+" bloqueos: "+blockers+" visual: "+hits);
        }

        private IEnumerator Clean(CleanableStain stain)
        {
            Approach(stain); player.GetComponent<ToolInventory>().Select(stain.RequiredTool); yield return null;
            ToolCleaningController cleaner=player.GetComponent<ToolCleaningController>(); Camera camera=player.GetComponentInChildren<Camera>();
            cleaner.Tick(.06f,true); Assert.That(stain.IsCompleted,Is.False);
            for(int pass=0;pass<15 && !stain.IsCompleted;pass++)
            {
                for(int y=0;y<9;y++) for(int x=0;x<9;x++)
                {
                    camera.transform.LookAt(stain.transform.TransformPoint(new Vector3(-.45f+x*.1125f,-.45f+y*.1125f,0f)));
                    cleaner.Tick(.11f,true);
                }
                yield return null;
            }
            Assert.That(stain.IsCompleted,Is.True,"La superficie no se pudo recorrer: "+stain.Identifier);
        }

        private void FinishQuickly()
        {
            foreach(TrashPickup trash in Object.FindObjectsByType<TrashPickup>()) trash.Interact();
            foreach(CleanableStain stain in Object.FindObjectsByType<CleanableStain>())
            {
                ToolDefinition tool=ScriptableObject.CreateInstance<ToolDefinition>(); tool.Configure(stain.RequiredTool,"Preparación de repetición",1f,10f);
                stain.TryClean(tool,Vector2.one*.5f,100f); Object.Destroy(tool);
            }
            foreach(CarryableFurniture chair in Object.FindObjectsByType<CarryableFurniture>()) { Assert.That(chair.Interact(),Is.True); Place(chair); }
        }

        private sealed class ActiveCapture:IPlayerControlState { public bool IsCaptured=>true; }
        [Serializable]
        private sealed class Metrics { public int samples; public int maskCount; public long textureBytes; public double meanCpuMilliseconds; public double maximumCpuMilliseconds; }
    }
}
#endif
