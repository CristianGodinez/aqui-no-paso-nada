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
    public sealed class MissionPauseTests
    {
        private readonly string contract;
        private string directory;
        private InputTestFixture inputs;
        private Keyboard keyboard;
        private CampaignSession session;
        private MissionManager mission;
        private FirstPersonController player;
        private MissionPauseController pause;
        public MissionPauseTests(string id)=>contract=id;
        [UnitySetUp]
        public IEnumerator Setup()
        {
            Time.timeScale=1f; AudioListener.pause=false; MissionPauseController.ExitOverride=null;
            inputs=new InputTestFixture(); inputs.Setup(); keyboard=InputSystem.AddDevice<Keyboard>(); InputSystem.AddDevice<Mouse>();
            directory=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests",Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory);
            string file=Path.Combine(directory,"company.json");
            File.WriteAllText(file,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"]}");
            CampaignSession.SavePathOverride=file;
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4A_SinRastro.unity",new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session=CampaignSession.Current; session.EnterApp(); Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null;
            mission=Object.FindAnyObjectByType<MissionManager>(); player=Object.FindAnyObjectByType<FirstPersonController>(); player.enabled=false;
            player.GetComponent<PlayerActivityState>().SetCaptureState(new Captured()); pause=mission.GetComponent<MissionPauseController>(); Assert.That(session.ActiveMission.IsReady,Is.True);
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Time.timeScale=1f; AudioListener.pause=false; MissionPauseController.ExitOverride=null;
            if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject); CampaignSession.SavePathOverride=null;
            Scene active=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("PauseCleanup")); yield return SceneManager.UnloadSceneAsync(active); yield return null;
            Time.timeScale=1f; AudioListener.pause=false; inputs.TearDown();
            string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(directory).StartsWith(allowed,StringComparison.OrdinalIgnoreCase) && Directory.Exists(directory)) Directory.Delete(directory,true);
        }
        [UnityTest]
        public IEnumerator EscapeFreezesPhysicsToolsAndDetectorAndDoesNotDuplicateMenus()
        {
            FurnitureCarryController carry=player.GetComponent<FurnitureCarryController>(); CarryableFurniture chair=mission.Furniture.Items[0];
            Assert.That(chair.Interact(),Is.True); Assert.That(carry.TryDropCurrent(),Is.True); yield return null;
            ObjectiveHighlighter detector=mission.GetComponent<ObjectiveHighlighter>(); Assert.That(detector.TryHighlight(),Is.True);
            yield return Escape(); Assert.That(pause.IsOpen,Is.True); Assert.That(Time.timeScale,Is.Zero); Assert.That(AudioListener.pause,Is.True);
            Assert.That(Cursor.lockState,Is.EqualTo(CursorLockMode.None)); Assert.That(player.GetComponent<CursorCapture>().CaptureRequested,Is.False);
            Rigidbody body=chair.GetComponent<Rigidbody>(); Vector3 position=body.position; float cooldown=detector.CooldownRemaining;
            yield return new WaitForSecondsRealtime(.2f); Assert.That(body.position,Is.EqualTo(position)); Assert.That(detector.CooldownRemaining,Is.EqualTo(cooldown).Within(.0001f));
            Assert.That(mission.Trash.Items[0].Interact(),Is.False); Assert.That(player.GetComponent<PlayerActivityState>().CanUseTools,Is.False);
            CleanableStain stain=mission.Stains.Items[0]; ToolDefinition tool=ScriptableObject.CreateInstance<ToolDefinition>(); tool.Configure(stain.RequiredTool,"Pausa",1f,10f);
            Assert.That(stain.TryClean(tool,Vector2.one*.5f,100f),Is.False); Object.Destroy(tool);
            Assert.That(Object.FindObjectsByType<SinRastroApp>(FindObjectsInactive.Include,FindObjectsSortMode.None).Length,Is.EqualTo(1));
            yield return Escape(); Assert.That(pause.IsOpen,Is.False); Assert.That(Time.timeScale,Is.EqualTo(1f)); Assert.That(AudioListener.pause,Is.False);
            Assert.That(player.GetComponent<CursorCapture>().CaptureRequested,Is.True);
        }
        [UnityTest]
        public IEnumerator CarriedFurnitureSurvivesPauseAndRestartRequiresConfirmation()
        {
            CarryableFurniture chair=mission.Furniture.Items[0]; FurnitureCarryController carry=player.GetComponent<FurnitureCarryController>();
            Assert.That(chair.Interact(),Is.True); Vector3 local=chair.transform.localPosition; Vector3 scale=chair.transform.localScale;
            pause.Open(); yield return new WaitForSecondsRealtime(.15f); Assert.That(carry.Current,Is.EqualTo(chair)); Assert.That(chair.transform.localPosition,Is.EqualTo(local)); Assert.That(chair.transform.localScale,Is.EqualTo(scale));
            pause.Save(); yield return null; yield return null; Assert.That(pause.ApplicationView.View.Status.text,Does.Contain("Partida guardada"));
            Assert.That(session.Checkpoints.Load(contract).Data.player.carriedId,Is.EqualTo(chair.Identifier));
            pause.RequestRestart(); Assert.That(pause.ApplicationView.HasModal,Is.True);
            yield return Escape(); Assert.That(pause.IsOpen,Is.True); Assert.That(carry.Current,Is.EqualTo(chair));
            pause.ApplicationView.View.DialogCancel.onClick.Invoke(); pause.Resume(); yield return null;
            Assert.That(carry.Current,Is.EqualTo(chair)); Assert.That(chair.MarkerTransform.gameObject.activeSelf,Is.True);
        }
        [UnityTest]
        public IEnumerator ShopOnlyChargesAfterConfirmationAndAppliesTheUpgradeInPlace()
        {
            player.GetComponent<ToolInventory>().Select(ToolKind.Sponge); pause.Open(); SinRastroApp app=pause.ApplicationView; app.ShowPage(1);
            app.View.UpgradeButtons[0].onClick.Invoke(); Assert.That(app.HasModal,Is.True); Assert.That(session.Progress.Balance,Is.EqualTo(1000)); Assert.That(session.Progress.Owns("esponja-reforzada"),Is.False);
            app.View.DialogCancel.onClick.Invoke(); Assert.That(session.Progress.Balance,Is.EqualTo(1000));
            app.View.UpgradeButtons[0].onClick.Invoke(); app.View.DialogConfirm.onClick.Invoke();
            Assert.That(session.Progress.Balance,Is.EqualTo(750)); Assert.That(session.Progress.Owns("esponja-reforzada"),Is.True);
            app.View.DialogConfirm.onClick.Invoke(); Assert.That(session.Progress.Balance,Is.EqualTo(750));
            Assert.That(player.GetComponent<ToolInventory>().CleaningSpeedMultiplier,Is.EqualTo(3.5f)); Assert.That(player.GetComponent<ToolInventory>().SelectedDisplayName,Does.Contain("reforzada"));
            pause.Resume(); yield return null; Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(session.Catalog.Contract(contract).ScenePath)); Assert.That(mission.Trash.Collected,Is.Zero);
        }
        [UnityTest]
        public IEnumerator FailedSavePreventsSwitchAndQuitAndRetryPreservesCompany()
        {
            pause.Open(); Assert.That(session.SaveCurrentMission(),Is.True);
            string temporary=session.Checkpoints.PathFor(contract)+".tmp"; Directory.CreateDirectory(temporary);
            string scene=SceneManager.GetActiveScene().path; string other=contract=="contrato-01"?"contrato-02":"contrato-01";
            pause.ChangeContract(other,false); yield return null; yield return null; yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(scene)); Assert.That(session.ActiveContractId,Is.EqualTo(contract)); Assert.That(pause.IsOpen,Is.True);
            bool quit=false; MissionPauseController.ExitOverride=()=>quit=true;
            pause.SaveAndQuit(); yield return null; yield return null; yield return null;
            Assert.That(quit,Is.False); Assert.That(pause.ApplicationView.View.Status.text,Does.Contain("No se pudo guardar")); Assert.That(session.Progress.Balance,Is.EqualTo(1000));
            Directory.Delete(temporary); pause.SaveAndQuit(); yield return null; yield return null; yield return null;
            Assert.That(quit,Is.True); Assert.That(session.Checkpoints.Load(contract).HasProgress,Is.True);
        }
        [UnityTest]
        public IEnumerator OptionsPersistAndSavingHomeKeepsTheCheckpoint()
        {
            pause.Open(); SinRastroView view=pause.ApplicationView.View; view.Options.onClick.Invoke();
            view.Sensitivity.value=.18f; view.Master.value=.7f; view.Effects.value=.4f; view.Music.value=.6f; view.Fullscreen.isOn=false; view.ApplyOptions.onClick.Invoke();
            Assert.That(session.Options.Current.effects,Is.EqualTo(.4f)); Assert.That(player.Sensitivity,Is.EqualTo(.18f).Within(.0001f));
            Assert.That(new Saving.GameOptionsService(session.SaveFilePath).Current.music,Is.EqualTo(.6f));
            mission.Trash.Items[0].RestoreCollected(true); mission.Trash.Rebuild(); pause.SaveAndHome(); yield return null; yield return null; yield return null;
            Assert.That(SceneManager.GetActiveScene().path,Is.EqualTo(session.Catalog.HomeScene)); Assert.That(Time.timeScale,Is.EqualTo(1f));
            Assert.That(session.Checkpoints.Load(contract).Data.trash.Count,Is.EqualTo(1)); Assert.That(session.Progress.Balance,Is.EqualTo(1000));
        }
        private IEnumerator Escape() { inputs.Press(keyboard.escapeKey); yield return null; inputs.Release(keyboard.escapeKey); yield return null; }
        [UnityTest]
        public IEnumerator FutureCheckpointIsProtectedAndExplicitBackupRecoveryCanSaveAgain()
        {
            mission.Trash.Items[0].RestoreCollected(true); mission.Trash.Rebuild(); Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
            string path=session.Checkpoints.PathFor(contract); File.Copy(path,path+".bak",true);
            var future=session.Checkpoints.Load(contract).Data; future.version=99; Assert.That(Saving.AtomicDataFile.TryWrite(path,future,out _),Is.True);
            Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null; yield return null;
            mission=Object.FindAnyObjectByType<MissionManager>(); pause=mission.GetComponent<MissionPauseController>();
            Assert.That(session.ActiveMission.IsReady,Is.False); Assert.That(pause.IsOpen,Is.True); Assert.That(pause.ApplicationView.HasModal,Is.True);
            pause.ApplicationView.View.DialogConfirm.onClick.Invoke(); Assert.That(session.ActiveMission.IsReady,Is.True); Assert.That(mission.Trash.Collected,Is.EqualTo(1));
            Assert.That(session.SaveCurrentMission(),Is.True); Assert.That(session.Checkpoints.Load(contract).Data.version,Is.EqualTo(1));
            pause.Resume(); yield return null;
        }
        [UnityTest]
        public IEnumerator ConfirmedRestartResetsWorldButRetainsCompanyAndOldProfileCheckpoints()
        {
            mission.Trash.Items[0].RestoreCollected(true); mission.Trash.Rebuild(); Assert.That(session.SaveCurrentMission(),Is.True);
            string oldPath=session.Checkpoints.PathFor(contract); pause.RequestRestart(); pause.ApplicationView.View.DialogConfirm.onClick.Invoke(); yield return null; yield return null; yield return null;
            mission=Object.FindAnyObjectByType<MissionManager>(); Assert.That(mission.Trash.Collected,Is.Zero); Assert.That(session.Progress.Balance,Is.EqualTo(1000)); Assert.That(session.Progress.IsPaid("contrato-01"),Is.True);
            Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null; Assert.That(session.Progress.NewGame().Success,Is.True);
            Assert.That(File.Exists(oldPath),Is.True); Assert.That(session.Checkpoints.Load(contract).HasProgress,Is.False); Assert.That(session.Progress.Balance,Is.Zero);
        }
        [UnityTest]
        public IEnumerator FiveBranchesApplyImmediatelyAndCleaningRemainsLocalized()
        {
            var data=session.Progress.Snapshot; data.balance=10000;
            Assert.That(new Saving.JsonCampaignStore(session.SaveFilePath).TrySave(data,out _),Is.True);
            Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
            Object.Destroy(session.gameObject); yield return null;
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4A_SinRastro.unity",new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session=CampaignSession.Current; session.EnterApp(); Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null;
            mission=Object.FindAnyObjectByType<MissionManager>(); player=Object.FindAnyObjectByType<FirstPersonController>(); player.enabled=false; player.GetComponent<PlayerActivityState>().SetCaptureState(new Captured()); pause=mission.GetComponent<MissionPauseController>();
            foreach(var branch in System.Enum.GetValues(typeof(UpgradeBranch)).Cast<UpgradeBranch>())
                while(session.Progress.NextUpgrade(branch) is UpgradeDefinition next) Assert.That(session.Progress.Purchase(next.Identifier).Success,Is.True);
            Assert.That(player.GetComponent<PlayerInteractor>().TrashRange,Is.EqualTo(3.3f));
            Assert.That(player.GetComponent<TrashChainPickup>().Maximum,Is.EqualTo(3));
            Assert.That(player.GetComponent<FurnitureCarryController>().PlacementDistance,Is.EqualTo(3.5f));
            Assert.That(player.GetComponent<FurnitureCarryController>().AimScreenMargin,Is.EqualTo(.18f));
            ObjectiveHighlighter detector=mission.GetComponent<ObjectiveHighlighter>(); Assert.That(detector.Duration,Is.EqualTo(6f)); Assert.That(detector.ReuseSeconds,Is.EqualTo(6f)); Assert.That(detector.Distance,Is.EqualTo(100f));
            CleanableStain stain=mission.Stains.Items[0]; ToolInventory inventory=player.GetComponent<ToolInventory>(); inventory.Select(stain.RequiredTool);
            Assert.That(inventory.CleaningRadiusMultiplier,Is.EqualTo(stain.RequiredTool==ToolKind.Sponge?1.28f:1.25f));
            Assert.That(stain.TryClean(inventory.Selected,new Vector2(.3f,.3f),.1f,inventory.CleaningSpeedMultiplier,inventory.CleaningRadiusMultiplier),Is.True);
            Assert.That(stain.IsCompleted,Is.False); Assert.That(stain.Progress,Is.GreaterThan(0f).And.LessThan(.9f));
            pause.Open(); yield return null; Assert.That(pause.ApplicationView.View.UpgradeLevels.All(item=>item.text.Contains("Nivel 3 de 3")),Is.True);
        }
        [UnityTest]
        public IEnumerator TrashChainRespectsWallsGroupsAndMaximum()
        {
            Camera camera=player.GetComponentInChildren<Camera>(); camera.transform.position=new Vector3(100f,1f,100f); camera.transform.rotation=Quaternion.identity;
            var items=mission.Trash.Items.Take(3).ToArray();
            for(int index=0;index<3;index++)
            {
                foreach(Collider collider in items[index].GetComponentsInChildren<Collider>(true)) collider.enabled=false;
                items[index].transform.SetPositionAndRotation(new Vector3(100f+(index==1?.4f:index==2?-.4f:0f),1f,102f),Quaternion.identity); items[index].transform.localScale=Vector3.one;
                var synthetic=new UnityEditor.SerializedObject(items[index]); synthetic.FindProperty("interactionAnchor").objectReferenceValue=null; synthetic.ApplyModifiedPropertiesWithoutUndo();
                items[index].gameObject.AddComponent<BoxCollider>().size=Vector3.one*.15f;
            }
            Object.Destroy(player.GetComponent<TrashChainPickup>()); yield return null;
            var chain=player.gameObject.AddComponent<TrashChainPickup>(); var interactor=player.GetComponent<PlayerInteractor>(); interactor.TrashRange=3.3f;
            chain.Initialize(interactor,player.GetComponent<PlayerActivityState>(),player.GetComponent<ToolInventory>(),items); chain.SetUpgrade(3,1.2f);
            player.GetComponent<ToolInventory>().Select(ToolKind.TrashBag);
            var wall=new GameObject("Pared de prueba"); wall.transform.position=new Vector3(100.2f,1f,101f); wall.AddComponent<BoxCollider>().size=new Vector3(.15f,2f,.1f); Physics.SyncTransforms();
            int before=mission.Trash.Collected; Assert.That(interactor.TryInteract(),Is.True); Assert.That(mission.Trash.Collected-before,Is.EqualTo(2)); Assert.That(items[1].IsCollected,Is.False);
            Object.Destroy(wall); foreach(var item in items) item.RestoreCollected(false); mission.Trash.Rebuild(); yield return null; Physics.SyncTransforms();
            before=mission.Trash.Collected; chain.SetUpgrade(2,1.2f); Assert.That(interactor.TryInteract(),Is.True); Assert.That(mission.Trash.Collected-before,Is.EqualTo(2));
            foreach(var item in items) item.RestoreCollected(false); mission.Trash.Rebuild(); Physics.SyncTransforms();
            before=mission.Trash.Collected; chain.SetUpgrade(3,1.2f); Assert.That(interactor.TryInteract(),Is.True); Assert.That(mission.Trash.Collected-before,Is.EqualTo(3));
            Assert.That(Object.FindAnyObjectByType<BonusObjectives>().Collected,Is.Zero);
        }
        [UnityTest]
        public IEnumerator AutosaveUsesGameTimeAndBackgroundWriteAndRestoresAnotherContract()
        {
            var runtime=session.ActiveMission; runtime.AutosaveInterval=.2f; pause.Open();
            yield return new WaitForSecondsRealtime(.4f); Assert.That(session.Checkpoints.Load(contract).HasProgress,Is.False);
            pause.Resume(); mission.Trash.Items[0].RestoreCollected(true); mission.Trash.Rebuild();
            yield return new WaitForSeconds(.25f);
            double deadline=Time.realtimeSinceStartupAsDouble+10d; while((runtime.IsSaving || !session.Checkpoints.Load(contract).HasProgress) && Time.realtimeSinceStartupAsDouble<deadline) yield return null;
            Assert.That(session.Checkpoints.Load(contract).Data.trash.Count,Is.EqualTo(1)); TestContext.WriteLine($"{contract} captura {runtime.LastCaptureMilliseconds:0.###} ms, escritura {runtime.LastWriteMilliseconds:0.###} ms");
            string other=contract=="contrato-02"?"contrato-03":"contrato-02";
            pause.Open(); pause.ChangeContract(other,false); yield return null; yield return null; yield return null;
            mission=Object.FindAnyObjectByType<MissionManager>(); mission.Trash.Items[0].RestoreCollected(true); mission.Trash.Items[1].RestoreCollected(true); mission.Trash.Rebuild();
            Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null;
            mission=Object.FindAnyObjectByType<MissionManager>(); Assert.That(mission.Trash.Collected,Is.EqualTo(1)); Assert.That(session.Checkpoints.Load(other).Data.trash.Count,Is.EqualTo(2));
        }
        private sealed class Captured:IPlayerControlState { public bool IsCaptured=>true; }
    }
}
#endif
