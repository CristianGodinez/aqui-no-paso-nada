#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed class TitleScreenTests
    {
        private const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/TitleScreen/";
        private InputTestFixture input;
        private Mouse mouse;
        private Keyboard keyboard;
        private string directory,path;
        private TitleScreen title;
        private CampaignSession session;
        [UnitySetUp] public IEnumerator Setup()
        {
            Time.timeScale=1f; AudioListener.pause=false; MissionPauseController.ExitOverride=null;
            input=new InputTestFixture(); input.Setup(); mouse=InputSystem.AddDevice<Mouse>(); keyboard=InputSystem.AddDevice<Keyboard>();
            directory=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests","Title-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory); path=Path.Combine(directory,"company.json");
            Directory.CreateDirectory(Evidence); SetSize(1280,720); yield return null; yield return null;
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1f; AudioListener.pause=false; AudioListener.volume=1f; MissionPauseController.ExitOverride=null;
            if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject); CampaignSession.SavePathOverride=null;
            Scene old=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("TitleCleanup")); yield return SceneManager.UnloadSceneAsync(old); yield return null;
            input.TearDown(); string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(directory).StartsWith(allowed,StringComparison.OrdinalIgnoreCase)) Directory.Delete(directory,true);
        }
        private void Seed()=>File.WriteAllText(path,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"],\"purchasedUpgrades\":[\"esponja-reforzada\",\"trapeador-profesional\"]}");
        private IEnumerator Load()
        {
            CampaignSession.SavePathOverride=path; EditorSceneManager.LoadSceneInPlayMode(TitleScreen.ScenePath,new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null; yield return null;
            title=Object.FindAnyObjectByType<TitleScreen>(); session=CampaignSession.Current; Assert.That(title,Is.Not.Null); title.SkipIntro(); yield return null; yield return null;
        }
        private IEnumerator Click(Button button)
        {
            Canvas.ForceUpdateCanvases(); input.Set(mouse.position,(Vector2)button.transform.TransformPoint(((RectTransform)button.transform).rect.center)); yield return null; input.Press(mouse.leftButton); yield return null; input.Release(mouse.leftButton); yield return null;
        }
        private IEnumerator Escape()
        {
            input.Press(keyboard.escapeKey); yield return null; input.Release(keyboard.escapeKey); yield return null;
        }
        [UnityTest] public IEnumerator FreshInstallMouseOptionsAndPlay()
        {
            yield return Load(); Assert.That(title.ContinueButton.interactable,Is.False); Assert.That(File.Exists(path),Is.False); Assert.That(Cursor.visible,Is.True); Assert.That(Cursor.lockState,Is.EqualTo(CursorLockMode.None));
            Assert.That(Object.FindObjectsByType<MissionManager>().Length,Is.Zero); Assert.That(Object.FindObjectsByType<Collider>().Length,Is.Zero);
            yield return Click(title.OptionsButton); Assert.That(title.OptionsView.OptionsPanel.activeInHierarchy,Is.True); yield return Escape(); Assert.That(title.OptionsView.OptionsPanel.activeInHierarchy,Is.False);
            yield return Click(title.PlayButton); yield return new WaitForSecondsRealtime(.35f); yield return null;
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("Hito4A_SinRastro")); Assert.That(session.HasEnteredApp,Is.True); Assert.That(Object.FindAnyObjectByType<SinRastroApp>().View.StartPanel.activeSelf,Is.False);
            Assert.That(File.Exists(path),Is.False); Assert.That(Cursor.lockState,Is.EqualTo(CursorLockMode.None));
        }
        [UnityTest] public IEnumerator ExistingCompanyAndPaymentHistoryStayUnchanged()
        {
            Seed(); byte[] original=File.ReadAllBytes(path); yield return Load();
            Assert.That(session.Progress.Owns("esponja-reforzada"),Is.True); Assert.That(session.Progress.Owns("trapeador-profesional"),Is.True); Assert.That(session.Progress.IsPaid("contrato-01"),Is.True);
            title.PlayButton.onClick.Invoke(); yield return new WaitForSecondsRealtime(.35f); yield return null;
            Assert.That(session.Progress.Balance,Is.EqualTo(1000)); Assert.That(session.Progress.PendingAmount("contrato-01"),Is.Zero); CollectionAssert.AreEqual(original,File.ReadAllBytes(path));
        }
        private IEnumerator Checkpoint(string contract)
        {
            session.EnterApp(); Assert.That(session.StartContract(contract),Is.True); yield return null; yield return null; yield return null;
            var mission=Object.FindAnyObjectByType<MissionManager>(); Assert.That(session.ActiveMission.IsReady,Is.True,session.ActiveMission.Error);
            var player=Object.FindAnyObjectByType<FirstPersonController>(); player.enabled=false; player.GetComponent<PlayerActivityState>().SetCaptureState(new Captured());
            Assert.That(mission.Trash.Items[0].Interact(),Is.True); Assert.That(session.SaveCurrentMission(),Is.True,session.LastError);
            Assert.That(session.ReturnHome(),Is.True); yield return null; yield return null;
        }
        [UnityTest] public IEnumerator OneCheckpointContinuesDirectlyWithoutDuplicatePayments()
        {
            Seed(); yield return Load(); yield return Checkpoint("contrato-02");
            byte[] company=File.ReadAllBytes(path),checkpoint=File.ReadAllBytes(session.Checkpoints.PathFor("contrato-02"));
            yield return Load(); Assert.That(title.Continuation.Candidates,Is.EqualTo(new[]{"contrato-02"})); Assert.That(title.ContinueButton.interactable,Is.True);
            CollectionAssert.AreEqual(checkpoint,File.ReadAllBytes(session.Checkpoints.PathFor("contrato-02"))); Capture("Continuar_720.png");
            yield return Click(title.ContinueButton); yield return new WaitForSecondsRealtime(.35f); yield return null; yield return null;
            Assert.That(session.ActiveContractId,Is.EqualTo("contrato-02")); Assert.That(session.ActiveMission.IsReady,Is.True,session.ActiveMission.Error);
            Assert.That(Object.FindAnyObjectByType<MissionManager>().Trash.Collected,Is.EqualTo(1)); Assert.That(session.Progress.Balance,Is.EqualTo(1000)); Assert.That(session.Progress.Owns("esponja-reforzada"),Is.True); CollectionAssert.AreEqual(company,File.ReadAllBytes(path));
        }
        [UnityTest] public IEnumerator MultiplePendingMissionsLeadToSinRastroWithoutChoosingOrWriting()
        {
            Seed(); yield return Load(); yield return Checkpoint("contrato-01"); yield return Checkpoint("contrato-02");
            byte[] first=File.ReadAllBytes(session.Checkpoints.PathFor("contrato-01")),second=File.ReadAllBytes(session.Checkpoints.PathFor("contrato-02"));
            yield return Load(); Assert.That(title.Continuation.Candidates.Length,Is.EqualTo(2));
            yield return Click(title.ContinueButton); yield return new WaitForSecondsRealtime(.35f); yield return null;
            Assert.That(SceneManager.GetActiveScene().name,Is.EqualTo("Hito4A_SinRastro")); Assert.That(session.ActiveContractId,Is.Null);
            CollectionAssert.AreEqual(first,File.ReadAllBytes(session.Checkpoints.PathFor("contrato-01"))); CollectionAssert.AreEqual(second,File.ReadAllBytes(session.Checkpoints.PathFor("contrato-02")));
        }
        [UnityTest] public IEnumerator InvalidAndFutureCheckpointsAreNotOfferedOrRewritten()
        {
            Seed(); yield return Load(); yield return Checkpoint("contrato-01");
            MissionCheckpoint saved=session.Checkpoints.Load("contrato-01").Data; saved.signature="incompatible"; Assert.That(session.Checkpoints.TrySave(saved,out _),Is.True);
            byte[] original=File.ReadAllBytes(session.Checkpoints.PathFor("contrato-01")); yield return Load(); Assert.That(title.ContinueButton.interactable,Is.False); CollectionAssert.AreEqual(original,File.ReadAllBytes(session.Checkpoints.PathFor("contrato-01")));
            saved.version=999; Assert.That(AtomicDataFile.TryWrite(session.Checkpoints.PathFor("contrato-01"),saved,out _),Is.True); original=File.ReadAllBytes(session.Checkpoints.PathFor("contrato-01")); title.RefreshContinue(); Assert.That(title.ContinueButton.interactable,Is.False); CollectionAssert.AreEqual(original,File.ReadAllBytes(session.Checkpoints.PathFor("contrato-01")));
        }
        [UnityTest] public IEnumerator OptionsPersistAcrossNewSessionAndAudioHonorsBothChannels()
        {
            yield return Load(); yield return Click(title.OptionsButton); var view=title.OptionsView;
            view.Sensitivity.value=.23f; view.Master.value=.42f; view.Music.value=.31f; view.Effects.value=.57f; view.Fullscreen.isOn=false;
            yield return Click(view.ApplyOptions); Assert.That(AudioListener.volume,Is.EqualTo(.42f).Within(.001f));
            AudioSource ambience=Object.FindObjectsByType<AudioSource>().Single(item=>item.name.Contains("Ambiente de patio")); AudioSource effects=Object.FindObjectsByType<AudioSource>().Single(item=>item.name.Contains("Sonidos de navegación"));
            Assert.That(ambience.volume,Is.EqualTo(.45f*.31f).Within(.001f)); Assert.That(effects.volume,Is.EqualTo(.35f*.57f).Within(.001f));
            Object.Destroy(session.gameObject); yield return null; yield return Load(); title.OpenOptions();
            Assert.That(title.OptionsView.Sensitivity.value,Is.EqualTo(.23f).Within(.001f)); Assert.That(title.OptionsView.Master.value,Is.EqualTo(.42f).Within(.001f)); Assert.That(title.OptionsView.Music.value,Is.EqualTo(.31f).Within(.001f)); Assert.That(File.Exists(path),Is.False);
            title.CloseDialog(); int before=title.HoverSounds; for(int i=0;i<20;i++) title.PlayHover(); Assert.That(title.HoverSounds-before,Is.LessThanOrEqualTo(1));
        }
        [UnityTest] public IEnumerator ExitUsesSafeEditorHookAndRestoresCursor()
        {
            Seed(); yield return Load(); bool exited=false; MissionPauseController.ExitOverride=()=>exited=true;
            byte[] original=File.ReadAllBytes(path); yield return Click(title.ExitButton); yield return new WaitForSecondsRealtime(.35f);
            Assert.That(exited,Is.True); Assert.That(title.IsTransitioning,Is.False); Assert.That(Cursor.lockState,Is.EqualTo(CursorLockMode.None)); CollectionAssert.AreEqual(original,File.ReadAllBytes(path));
        }
        [UnityTest] public IEnumerator VisualsAndButtonBoundsAt7201080AndOtherAspects()
        {
            yield return Load();
            foreach(Vector2Int size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(1440,1080),new Vector2Int(2560,1080)})
            {
                SetSize(size.x,size.y); yield return null; yield return null; yield return null; Canvas.ForceUpdateCanvases();
                Assert.That(Screen.width,Is.EqualTo(size.x)); Assert.That(Screen.height,Is.EqualTo(size.y));
                foreach(Button button in new[]{title.PlayButton,title.ContinueButton,title.OptionsButton,title.ExitButton})
                {
                    var corners=new Vector3[4]; ((RectTransform)button.transform).GetWorldCorners(corners);
                    Assert.That(corners.All(point=>point.x>=0f && point.y>=0f && point.x<=size.x && point.y<=size.y),Is.True,button.name);
                }
                Capture("Titulo_"+size.x+"x"+size.y+".png"); ScreenCapture.CaptureScreenshot(Evidence+"GameView_"+size.x+"x"+size.y+".png"); yield return null; yield return null;
                title.OpenOptions(); yield return null; Capture("Opciones_"+size.x+"x"+size.y+".png"); title.CloseDialog();
            }
            SetSize(1920,1080); yield return null; yield return null;
            var timings=new System.Collections.Generic.List<float>(); for(int i=0;i<100;i++) { yield return null; timings.Add(Time.unscaledDeltaTime*1000f); }
            File.WriteAllText(Evidence+"EditorPerformance.txt","AMD Radeon(TM) Graphics; Unity batch Play Mode; 1920x1080\nMean frame ms: "+timings.Average()+"\nMedian frame ms: "+timings.OrderBy(item=>item).ElementAt(50)+"\nMax frame ms: "+timings.Max()+"\nNo equivale a un benchmark del ejecutable final.");
        }
        private static void Capture(string name)
        {
            Camera camera=Camera.main; var canvas=Object.FindObjectsByType<Canvas>().Single(item=>item.name=="Pantalla principal cinematográfica");
            var target=new RenderTexture(Screen.width,Screen.height,24); target.Create(); RenderTexture active=RenderTexture.active; camera.targetTexture=target;
            canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=.2f; Canvas.ForceUpdateCanvases();
            var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            try { camera.Render(); RenderTexture.active=target; texture.ReadPixels(new Rect(0,0,target.width,target.height),0,0); texture.Apply(); File.WriteAllBytes(Evidence+name,texture.EncodeToPNG()); }
            finally { canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.worldCamera=null; camera.targetTexture=null; RenderTexture.active=active; target.Release(); Object.Destroy(target); Object.Destroy(texture); Canvas.ForceUpdateCanvases(); }
        }
        private sealed class Captured:IPlayerControlState { public bool IsCaptured=>true; }
        private static void SetSize(int width,int height)
        {
            Assembly assembly=typeof(EditorWindow).Assembly; const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
            Type sizesType=assembly.GetType("UnityEditor.GameViewSizes"),sizeType=assembly.GetType("UnityEditor.GameViewSize"),kind=assembly.GetType("UnityEditor.GameViewSizeType");
            object sizes=sizesType.BaseType.GetProperty("instance",flags).GetValue(null); Type groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType"); object group=sizesType.GetMethod("GetGroup",flags).Invoke(sizes,new[]{Enum.Parse(groupType,"Standalone")});
            int count=(int)group.GetType().GetMethod("GetTotalCount",flags).Invoke(group,null),selected=-1;
            for(int i=0;i<count;i++) { object size=group.GetType().GetMethod("GetGameViewSize",flags).Invoke(group,new object[]{i}); if((int)sizeType.GetProperty("width",flags).GetValue(size)==width && (int)sizeType.GetProperty("height",flags).GetValue(size)==height) { selected=i; break; } }
            if(selected<0) { object size=Activator.CreateInstance(sizeType,flags,null,new object[]{Enum.Parse(kind,"FixedResolution"),width,height,"Título "+width+"x"+height},null); group.GetType().GetMethod("AddCustomSize",flags).Invoke(group,new[]{size}); selected=count; }
            Type gameView=assembly.GetType("UnityEditor.GameView"); EditorWindow window=EditorWindow.GetWindow(gameView); gameView.GetProperty("selectedSizeIndex",flags).SetValue(window,selected); window.Repaint();
        }
    }
}
#endif
