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
using AquiNoPasoNada.Tools;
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
    [TestFixture(1280,720)]
    [TestFixture(1920,1080)]
    public sealed class SinRastroDesignTests
    {
        private readonly int width,height;
        private InputTestFixture inputs;
        private Mouse mouse;
        private Keyboard keyboard;
        private CampaignSession session;
        private SinRastroApp app;
        private string directory,path;
        private const string Home="Assets/_Project/Scenes/Hito4A_SinRastro.unity";
        private string Evidence
        {
            get
            {
                DirectoryInfo project=Directory.GetParent(Application.dataPath);
                if(project.Name=="Hito4CVerification"&&project.Parent.Name=="Logs") project=project.Parent.Parent;
                return Path.Combine(project.FullName,"Documentation/Verification/BotellasIconos");
            }
        }
        public SinRastroDesignTests(int w,int h) { width=w; height=h; }
        [UnitySetUp] public IEnumerator Setup()
        {
            Time.timeScale=1f; AudioListener.pause=false; inputs=new InputTestFixture(); inputs.Setup();
            keyboard=InputSystem.AddDevice<Keyboard>(); mouse=InputSystem.AddDevice<Mouse>();
            SetGameViewSize(width,height); yield return null; yield return null;
            directory=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests","Hito5B-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(directory); path=Path.Combine(directory,"company.json");
            File.WriteAllText(path,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\"],\"rewardedContracts\":[\"contrato-01\"]}");
            CampaignSession.SavePathOverride=path;
            EditorSceneManager.LoadSceneInPlayMode(Home,new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session=CampaignSession.Current; app=Object.FindAnyObjectByType<SinRastroApp>();
            Assert.That(Screen.width,Is.EqualTo(width)); Assert.That(Screen.height,Is.EqualTo(height));
            yield return Click(app.View.Continue); yield return new WaitForSecondsRealtime(.15f);
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1f; AudioListener.pause=false;
            if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject); CampaignSession.SavePathOverride=null;
            Scene active=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("DesignCleanup")); yield return SceneManager.UnloadSceneAsync(active); yield return null;
            inputs.TearDown();
            string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(directory!=null && Path.GetFullPath(directory).StartsWith(allowed,StringComparison.OrdinalIgnoreCase)) Directory.Delete(directory,true);
        }
        [UnityTest] public IEnumerator HomeContractsShopAndPurchaseUseReadableRealData()
        {
            yield return Click(app.View.ContractSelectors[1]); Assert.That(app.View.ContractTitle.text,Is.EqualTo(session.Catalog.Contracts[1].Title));
            Assert.That(app.View.ContractReward.text,Does.Contain("850")); ValidateContracts(); Capture("Inicio_Contratos");
            Assert.That(app.View.ContractImage.texture,Is.Not.Null);
            yield return Click(app.View.ContractSelectors[2]); Assert.That(app.View.ContractState.text,Does.Contain("BLOQUEADO")); Assert.That(app.View.ContractButtons[2].interactable,Is.False);
            ValidateContracts(); Capture("Inicio_Bloqueado");
            yield return Click(app.View.Tabs[1]);
            foreach(var selector in app.View.UpgradeSelectors) { yield return Click(selector); ValidateComparison(); }
            Capture("Inicio_Tiendita_Detector"); yield return Click(app.View.UpgradeSelectors[3]); Capture("Inicio_Tiendita");
            Assert.That(app.View.UpgradeSelectors[3].GetComponent<Image>().color,Is.EqualTo(SinRastroStyle.Selected));
            Assert.That(app.View.UpgradeSelectors[3].GetComponent<SinRastroSurface>().Stroke,Is.EqualTo(SinRastroStyle.Green));
            Assert.That(app.View.Upgrades[3].text,Is.EqualTo("Guantes")); Assert.That(app.View.UpgradeSubtitle.text,Does.Contain("Manos de acero"));
            Assert.That(app.View.UpgradeSelectors.All(item=>item.GetComponentInChildren<SinRastroIcon>().GetComponent<CanvasRenderer>()!=null),Is.True);
            Assert.That(app.View.TabUnderlines[1].activeSelf,Is.True); Assert.That(app.View.Balance.color,Is.EqualTo(SinRastroStyle.Yellow));
            yield return Click(app.View.UpgradeSelectors[0]); Assert.That(app.View.UpgradeNextStats.text,Does.Contain("×1.75").And.Contain("×1.1"));
            yield return Click(app.View.UpgradeButtons[0]); Assert.That(app.HasModal,Is.True); Assert.That(session.Progress.Balance,Is.EqualTo(1000));
            AssertFits(app.View.DialogMessage); Capture("Inicio_ConfirmarCompra");
            yield return Click(app.View.DialogCancel); Assert.That(session.Progress.Balance,Is.EqualTo(1000));
            Assert.That(new JsonCampaignStore(path).Load(out _,out _,out _).balance,Is.EqualTo(1000));
            yield return Click(app.View.UpgradeButtons[0]); yield return Click(app.View.DialogConfirm);
            Assert.That(session.Progress.Balance,Is.EqualTo(750)); Assert.That(app.View.Balance.text,Does.Contain("750"));
            Assert.That(new JsonCampaignStore(path).Load(out _,out _,out _).balance,Is.EqualTo(750));
            Assert.That(app.View.UpgradeCurrentName.text,Is.EqualTo(session.Progress.CurrentUpgrade(UpgradeBranch.Sponge).Title));
            Assert.That(app.View.UpgradeCurrentStats.text,Does.Contain("×1.75"));
            yield return Click(app.View.Tabs[2]); Assert.That(app.View.Messages.text,Does.Contain("Doña Chayo")); Capture("Inicio_Mensajes");
            yield return Click(app.View.Tabs[3]); Assert.That(app.View.Company.text,Does.Contain("$750")); Capture("Inicio_Empresa");
            yield return Click(app.View.Options); Assert.That(app.View.OptionsPanel.activeSelf,Is.True);
            Assert.That(app.View.Fullscreen.GetComponent<Image>().color,Is.EqualTo(SinRastroStyle.Cream)); Capture("Inicio_Opciones");
        }
        [UnityTest] public IEnumerator InsufficientFundsRemainBrowsableAndCannotCharge()
        {
            var snapshot=session.Progress.Snapshot; snapshot.balance=0; Assert.That(new JsonCampaignStore(path).TrySave(snapshot,out _),Is.True);
            Object.Destroy(session.gameObject); yield return null;
            EditorSceneManager.LoadSceneInPlayMode(Home,new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            session=CampaignSession.Current; app=Object.FindAnyObjectByType<SinRastroApp>(); yield return Click(app.View.Continue);
            yield return Click(app.View.Tabs[1]); yield return Click(app.View.UpgradeSelectors[1]);
            Assert.That(app.View.UpgradeButtons[1].interactable,Is.False); Assert.That(app.View.UpgradeAvailability.text,Does.Contain("faltan $400"));
            ValidateComparison(); Capture("Inicio_SaldoInsuficiente");
            inputs.Set(mouse.position,RectTransformUtility.WorldToScreenPoint(null,app.View.UpgradeButtons[1].transform.position));
            inputs.Press(mouse.leftButton); yield return null; inputs.Release(mouse.leftButton); yield return null;
            Assert.That(app.HasModal,Is.False); Assert.That(session.Progress.Balance,Is.Zero);
            yield return Click(app.View.Tabs[0]); yield return Click(app.View.ContractSelectors[0]); yield return Click(app.View.ContractButtons[0]); yield return null;
            inputs.Press(keyboard.escapeKey); yield return null; inputs.Release(keyboard.escapeKey); yield return null; yield return new WaitForSecondsRealtime(.15f);
            var pause=Object.FindAnyObjectByType<MissionPauseController>(); Assert.That(pause.IsOpen,Is.True); app=pause.ApplicationView;
            yield return Click(app.View.Tabs[1]); yield return Click(app.View.UpgradeSelectors[1]);
            Assert.That(app.View.UpgradeButtons[1].interactable,Is.False); ValidateComparison(); Capture("Pausa_SaldoInsuficiente");
        }
        [UnityTest] public IEnumerator EscapeSharesDesignAndContractSwitchRestoresWorld()
        {
            yield return Click(app.View.ContractSelectors[0]); yield return Click(app.View.ContractButtons[0]); yield return null;
            var mission=Object.FindAnyObjectByType<MissionManager>(); var player=mission.Activity.GetComponent<FirstPersonController>(); player.enabled=false; mission.Activity.SetCaptureState(new Captured());
            player.GetComponentInChildren<Camera>().transform.LookAt(new Vector3(-2f,1f,1.8f));
            Assert.That(mission.Trash.Items[0].Interact(),Is.True); string collected=mission.Trash.Items[0].Identifier;
            var stain=mission.Stains.Items[0]; var tool=ScriptableObject.CreateInstance<ToolDefinition>(); tool.Configure(stain.RequiredTool,"Prueba UI",1f,.12f);
            stain.TryClean(tool,new Vector2(.24f,.71f),.2f); Object.Destroy(tool); float[] density=stain.CaptureCheckpoint().density;
            inputs.Press(keyboard.escapeKey); yield return null; inputs.Release(keyboard.escapeKey); yield return null; yield return new WaitForSecondsRealtime(.15f);
            var pause=mission.GetComponent<MissionPauseController>(); Assert.That(pause.IsOpen,Is.True); app=pause.ApplicationView;
            Canvas[] covered=Object.FindObjectsByType<Canvas>().Where(item=>item!=app.GetComponent<Canvas>()).ToArray(); Assert.That(covered.All(item=>!item.enabled),Is.True);
            Assert.That(app.View.Resume.gameObject.activeInHierarchy,Is.True); Assert.That(app.View.Resume.GetComponent<Image>().color,Is.EqualTo(SinRastroStyle.Cream));
            Assert.That(Time.timeScale,Is.Zero); yield return Click(app.View.Save); yield return null;
            yield return Click(app.View.MenuToggle); Capture("Pausa_Partida"); yield return Click(app.View.MenuToggle);
            Assert.That(app.View.ContractProgress.text,Does.Contain("basura 1/16")); ValidateContracts(); Capture("Pausa_Contratos");
            Assert.That(app.View.ContractSavedPercent.text,Is.EqualTo(mission.Progress.DisplayPercent+" %"));
            Assert.That(app.View.ContractReward.text,Does.Contain("REPETICIÓN · $0")); Assert.That(app.View.ContractExtras.text,Does.Contain("SIN PAGO"));
            yield return Click(app.View.ContractSelectors[2]); ValidateContracts(); Assert.That(app.View.ContractButtons[2].interactable,Is.False); Capture("Pausa_Bloqueado");
            yield return Click(app.View.Tabs[1]); yield return Click(app.View.UpgradeSelectors[3]); ValidateComparison(); Capture("Pausa_Tiendita");
            yield return Click(app.View.UpgradeButtons[3]); Capture("Pausa_ConfirmarCompra"); yield return Click(app.View.DialogCancel); Assert.That(session.Progress.Balance,Is.EqualTo(1000));
            yield return Click(app.View.UpgradeButtons[3]); yield return Click(app.View.DialogConfirm); Assert.That(session.Progress.Balance,Is.EqualTo(900));
            yield return Click(app.View.Tabs[0]); yield return Click(app.View.ContractSelectors[1]); yield return Click(app.View.ContractButtons[1]); yield return null; yield return null;
            Assert.That(session.ActiveContractId,Is.EqualTo("contrato-02")); Assert.That(session.Checkpoints.Load("contrato-01").Data.trash.Count,Is.EqualTo(1));
            mission=Object.FindAnyObjectByType<MissionManager>(); pause=mission.GetComponent<MissionPauseController>(); pause.Open(); yield return null; app=pause.ApplicationView;
            yield return Click(app.View.ContractSelectors[0]); yield return Click(app.View.ContractButtons[0]); yield return null; yield return null;
            mission=Object.FindAnyObjectByType<MissionManager>(); Assert.That(mission.Trash.Items.Single(item=>item.Identifier==collected).IsCollected,Is.True);
            Assert.That(mission.Trash.Collected,Is.EqualTo(1)); CollectionAssert.AreEqual(density,mission.Stains.Items[0].CaptureCheckpoint().density);
            Assert.That(session.Progress.Balance,Is.EqualTo(900)); Assert.That(session.Progress.UpgradeLevel(UpgradeBranch.Gloves),Is.EqualTo(1));
            Assert.That(Object.FindObjectsByType<Canvas>().Where(item=>item.name!="SinRastro · menú de misión").Any(item=>item.enabled),Is.True);
        }
        private void ValidateContracts()
        {
            foreach(TMP_Text label in app.View.Contracts.Concat(new[]{app.View.ContractReward,app.View.ContractExtras,app.View.ContractState,app.View.ContractDescription,app.View.ContractProgress}))
            { Assert.That(label.color,Is.EqualTo(SinRastroStyle.TextInk),label.name); AssertFits(label); }
            Assert.That(app.View.ContractTitle.color,Is.EqualTo(SinRastroStyle.Light)); Assert.That(app.View.ContractClient.color,Is.EqualTo(SinRastroStyle.Light)); AssertFits(app.View.ContractTitle);
            foreach(TMP_Text label in app.View.Contracts.Append(app.View.ContractTitle)) { label.ForceMeshUpdate(true); Assert.That(label.textInfo.lineCount,Is.LessThanOrEqualTo(2),label.name); }
        }
        private void ValidateComparison()
        {
            foreach(TMP_Text label in new[]{app.View.UpgradeCurrentName,app.View.UpgradeNextName,app.View.UpgradeCurrentStats,app.View.UpgradeNextStats,app.View.UpgradeAvailability})
            { Assert.That(label.color,Is.EqualTo(SinRastroStyle.TextInk),label.name); AssertFits(label); }
            Assert.That(app.View.UpgradeTitle.color,Is.EqualTo(SinRastroStyle.Light)); AssertFits(app.View.UpgradeTitle);
            Assert.That(app.View.UpgradeCurrentStats.text,Does.Not.Contain(" · ")); Assert.That(app.View.UpgradeNextStats.text,Does.Not.Contain(" · "));
        }
        private static void AssertFits(TMP_Text label)
        {
            label.ForceMeshUpdate(true); Vector2 preferred=label.GetPreferredValues(label.text,label.rectTransform.rect.width,Mathf.Infinity);
            Assert.That(preferred.y,Is.LessThanOrEqualTo(label.rectTransform.rect.height+2f),label.name+" desborda verticalmente: "+label.text);
        }
        private IEnumerator Click(Button button)
        {
            if(!button.gameObject.activeInHierarchy && button.transform.IsChildOf(app.View.SecondaryPanel.transform)) { yield return Click(app.View.MenuToggle); }
            Assert.That(button.isActiveAndEnabled&&button.interactable,Is.True,button.name);
            inputs.Set(mouse.position,RectTransformUtility.WorldToScreenPoint(null,button.transform.position)); yield return null;
            inputs.Press(mouse.leftButton); yield return null; inputs.Release(mouse.leftButton); yield return null; yield return null;
        }
        private void Capture(string name)
        {
            Directory.CreateDirectory(Evidence);
            Camera camera=Camera.main??Object.FindAnyObjectByType<Camera>(); var target=new RenderTexture(width,height,24); target.Create(); RenderTexture old=camera.targetTexture;
            Canvas[] canvases=Object.FindObjectsByType<Canvas>(); RenderMode[] modes=canvases.Select(canvas=>canvas.renderMode).ToArray(); Camera[] cameras=canvases.Select(canvas=>canvas.worldCamera).ToArray();
            camera.targetTexture=target;
            foreach(Canvas canvas in canvases) { canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=camera.nearClipPlane+.0001f; }
            Canvas.ForceUpdateCanvases(); Assert.That(app.GetComponent<Canvas>().scaleFactor,Is.EqualTo(width/1920f).Within(.005f)); camera.Render();
            RenderTexture previous=RenderTexture.active; RenderTexture.active=target; var texture=new Texture2D(width,height,TextureFormat.RGB24,false); texture.ReadPixels(new Rect(0,0,width,height),0,0); texture.Apply();
            File.WriteAllBytes(Path.Combine(Evidence,width+"x"+height+"_"+name+".png"),texture.EncodeToPNG()); Object.Destroy(texture); RenderTexture.active=previous;
            for(int index=0;index<canvases.Length;index++) { canvases[index].renderMode=modes[index]; canvases[index].worldCamera=cameras[index]; }
            camera.targetTexture=old; target.Release(); Object.Destroy(target);
            TestContext.WriteLine("Captura real "+width+"x"+height+": "+name);
        }
        private static void SetGameViewSize(int width,int height)
        {
            Assembly assembly=typeof(Editor).Assembly; const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
            Type sizesType=assembly.GetType("UnityEditor.GameViewSizes"),sizeType=assembly.GetType("UnityEditor.GameViewSize"),kind=assembly.GetType("UnityEditor.GameViewSizeType");
            object sizes=sizesType.BaseType.GetProperty("instance",flags).GetValue(null);
            Type groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType"); object group=sizesType.GetMethod("GetGroup",flags).Invoke(sizes,new[]{Enum.Parse(groupType,"Standalone")});
            int count=(int)group.GetType().GetMethod("GetTotalCount",flags).Invoke(group,null),selected=-1;
            for(int index=0;index<count;index++)
            {
                object size=group.GetType().GetMethod("GetGameViewSize",flags).Invoke(group,new object[]{index});
                if((int)sizeType.GetProperty("width",flags).GetValue(size)==width&&(int)sizeType.GetProperty("height",flags).GetValue(size)==height) { selected=index; break; }
            }
            if(selected<0)
            {
                object size=Activator.CreateInstance(sizeType,flags,null,new object[]{Enum.Parse(kind,"FixedResolution"),width,height,"Hito 5B "+width+"x"+height},null);
                group.GetType().GetMethod("AddCustomSize",flags).Invoke(group,new[]{size}); selected=count;
            }
            Type gameView=assembly.GetType("UnityEditor.GameView"); EditorWindow window=EditorWindow.GetWindow(gameView);
            gameView.GetProperty("selectedSizeIndex",flags).SetValue(window,selected); window.Repaint();
        }
        private sealed class Captured:IPlayerControlState { public bool IsCaptured=>true; }
    }
}
#endif
