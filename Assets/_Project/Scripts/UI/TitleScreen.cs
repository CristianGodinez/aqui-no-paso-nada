using System.Collections;
using System.Collections.Generic;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Player;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    [DefaultExecutionOrder(-200)]
    public sealed partial class TitleScreen:MonoBehaviour
    {
        public const string ScenePath="Assets/_Project/Scenes/PantallaInicio.unity";
        [SerializeField] private TitlePresentationSettings settings;
        private CampaignSession session;
        private readonly TitleContinuation continuation=new TitleContinuation();
        private readonly List<TitleButtonMotion> motions=new List<TitleButtonMotion>();
        private AudioSource ambience,effects;
        private float intro,hoverAt;
        private bool transitioning;
        private CanvasGroup logo,controls,fade;
        private TMP_Text status,continueCaption;
        private GameObject optionsRoot;
        private RectTransform dialogBody,column;
        private Canvas canvas;
        public Button PlayButton { get; private set; }
        public Button ContinueButton { get; private set; }
        public Button OptionsButton { get; private set; }
        public Button ExitButton { get; private set; }
        public SinRastroView OptionsView { get; private set; }
        public TitleContinuation Continuation=>continuation;
        public bool IsTransitioning=>transitioning;
        public int HoverSounds { get; private set; }
        public void Configure(TitlePresentationSettings data) { settings=data; }

        private void Start()
        {
            session=CampaignSession.Current;
            if(session==null || settings==null) { Debug.LogError("Falta la sesión o la presentación del título.",this); enabled=false; return; }
            Time.timeScale=1f; AudioListener.pause=false; Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
            Build(); CreateAudio(); RefreshContinue(); session.Options.Apply();
        }
        private void CreateAudio()
        {
            var music=new GameObject("Ambiente de patio · música"); music.transform.SetParent(transform,false);
            ambience=music.AddComponent<AudioSource>(); ambience.playOnAwake=false; ambience.loop=true; ambience.volume=.45f; ambience.clip=settings.ambience;
            music.AddComponent<AudioVolumeChannel>().Configure(true);
            var ui=new GameObject("Sonidos de navegación · efectos"); ui.transform.SetParent(transform,false);
            effects=ui.AddComponent<AudioSource>(); effects.playOnAwake=false; effects.volume=.35f; ui.AddComponent<AudioVolumeChannel>().Configure(false);
            if(ambience.clip!=null) ambience.Play();
        }
        public void RefreshContinue()
        {
            continuation.Refresh(session,settings); ContinueButton.interactable=continuation.Candidates.Length>0;
            continueCaption.text=continuation.Caption;
        }
        public void SkipIntro() { intro=2f; }
        private void Update()
        {
            if(canvas==null) return;
            intro+=Time.unscaledDeltaTime;
            if(Keyboard.current!=null && Keyboard.current.anyKey.wasPressedThisFrame || Mouse.current!=null && Mouse.current.leftButton.wasPressedThisFrame) SkipIntro();
            float progress=Mathf.Clamp01(intro/settings.introDuration);
            logo.alpha=Mathf.SmoothStep(0f,1f,progress*1.4f);
            for(int index=0;index<motions.Count;index++) motions[index].SetIntro(Mathf.SmoothStep(0f,1f,Mathf.Clamp01((intro-.12f-index*.045f)/.3f)));
            Layout();
            if(Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if(optionsRoot.activeSelf) CloseDialog();
            }
        }
        public void PlayHover()
        {
            if(transitioning || Time.unscaledTime<hoverAt || settings.hover==null) return;
            hoverAt=Time.unscaledTime+.15f; HoverSounds++; effects.Stop(); effects.PlayOneShot(settings.hover);
        }
        private void SelectSound() { hoverAt=Time.unscaledTime+.25f; effects.Stop(); if(settings.select!=null) effects.PlayOneShot(settings.select); }
        public void OpenOptions()
        {
            if(transitioning) return; SelectSound(); SinRastroOptionsForm.Load(session.Options,OptionsView);
            optionsRoot.SetActive(true); controls.interactable=false; controls.blocksRaycasts=false; EventSystem.current?.SetSelectedGameObject(null);
        }
        public void SaveOptions()
        {
            bool saved=SinRastroOptionsForm.Save(session.Options,OptionsView,null,out string error);
            status.text=saved?"Opciones guardadas.":error;
            if(saved && settings.confirm!=null) { effects.Stop(); effects.PlayOneShot(settings.confirm); }
        }
        public void CloseDialog()
        {
            optionsRoot.SetActive(false); controls.interactable=true; controls.blocksRaycasts=true;
            Cursor.lockState=CursorLockMode.None; Cursor.visible=true; EventSystem.current?.SetSelectedGameObject(null);
        }
        public void Play() { if(!transitioning) StartCoroutine(Navigate(false,false)); }
        public void Continue() { if(!transitioning) { RefreshContinue(); if(continuation.Candidates.Length>0) StartCoroutine(Navigate(true,false)); } }
        public void Exit() { if(!transitioning) StartCoroutine(Navigate(false,true)); }
        private IEnumerator Navigate(bool resume,bool exit)
        {
            transitioning=true; SelectSound(); controls.interactable=false; controls.blocksRaycasts=false; fade.blocksRaycasts=true;
            float musicVolume=ambience.volume;
            for(float elapsed=0f;elapsed<settings.transitionDuration;elapsed+=Time.unscaledDeltaTime)
            {
                float t=elapsed/settings.transitionDuration; fade.alpha=t; ambience.volume=musicVolume*(1f-t); yield return null;
            }
            fade.alpha=1f; ambience.Stop();
            if(exit)
            {
                if(!session.SaveCurrentMission()) { FailNavigation(session.LastError); yield break; }
                if(MissionPauseController.ExitOverride!=null) { MissionPauseController.ExitOverride(); FailNavigation(string.Empty); yield break; }
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
                yield break;
            }
            session.EnterApp();
            bool success=resume && continuation.Candidates.Length==1?session.StartContract(continuation.Candidates[0]):session.ReturnHome();
            if(!success) FailNavigation(string.IsNullOrEmpty(session.LastError)?"No se pudo abrir SinRastro. Tu progreso se conserva.":session.LastError);
        }
        private void FailNavigation(string message)
        {
            transitioning=false; fade.alpha=0f; fade.blocksRaycasts=false; controls.interactable=true; controls.blocksRaycasts=true; status.text=message;
            session.Options.Apply(); if(ambience.clip!=null) ambience.Play(); Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
        }
        private void OnDestroy() { if(ambience!=null) ambience.Stop(); if(effects!=null) effects.Stop(); }
    }
}
