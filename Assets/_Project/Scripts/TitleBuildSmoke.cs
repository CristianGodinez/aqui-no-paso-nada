#if DEVELOPMENT_BUILD || UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AquiNoPasoNada
{
    public sealed class TitleBuildSmoke:MonoBehaviour
    {
        private string folder,path;
        private static string Argument(string key)
        {
            string[] args=Environment.GetCommandLineArgs(); int index=Array.IndexOf(args,key); return index>=0 && index+1<args.Length?args[index+1]:null;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] private static void Initialize()
        {
            if(!Environment.GetCommandLineArgs().Contains("-title-smoke")) return;
            Application.runInBackground=true;
            string folder=Argument("-title-evidence");
            if(string.IsNullOrEmpty(folder) || !Path.GetFullPath(folder).Replace('\\','/').Contains("/Logs/TitleVerification/")) throw new ArgumentException("La prueba requiere su carpeta aislada.");
            Directory.CreateDirectory(folder); string path=Path.Combine(folder,"company.json");
            if(Argument("-title-profile")=="existing") File.WriteAllText(path,"{\"version\":2,\"balance\":1000,\"completedContracts\":[\"contrato-01\",\"contrato-02\"],\"rewardedContracts\":[\"contrato-01\",\"contrato-02\"],\"purchasedUpgrades\":[\"esponja-reforzada\"]}");
            CampaignSession.SavePathOverride=path;
            var root=new GameObject("Verificación temporal de título"); DontDestroyOnLoad(root); var test=root.AddComponent<TitleBuildSmoke>(); test.folder=folder; test.path=path;
        }
        private IEnumerator Start()
        {
            IEnumerator work=Run();
            while(true)
            {
                object current;
                try { if(!work.MoveNext()) break; current=work.Current; }
                catch(Exception error) { File.WriteAllText(Path.Combine(folder,"Failure.txt"),error.ToString()); Debug.LogException(error); Application.Quit(1); yield break; }
                yield return current;
            }
        }
        private static void Require(bool value,string message) { if(!value) throw new InvalidOperationException(message); }
        private IEnumerator Run()
        {
            yield return null; yield return new WaitForSecondsRealtime(1f);
            var title=FindAnyObjectByType<TitleScreen>(); Require(title!=null,"La primera escena debe ser el título.");
            var session=CampaignSession.Current; bool existing=File.Exists(path); string company=existing?File.ReadAllText(path):null;
            if(Environment.GetCommandLineArgs().Contains("-title-options-restart"))
            {
                Require(Mathf.Abs(session.Options.Current.sensitivity-.23f)<.001f && Mathf.Abs(AudioListener.volume-.7f)<.001f && Mathf.Abs(session.Options.Current.music-.4f)<.001f && Mathf.Abs(session.Options.Current.effects-.6f)<.001f,"Opciones persistentes tras reiniciar el ejecutable.");
                Require(title.ContinueButton.interactable,"Checkpoint conservado al reiniciar el proceso.");
                File.WriteAllText(Path.Combine(folder,"RestartPassed.txt"),"PASS: segundo proceso Windows lee opciones y checkpoint del primer proceso, conserva cursor y sale mediante SALIR."); title.ExitButton.onClick.Invoke(); yield break;
            }
            Require(title.ContinueButton.interactable==false,"No debe haber una misión antes de comenzar."); Require(Cursor.visible && Cursor.lockState==CursorLockMode.None,"Cursor de título.");
            Capture("TituloWindows.png"); yield return null;
            title.OpenOptions(); title.OptionsView.Master.value=.7f; title.OptionsView.Music.value=.4f; title.OptionsView.Effects.value=.6f; title.OptionsView.Sensitivity.value=.23f; title.OptionsView.Fullscreen.isOn=false; title.SaveOptions();
            Require(Mathf.Abs(AudioListener.volume-.7f)<.001f,"Volumen general."); Capture("OpcionesWindows.png"); title.CloseDialog();
            title.PlayButton.onClick.Invoke(); yield return new WaitForSecondsRealtime(.6f); yield return null;
            Require(SceneManager.GetActiveScene().name=="Hito4A_SinRastro","Jugar debe abrir SinRastro."); Require(FindAnyObjectByType<SinRastroApp>().View.StartPanel.activeSelf==false,"No debe pedir otro clic de inicio.");
            Require(existing?File.ReadAllText(path)==company:!File.Exists(path),"Jugar debe conservar la empresa.");
            string contract=existing?"contrato-02":"contrato-01"; Require(session.StartContract(contract),session.LastError); yield return new WaitForSecondsRealtime(1f); yield return null;
            Require(session.ActiveMission!=null && session.ActiveMission.IsReady,"La misión debe estar lista.");
            var background=session.GetComponentInChildren<BackgroundMusic>().GetComponentInChildren<AudioSource>();
            Require(background.clip!=null&&background.isPlaying&&background.volume<=BackgroundMusic.BackgroundVolume,"Música de fondo única y baja en Windows.");
            var mission=FindAnyObjectByType<MissionManager>(); var player=FindAnyObjectByType<FirstPersonController>(); player.enabled=false; mission.Activity.SetCaptureState(new Captured());
            Require(mission.Trash.Items[0].Interact(),"Recogida para checkpoint."); Require(session.SaveCurrentMission(),session.LastError);
            var pause=mission.GetComponent<MissionPauseController>(); pause.Open(); Require(Time.timeScale==0f && AudioListener.pause,"Pausa en misión."); pause.Resume();
            Require(session.ReturnHome(),session.LastError); yield return new WaitForSecondsRealtime(.7f); yield return null;
            string checkpointPath=session.Checkpoints.PathFor(contract),checkpoint=File.ReadAllText(checkpointPath);
            SceneManager.LoadScene(TitleScreen.ScenePath); yield return new WaitForSecondsRealtime(.6f); yield return null;
            title=FindAnyObjectByType<TitleScreen>(); Require(title.Continuation.Candidates.SequenceEqual(new[]{contract}),"Continuar inequívoco."); Require(File.ReadAllText(checkpointPath)==checkpoint,"Consultar no debe escribir el checkpoint.");
            Capture("ContinuarWindows.png"); yield return null;
            title.ContinueButton.onClick.Invoke(); yield return new WaitForSecondsRealtime(1f); yield return null;
            Require(session.ActiveContractId==contract && session.ActiveMission.IsReady,"Continuación directa."); Require(FindAnyObjectByType<MissionManager>().Trash.Collected==1,"Restauración de la recogida.");
            Require(existing?session.Progress.Balance==1000 && session.Progress.Owns("esponja-reforzada"):session.Progress.Balance==0,"Saldo y mejoras.");
            Require(session.ReturnHome(),session.LastError); yield return new WaitForSecondsRealtime(.7f);
            Destroy(session.gameObject); yield return null; SceneManager.LoadScene(TitleScreen.ScenePath); yield return new WaitForSecondsRealtime(.7f); yield return null;
            title=FindAnyObjectByType<TitleScreen>(); session=CampaignSession.Current; Require(Mathf.Abs(session.Options.Current.sensitivity-.23f)<.001f && Mathf.Abs(AudioListener.volume-.7f)<.001f,"Opciones tras una sesión nueva.");
            var frames=new System.Collections.Generic.List<double>(); for(int i=0;i<12;i++) {yield return null; frames.Add(Capture(null));}
            File.WriteAllText(Path.Combine(folder,"Passed.txt"),"PASS: Windows inicia en título; Jugar; SinRastro; checkpoint; pausa; Continuar; recogida restaurada; saldo y mejoras; opciones recargadas; cursor; renderizado de cámara y Canvas; salida solicitada por el botón real.\nResolución: "+Screen.width+"x"+Screen.height+"\nRenderizado y lectura GPU en ventana oculta, 12 muestras, no FPS del ejecutable visible.\nMedia ms: "+frames.Average()+"\nMediana ms: "+frames.OrderBy(value=>value).ElementAt(6)+"\nMáximo ms: "+frames.Max()+"\nLa salida debe confirmarse con el código de terminación del proceso.");
            title.ExitButton.onClick.Invoke();
        }
        private double Capture(string name)
        {
            Camera camera=Camera.main; Canvas canvas=FindObjectsByType<Canvas>().Single(item=>item.name=="Pantalla principal cinematográfica");
            var target=new RenderTexture(Screen.width,Screen.height,24); target.Create(); RenderTexture active=RenderTexture.active; camera.targetTexture=target;
            canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=.2f; Canvas.ForceUpdateCanvases();
            var texture=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            try
            {
                var timer=System.Diagnostics.Stopwatch.StartNew(); camera.Render(); RenderTexture.active=target; texture.ReadPixels(new Rect(0,0,target.width,target.height),0,0); texture.Apply(); timer.Stop();
                var pixels=texture.GetRawTextureData<byte>(); byte minimum=255,maximum=0; for(int i=0;i<pixels.Length;i+=307) {minimum=Math.Min(minimum,pixels[i]); maximum=Math.Max(maximum,pixels[i]);}
                Require(maximum-minimum>30,"La captura debe contener la presentación renderizada.");
                if(name!=null) File.WriteAllBytes(Path.Combine(folder,name),texture.EncodeToPNG()); return timer.Elapsed.TotalMilliseconds;
            }
            finally {canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.worldCamera=null; camera.targetTexture=null; RenderTexture.active=active; target.Release(); Destroy(target); Destroy(texture); Canvas.ForceUpdateCanvases();}
        }
        private sealed class Captured:IPlayerControlState { public bool IsCaptured=>true; }
    }
}
#endif
