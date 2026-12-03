#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.UI;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Tests
{
    public sealed class PlaytestRevisionPlayTests
    {
        private const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/PlaytestFixes/";
        private InputTestFixture input;
        private Keyboard keyboard;
        private CampaignSession session;
        private string directory,path;
        [UnitySetUp] public IEnumerator Setup()
        {
            Time.timeScale=1f; AudioListener.pause=false; AudioListener.volume=1f;
            input=new InputTestFixture();input.Setup();keyboard=InputSystem.AddDevice<Keyboard>();InputSystem.AddDevice<Mouse>();
            directory=Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests","Playtest-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(directory);path=Path.Combine(directory,"company.json");
            File.WriteAllText(path,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"]}");
            CampaignSession.SavePathOverride=path;EditorSceneManager.LoadSceneInPlayMode(TitleScreen.ScenePath,new LoadSceneParameters(LoadSceneMode.Single));yield return null;yield return null;
            session=CampaignSession.Current;Assert.That(session.SaveFilePath,Is.EqualTo(path));
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            Time.timeScale=1f;AudioListener.pause=false;AudioListener.volume=1f;
            if(CampaignSession.Current!=null)Object.Destroy(CampaignSession.Current.gameObject);CampaignSession.SavePathOverride=null;
            Scene old=SceneManager.GetActiveScene();SceneManager.SetActiveScene(SceneManager.CreateScene("PlaytestCleanup"));yield return SceneManager.UnloadSceneAsync(old);yield return null;
            input.TearDown();string allowed=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"AquiNoPasoNadaTests"))+Path.DirectorySeparatorChar;
            if(Path.GetFullPath(directory).StartsWith(allowed,StringComparison.OrdinalIgnoreCase))Directory.Delete(directory,true);
        }
        private AudioSource Music()=>session.GetComponentInChildren<BackgroundMusic>().GetComponentsInChildren<AudioSource>().Single();
        [UnityTest] public IEnumerator LowMusicOptionsMutePauseAndReloadKeepOnePersistentSource()
        {
            Assert.That(Music().isPlaying,Is.False);var title=Object.FindAnyObjectByType<TitleScreen>();title.OpenOptions();title.OptionsView.Music.value=.5f;title.SaveOptions();title.CloseDialog();title.Play();yield return new WaitForSecondsRealtime(.4f);yield return null;
            var source=Music();Assert.That(source.isPlaying,Is.True);Assert.That(source.volume,Is.EqualTo(.08f).Within(.001f));
            foreach(string contract in new[]{"contrato-01","contrato-02","contrato-03"})
            {
                Assert.That(session.StartContract(contract),Is.True);yield return null;yield return null;yield return null;
                Assert.That(Music(),Is.SameAs(source));Assert.That(Object.FindObjectsByType<BackgroundMusic>().Length,Is.EqualTo(1));
                var pause=Object.FindAnyObjectByType<MissionPauseController>();pause.Open();yield return null;Assert.That(source.ignoreListenerPause,Is.True);
                pause.Resume();yield return null;Assert.That(source.isPlaying,Is.True);
            }
            var menu=Object.FindAnyObjectByType<MissionPauseController>();menu.Open();yield return null;
            var view=menu.ApplicationView.View;SinRastroOptionsForm.Load(session.Options,view);view.OptionsPanel.SetActive(true);
            CaptureFrame("OpcionesMusica.png",menu.Player.GetComponentInChildren<Camera>());yield return null;
            view.OptionsPanel.GetComponentsInChildren<UnityEngine.UI.Button>(true).Single(button=>button.name=="Silenciar música").onClick.Invoke();yield return null;
            Assert.That(source.volume,Is.Zero);Assert.That(session.Options.Current.music,Is.Zero);Assert.That(new Saving.GameOptionsService(path).Current.music,Is.Zero);
            view.OptionsPanel.SetActive(false);menu.Resume();Assert.That(session.ReturnHome(),Is.True);yield return null;yield return null;Assert.That(Music().volume,Is.Zero);
            var options=new Saving.GameOptions{master=.8f,effects=.6f,music=.25f};Assert.That(session.Options.TrySave(options,null,out _),Is.True);Assert.That(source.volume,Is.EqualTo(.04f).Within(.001f));
        }
        [UnityTest] public IEnumerator EverySalonTrashIsVisibleAndPickedWithEIncludingLastTwoPosters()
        {
            session.EnterApp();Assert.That(session.StartContract("contrato-03"),Is.True);yield return null;yield return null;yield return null;
            var mission=Object.FindAnyObjectByType<MissionManager>();var player=Object.FindAnyObjectByType<FirstPersonController>();player.enabled=false;
            var capture=new Capture();player.GetComponent<PlayerActivityState>().SetCaptureState(capture);var camera=player.GetComponentInChildren<Camera>();player.GetComponent<PlayerInteractor>().Configure(camera,capture);
            CaptureFrame("Salon_Subtitulos.png",camera);
            var report=JsonUtility.FromJson<Report>(File.ReadAllText(Evidence+"TrashAudit.json"));Assert.That(report.items.Length,Is.EqualTo(143));
            var goals=mission.Trash.Items.OrderBy(item=>item.transform.Find("Papel recogible visible")!=null).ToArray();
            foreach(var goal in goals)
            {
                Assert.That(goal.GetComponentsInChildren<Renderer>().Any(renderer=>renderer.enabled&&renderer.gameObject.activeInHierarchy),Is.True,goal.Identifier);
                Entry pose=report.items.Single(item=>item.id==goal.Identifier);var controller=player.GetComponent<CharacterController>();controller.enabled=false;player.transform.position=pose.approach;controller.enabled=true;
                camera.transform.LookAt(pose.aim);Physics.SyncTransforms();yield return null;
                if(mission.Trash.Collected==141)
                {
                    CaptureFrame("PapelRecogible.png",camera,pose.aim);
                    Assert.That(mission.GetComponent<ObjectiveHighlighter>().TryHighlight(),Is.True);yield return new WaitForSecondsRealtime(.12f);
                    Assert.That(Object.FindAnyObjectByType<ObjectiveLocatorHud>().VisibleMarkers,Is.GreaterThanOrEqualTo(2));
                    CaptureFrame("UltimosResiduos.png",camera,pose.aim);yield return null;
                }
                int count=mission.Trash.Collected;input.Press(keyboard.eKey);yield return null;input.Release(keyboard.eKey);yield return null;
                Assert.That(goal.IsCollected,Is.True,goal.Identifier);Assert.That(mission.Trash.Collected,Is.EqualTo(count+1));
            }
            Assert.That(mission.Trash.Collected,Is.EqualTo(143));Assert.That(session.SaveCurrentMission(),Is.True);string signature=session.ActiveMission.World.Signature;
            Assert.That(session.ReturnHome(),Is.True);yield return null;yield return null;Assert.That(session.StartContract("contrato-03"),Is.True);yield return null;yield return null;yield return null;
            Assert.That(session.ActiveMission.World.Signature,Is.EqualTo(signature));Assert.That(Object.FindAnyObjectByType<MissionManager>().Trash.Collected,Is.EqualTo(143));
            Assert.That(Object.FindObjectsByType<TrashPickup>().Length,Is.Zero);
        }
        [Serializable] private sealed class Report { public Entry[] items; }
        [Serializable] private sealed class Entry { public string id;public Vector3 approach,aim; }
        private sealed class Capture:IPlayerControlState { public bool IsCaptured=>true; }
        private static void CaptureFrame(string name,Camera camera,Vector3? targetPoint=null)
        {
            const int width=1280,height=720;var target=new RenderTexture(width,height,24);target.Create();var previous=camera.targetTexture;var active=RenderTexture.active;
            Canvas[] canvases=Object.FindObjectsByType<Canvas>();var modes=canvases.Select(item=>item.renderMode).ToArray();var cameras=canvases.Select(item=>item.worldCamera).ToArray();var planes=canvases.Select(item=>item.planeDistance).ToArray();
            var image=new Texture2D(width,height,TextureFormat.RGB24,false);
            var hint=Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).FirstOrDefault(item=>item.name=="Cursor liberado");bool released=hint!=null&&hint.gameObject.activeSelf;
            try
            {
                if(released)hint.gameObject.SetActive(false);if(targetPoint.HasValue)camera.transform.LookAt(targetPoint.Value,Vector3.up);
                foreach(var canvas in canvases){canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=.2f;}
                camera.targetTexture=target;Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(Evidence+name,image.EncodeToPNG());
            }
            finally
            {
                for(int i=0;i<canvases.Length;i++){canvases[i].renderMode=modes[i];canvases[i].worldCamera=cameras[i];canvases[i].planeDistance=planes[i];}
                camera.targetTexture=previous;RenderTexture.active=active;target.Release();Object.Destroy(target);Object.Destroy(image);
                if(released)hint.gameObject.SetActive(true);
            }
        }
    }
}
#endif
