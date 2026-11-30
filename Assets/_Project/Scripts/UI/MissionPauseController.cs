using System;
using System.Collections;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AquiNoPasoNada.UI
{
    [DisallowMultipleComponent]
    public sealed class MissionPauseController:MonoBehaviour
    {
        public static Action ExitOverride { get; set; }
        private CampaignSession session;
        private MissionManager mission;
        private MissionHud hud;
        private CursorCapture cursor;
        private PrototypeInput input;
        private SinRastroApp app;
        private float previousScale=1f;
        private bool previousAudio,exitApproved,errorShown;
        public bool IsOpen { get; private set; }
        public bool IsBusy { get; private set; }
        public FirstPersonController Player { get; private set; }
        public float PlayerSensitivity=>Player.Sensitivity;
        public SinRastroApp ApplicationView=>app;
        public void Initialize(CampaignSession owner,MissionManager manager,MissionHud display,BonusObjectives extras)
        {
            session=owner; mission=manager; hud=display; Player=manager.Activity.GetComponent<FirstPersonController>(); cursor=Player.GetComponent<CursorCapture>(); input=Player.GetComponent<PrototypeInput>();
            cursor.PauseRequested=Toggle; hud.RestartRequested=RequestRestart;
            Func<bool> gate=()=>!mission.Activity.IsPaused && !mission.Activity.GameplayBlocked;
            foreach(TrashPickup item in manager.Trash.Items) item.SetGameplayGate(gate);
            foreach(CleanableStain item in manager.Stains.Items) item.SetGameplayGate(gate);
            foreach(BonusPickup item in extras.Items) item.SetGameplayGate(gate);
            app=SinRastroApp.CreateOverlay(this); Application.wantsToQuit+=WantsToQuit;
        }
        private void Update()
        {
            if(session==null || session.ActiveMission==null) return;
            if(!errorShown && !session.ActiveMission.IsReady && !string.IsNullOrEmpty(session.ActiveMission.Error))
            {
                errorShown=true; Open(); app.Confirm("CHECKPOINT PROTEGIDO",session.ActiveMission.Error+"\nPuedes recuperar el respaldo o reiniciar desde Contratos.","Recuperar respaldo",()=>
                {
                    bool success=session.ActiveMission.TryRecoverBackup(out string error); app.SetStatus(success?"Respaldo recuperado. Ya puedes continuar.":error);
                });
            }
        }
        public void Toggle()
        {
            if(IsBusy) return;
            if(app!=null && app.HasModal) {app.CancelConfirmation(); return;}
            if(IsOpen) Resume(); else Open();
        }
        public void Open()
        {
            if(IsOpen || app==null) return; IsOpen=true; previousScale=Time.timeScale; previousAudio=AudioListener.pause;
            mission.Activity.SetPaused(true); Time.timeScale=0f; AudioListener.pause=true;
            cursor.SetCaptured(false); input.DiscardGameplayInput(); app.gameObject.SetActive(true);
            Player.GetComponent<FurnitureCarryController>().Current?.SetDestinationPresentation(false);
            if(EventSystem.current!=null) EventSystem.current.SetSelectedGameObject(null);
        }
        public void Resume()
        {
            if(!IsOpen || IsBusy || app.HasModal) return;
            if(session.ActiveMission!=null && !session.ActiveMission.IsReady) { app.SetStatus(session.ActiveMission.Error); return; }
            IsOpen=false; app.gameObject.SetActive(false); Time.timeScale=previousScale; AudioListener.pause=previousAudio;
            mission.Activity.SetPaused(false); input.DiscardGameplayInput(); cursor.SetCaptured(!mission.IsCompleted);
            Player.GetComponent<FurnitureCarryController>().Current?.SetDestinationPresentation(true);
            if(EventSystem.current!=null) EventSystem.current.SetSelectedGameObject(null);
        }
        public void RequestRestart() { if(!IsOpen) Open(); app.RequestRestart(session.ActiveContractId); }
        public void Save()=>BeginAction(()=>{ bool success=session.SaveCurrentMission(); app.SetStatus(success?"Partida guardada":session.LastError); });
        public void SaveAndHome()=>BeginAction(()=>{ if(!session.ReturnHome()) app.SetStatus(session.LastError); });
        public void ChangeContract(string id,bool restart)=>BeginAction(()=>{ if(!session.StartContract(id,restart)) app.SetStatus(session.LastError); });
        public void SaveAndQuit()=>BeginAction(()=>
        {
            if(!session.SaveCurrentMission()) { app.SetStatus(session.LastError); return; }
            exitApproved=true;
            if(ExitOverride!=null) { ExitOverride(); exitApproved=false; return; }
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        });
        private void BeginAction(Action action) { if(!IsBusy) StartCoroutine(RunAction(action)); }
        private IEnumerator RunAction(Action action)
        {
            IsBusy=true; app.SetStatus("Guardando... Preparando el siguiente paso."); yield return null;
            action(); if(this!=null) IsBusy=false;
        }
        private bool WantsToQuit()
        {
            if(exitApproved || session==null) return true;
            if(session.SaveCurrentMission()) return true;
            Open(); app.SetStatus(session.LastError); return false;
        }
        private void OnDestroy()
        {
            Application.wantsToQuit-=WantsToQuit;
            if(cursor!=null) cursor.PauseRequested=null;
            if(hud!=null) hud.RestartRequested=null;
            if(IsOpen) { Time.timeScale=previousScale; AudioListener.pause=previousAudio; }
            if(app!=null) Destroy(app.gameObject);
        }
    }
}
