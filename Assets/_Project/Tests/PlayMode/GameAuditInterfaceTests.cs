#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed class GameAuditInterfaceTests
    {
        private const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/GameAudit/";
        private string folder;
        private InputTestFixture input;
        private Keyboard keyboard;
        [UnitySetUp] public IEnumerator Setup()
        {
            Time.timeScale=1f; AudioListener.pause=false; input=new InputTestFixture(); input.Setup(); keyboard=InputSystem.AddDevice<Keyboard>(); InputSystem.AddDevice<Mouse>();
            folder=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests","FinalAudit-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder); Directory.CreateDirectory(Evidence);
            CampaignSession.SavePathOverride=Path.Combine(folder,"company.json"); SetSize(1280,720);
            EditorSceneManager.LoadSceneInPlayMode(TitleScreen.ScenePath,new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
        }
        [UnityTest] public IEnumerator ANewCompanyCanReturnFromProfileManagementWithoutResettingOrSaving()
        {
            Object.FindAnyObjectByType<TitleScreen>().Play(); yield return new WaitForSecondsRealtime(.35f); yield return null;
            SinRastroApp app=Object.FindAnyObjectByType<SinRastroApp>(); var session=CampaignSession.Current;
            Assert.That(session.Progress.HasSave,Is.False); app.View.MenuToggle.onClick.Invoke(); app.View.Profile.onClick.Invoke(); yield return null;
            Assert.That(app.View.StartPanel.activeSelf,Is.True); Assert.That(app.View.Continue.interactable,Is.True,"Falta una forma directa de volver sin crear otra empresa.");
            app.View.Continue.onClick.Invoke(); yield return null; Assert.That(app.View.StartPanel.activeSelf,Is.False); Assert.That(File.Exists(session.SaveFilePath),Is.False);
            app.View.Profile.onClick.Invoke(); app.View.NewGame.onClick.Invoke(); yield return null;
            Assert.That(app.View.ResetPanel.activeSelf,Is.True,"Administrar partida debe pedir confirmación antes de abandonar checkpoints de la primera misión.");
            Assert.That(File.Exists(session.SaveFilePath),Is.False);
        }
        [UnityTest] public IEnumerator EscapeClosesHelpAtHomeAndInPauseWithoutResumingThroughTheDialog()
        {
            Object.FindAnyObjectByType<TitleScreen>().Play(); yield return new WaitForSecondsRealtime(.35f); yield return null;
            var problems=new List<string>(); SinRastroApp app=Object.FindAnyObjectByType<SinRastroApp>(); app.View.Help.onClick.Invoke(); yield return null;
            yield return Escape(); if(app.View.HelpPanel.activeSelf) problems.Add("Escape no cierra Ayuda en SinRastro."); app.CancelConfirmation();
            Assert.That(CampaignSession.Current.StartContract("contrato-01"),Is.True); yield return null; yield return null; yield return null;
            var pause=Object.FindAnyObjectByType<MissionManager>().GetComponent<MissionPauseController>(); pause.Open(); pause.ApplicationView.View.Help.onClick.Invoke(); yield return null;
            yield return Escape(); if(pause.ApplicationView.View.HelpPanel.activeSelf) problems.Add("Escape no cierra Ayuda durante la pausa.");
            if(!pause.IsOpen || Time.timeScale!=0f) problems.Add("La ayuda debe cerrarse antes de reanudar la misión.");
            if(!pause.ApplicationView.HasModal) {yield return Escape(); if(pause.IsOpen || Time.timeScale!=1f) problems.Add("Un segundo Escape debe reanudar normalmente.");}
            Assert.That(problems,Is.Empty,string.Join("\n",problems));
        }
        private IEnumerator Escape() {input.Press(keyboard.escapeKey); yield return null; input.Release(keyboard.escapeKey); yield return null;}
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1f; AudioListener.pause=false; AudioListener.volume=1f;
            if(CampaignSession.Current!=null) Object.Destroy(CampaignSession.Current.gameObject); CampaignSession.SavePathOverride=null;
            Scene old=SceneManager.GetActiveScene(); SceneManager.SetActiveScene(SceneManager.CreateScene("FinalAuditCleanup")); yield return SceneManager.UnloadSceneAsync(old); yield return null; input.TearDown();
            string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(folder).StartsWith(allowed,StringComparison.OrdinalIgnoreCase)) Directory.Delete(folder,true);
        }
        [UnityTest] public IEnumerator HomeAndPauseKeepTheirEntireInterfaceInsideEverySupportedAspect()
        {
            var title=Object.FindAnyObjectByType<TitleScreen>(); title.Play(); yield return new WaitForSecondsRealtime(.35f); yield return null;
            var problems=new List<string>();
            foreach(Vector2Int size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(1440,1080),new Vector2Int(2560,1080)})
            {
                SetSize(size.x,size.y); yield return null; yield return null;
                SinRastroApp app=Object.FindAnyObjectByType<SinRastroApp>(); CheckBody(app,"Inicio "+size,problems); Capture("Inicio_"+size.x+"x"+size.y+".png");
            }
            Assert.That(CampaignSession.Current.StartContract("contrato-01"),Is.True); yield return null; yield return null; yield return null;
            var pause=Object.FindAnyObjectByType<MissionManager>().GetComponent<MissionPauseController>(); pause.Open(); yield return null;
            foreach(Vector2Int size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080),new Vector2Int(1440,1080),new Vector2Int(2560,1080)})
            {
                SetSize(size.x,size.y); yield return null; yield return null;
                CheckBody(pause.ApplicationView,"Pausa "+size,problems); Capture("Pausa_"+size.x+"x"+size.y+".png");
            }
            File.WriteAllLines(Evidence+"InterfaceBounds.txt",problems.Count==0?new[]{"PASS: SinRastro y pausa caben completos en 720p, 1080p, 4:3 y ultrapanorámico."}:problems);
            Assert.That(problems,Is.Empty,string.Join("\n",problems));
        }
        [UnityTest] public IEnumerator CurrentMissionEntrancesToolsObjectivesAndHelpRenderAtBothResolutions()
        {
            string path=CampaignSession.Current.SaveFilePath; Object.Destroy(CampaignSession.Current.gameObject); yield return null;
            File.WriteAllText(path,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"]}");
            EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/Hito4A_SinRastro.unity",new LoadSceneParameters(LoadSceneMode.Single)); yield return null; yield return null;
            CampaignSession session=CampaignSession.Current; session.EnterApp();
            foreach(string contract in new[]{"contrato-01","contrato-02","contrato-03"})
            {
                Assert.That(session.StartContract(contract),Is.True,session.LastError); yield return null; yield return null; yield return null;
                var mission=Object.FindAnyObjectByType<MissionManager>(); Assert.That(session.ActiveMission.IsReady,Is.True,session.ActiveMission.Error);
                CapturePreview(int.Parse(contract.Substring(contract.Length-2)));
                foreach(Renderer renderer in Object.FindObjectsByType<Renderer>().Where(item=>item.enabled))
                foreach(Material material in renderer.sharedMaterials) Assert.That(material!=null && material.shader!=null && material.shader.name!="Hidden/InternalErrorShader",Is.True,renderer.name);
                foreach(Vector2Int size in new[]{new Vector2Int(1280,720),new Vector2Int(1920,1080)})
                {
                    SetSize(size.x,size.y); yield return null; yield return null; Capture(contract+"_Entrada_"+size.y+".png");
                    input.Press(keyboard.tabKey); yield return null; input.Release(keyboard.tabKey); yield return null; Capture(contract+"_Objetivos_"+size.y+".png");
                    input.Press(keyboard.tabKey); yield return null; input.Release(keyboard.tabKey); yield return null;
                }
                var pause=mission.GetComponent<MissionPauseController>(); pause.Open(); pause.ApplicationView.View.Help.onClick.Invoke(); yield return null;
                Capture(contract+"_Ayuda.png"); pause.ApplicationView.CancelConfirmation(); pause.Resume();
                Assert.That(session.ReturnHome(),Is.True,session.LastError); yield return null; yield return null;
            }
        }
        private static void CheckBody(SinRastroApp app,string state,List<string> problems)
        {
            Canvas.ForceUpdateCanvases(); var body=(RectTransform)app.transform.Find("Aplicación SinRastro compartida"); Assert.That(body,Is.Not.Null);
            var corners=new Vector3[4]; body.GetWorldCorners(corners);
            if(corners.Any(point=>point.x<-.5f || point.y<-.5f || point.x>Screen.width+.5f || point.y>Screen.height+.5f)) problems.Add(state+" recortado: "+string.Join("; ",corners.Select(point=>point.ToString("F1"))));
        }
        private static void CapturePreview(int index)
        {
            Camera camera=Camera.main; Vector3 position=camera.transform.position; Quaternion rotation=camera.transform.rotation; float fov=camera.fieldOfView,aspect=camera.aspect;
            Vector3[] positions={new Vector3(0f,2.1f,-3.3f),new Vector3(6.4f,2.1f,-8.4f),new Vector3(0f,2.1f,-21f)};
            Vector3[] targets={new Vector3(0f,.8f,1f),new Vector3(6.4f,1f,6f),new Vector3(0f,1f,0f)};
            Renderer[] renderers=Object.FindAnyObjectByType<FirstPersonController>().GetComponentsInChildren<Renderer>(true); bool[] enabled=renderers.Select(item=>item.enabled).ToArray();
            try
            {
                foreach(Renderer renderer in renderers) renderer.enabled=false;
                camera.transform.position=positions[index-1]; camera.transform.LookAt(targets[index-1]); camera.fieldOfView=75f; camera.aspect=3f;
                Capture("VistaContrato0"+index+".png",false,1200,400);
            }
            finally {for(int i=0;i<renderers.Length;i++) renderers[i].enabled=enabled[i]; camera.transform.SetPositionAndRotation(position,rotation); camera.fieldOfView=fov; camera.aspect=aspect;}
        }
        private static void Capture(string name,bool showInterface=true,int width=0,int height=0)
        {
            Camera camera=Camera.main??Object.FindAnyObjectByType<Camera>(); var target=new RenderTexture(width>0?width:Screen.width,height>0?height:Screen.height,24); target.Create(); var previous=camera.targetTexture; var active=RenderTexture.active;
            Canvas[] canvases=Object.FindObjectsByType<Canvas>(); RenderMode[] modes=canvases.Select(item=>item.renderMode).ToArray(); Camera[] views=canvases.Select(item=>item.worldCamera).ToArray();
            bool[] states=canvases.Select(item=>item.enabled).ToArray(); var image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            try {camera.targetTexture=target; foreach(Canvas canvas in canvases) {canvas.enabled=showInterface; canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=camera.nearClipPlane+.0001f;} Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target; image.ReadPixels(new Rect(0,0,target.width,target.height),0,0); image.Apply(); File.WriteAllBytes(Evidence+name,image.EncodeToPNG());}
            finally {for(int i=0;i<canvases.Length;i++) {canvases[i].enabled=states[i]; canvases[i].renderMode=modes[i]; canvases[i].worldCamera=views[i];} camera.targetTexture=previous; RenderTexture.active=active; target.Release(); Object.Destroy(target); Object.Destroy(image);}
        }
        private static void SetSize(int width,int height)
        {
            Assembly assembly=typeof(EditorWindow).Assembly; const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
            Type sizesType=assembly.GetType("UnityEditor.GameViewSizes"),sizeType=assembly.GetType("UnityEditor.GameViewSize"),kind=assembly.GetType("UnityEditor.GameViewSizeType");
            object sizes=sizesType.BaseType.GetProperty("instance",flags).GetValue(null); object group=sizesType.GetMethod("GetGroup",flags).Invoke(sizes,new[]{Enum.Parse(assembly.GetType("UnityEditor.GameViewSizeGroupType"),"Standalone")});
            int count=(int)group.GetType().GetMethod("GetTotalCount",flags).Invoke(group,null),selected=-1;
            for(int i=0;i<count;i++) {object size=group.GetType().GetMethod("GetGameViewSize",flags).Invoke(group,new object[]{i}); if((int)sizeType.GetProperty("width",flags).GetValue(size)==width && (int)sizeType.GetProperty("height",flags).GetValue(size)==height) {selected=i; break;}}
            if(selected<0) {object size=Activator.CreateInstance(sizeType,flags,null,new object[]{Enum.Parse(kind,"FixedResolution"),width,height,"Auditoría "+width+"x"+height},null); group.GetType().GetMethod("AddCustomSize",flags).Invoke(group,new[]{size}); selected=count;}
            Type gameView=assembly.GetType("UnityEditor.GameView"); EditorWindow window=EditorWindow.GetWindow(gameView); gameView.GetProperty("selectedSizeIndex",flags).SetValue(window,selected); window.Repaint();
        }
    }
}
#endif
