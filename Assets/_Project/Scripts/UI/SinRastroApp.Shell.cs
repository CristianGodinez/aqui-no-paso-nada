using System;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Saving;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AquiNoPasoNada.UI
{
    public sealed partial class SinRastroApp
    {
        private bool shellReady;
        private bool overlay;
        private MissionPauseController pause;
        private Action confirmation;
        public bool HasModal=>view!=null && (view.DialogPanel!=null && view.DialogPanel.activeSelf || view.ResetPanel!=null && view.ResetPanel.activeSelf || view.HelpPanel!=null && view.HelpPanel.activeSelf);
        public SinRastroView View=>view;
        public static SinRastroApp CreateOverlay(MissionPauseController owner)
        {
            var root=new GameObject("SinRastro · menú de misión",typeof(RectTransform)); root.SetActive(false);
            var app=root.AddComponent<SinRastroApp>(); app.overlay=true; app.pause=owner; app.shellReady=true; app.view=SinRastroShell.Build(root,true); return app;
        }
        private void EnsureShell()
        {
            if(shellReady || !Application.isPlaying) return;
            foreach(Transform child in transform) Destroy(child.gameObject);
            view=SinRastroShell.Build(gameObject,false); shellReady=true;
        }
        private void BindShell()
        {
            Bind(view.MenuToggle,()=>{ view.SecondaryPanel.SetActive(!view.SecondaryPanel.activeSelf); if(view.SecondaryPanel.activeSelf) view.SecondaryPanel.transform.SetAsLastSibling(); });
            Bind(view.DialogConfirm,()=>{ Action action=confirmation; confirmation=null; view.DialogPanel.SetActive(false); Refresh(); action?.Invoke(); });
            Bind(view.DialogCancel,CancelConfirmation);
            Bind(view.Help,()=>{ view.SecondaryPanel.SetActive(false); view.HelpPanel.SetActive(true); view.HelpPanel.transform.SetAsLastSibling(); Refresh(); });
            Bind(view.CloseHelp,CancelConfirmation);
            Bind(view.Resume,()=>pause?.Resume()); Bind(view.Options,ShowOptions); Bind(view.BackOptions,()=>{ ShowPage(0); view.StartPanel.SetActive(!overlay&&!session.HasEnteredApp); Refresh(); });
            Bind(view.ApplyOptions,ApplyOptions);
            Bind(view.Save,()=>{ view.SecondaryPanel.SetActive(false); pause?.Save(); }); Bind(view.Restart,()=>{ view.SecondaryPanel.SetActive(false); pause?.RequestRestart(); }); Bind(view.SaveHome,()=>{ view.SecondaryPanel.SetActive(false); pause?.SaveAndHome(); });
            Bind(view.SaveQuit,()=>{ view.SecondaryPanel.SetActive(false); if(pause!=null) pause.SaveAndQuit(); else RequestApplicationExit(); });
            if(view.RestartContracts!=null) for(int index=0;index<view.RestartContracts.Length;index++)
            {
                int contract=index; Bind(view.RestartContracts[index],()=>RequestRestart(session.Catalog.Contracts[contract].Identifier));
            }
            view.Company.enableAutoSizing=false; view.Company.fontSize=26f;
            if(overlay) view.StartPanel.SetActive(false);
        }
        private void Update()
        {
            if(view?.Fade!=null) view.Fade.alpha=Mathf.MoveTowards(view.Fade.alpha,1f,Time.unscaledDeltaTime/.12f);
            if(!overlay && view!=null && Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if(HasModal) CancelConfirmation();
                else if(view.OptionsPanel.activeSelf) view.BackOptions.onClick.Invoke();
                else if(view.SecondaryPanel.activeSelf) view.SecondaryPanel.SetActive(false);
                else if(view.StartPanel.activeSelf && session.HasEnteredApp) Continue();
            }
        }
        public void SetStatus(string message) { if(view!=null) { Refresh(); view.Status.text=message; } }
        public void Confirm(string title,string message,string caption,Action action)
        {
            view.SecondaryPanel.SetActive(false);
            confirmation=action; view.DialogTitle.text=title; view.DialogMessage.text=message; AppUi.Caption(view.DialogConfirm,caption);
            view.DialogPanel.SetActive(true); view.DialogPanel.transform.SetAsLastSibling(); Refresh();
        }
        public void CancelConfirmation() { confirmation=null; view.DialogPanel.SetActive(false); view.ResetPanel.SetActive(false); if(view.HelpPanel!=null) view.HelpPanel.SetActive(false); Refresh(); }
        private static string CheckpointSummary(CheckpointLoad saved)
        {
            if(!saved.CanContinue) return saved.Message;
            if(!saved.HasProgress) return "Sin checkpoint · Inicia desde el comienzo.";
            MissionCheckpoint checkpoint=saved.Data;
            return "Guardado: basura "+checkpoint.trash.Count+"/"+checkpoint.trashTotal+" · manchas "+checkpoint.stains.FindAll(item=>item.completed).Count+"/"+checkpoint.stainTotal+" · muebles "+checkpoint.furniture.FindAll(item=>item.state==3).Count+"/"+checkpoint.furnitureTotal;
        }
        private void ChooseSavedContract(string id)
        {
            if(overlay && session.ActiveContractId==id && session.ActiveMission!=null && session.ActiveMission.IsReady) { pause.Resume(); return; }
            CheckpointLoad saved=session.Checkpoints.Load(id);
            if(saved.HasProgress && saved.Data.completed && session.Progress.IsPaid(id)) { RequestRestart(id); return; }
            StartSelected(id,false);
        }
        public void RequestRestart(string id)
        {
            Confirm("REINICIAR CONTRATO","¿Quieres reiniciar este contrato? Perderás el progreso de limpieza de esta misión.\n\nConservas dinero, mejoras y pagos históricos.","Reiniciar contrato",()=>StartSelected(id,true));
        }
        private void StartSelected(string id,bool restart)
        {
            if(pause!=null) pause.ChangeContract(id,restart);
            else if(!session.StartContract(id,restart)) SetStatus(string.IsNullOrEmpty(session.LastError)?"Contrato no disponible.":session.LastError);
        }
        private void ShowOptions()
        {
            view.SecondaryPanel.SetActive(false);
            foreach(var line in view.TabUnderlines) line.SetActive(false);
            foreach(var tab in view.Tabs) SinRastroStyle.Select(tab,false,true);
            SinRastroStyle.Select(view.Options,true,true);
            foreach(GameObject page in view.Pages) page.SetActive(false); view.StartPanel.SetActive(false); view.OptionsPanel.SetActive(true);
            SinRastroOptionsForm.Load(session.Options,view,pause!=null?pause.PlayerSensitivity:.1f);
        }
        private void ApplyOptions()
        {
            bool success=SinRastroOptionsForm.Save(session.Options,view,pause!=null?pause.Player:null,out string error); SetStatus(success?"Opciones guardadas.":error);
        }
        private void RequestApplicationExit()
        {
            if(MissionPauseController.ExitOverride!=null) { MissionPauseController.ExitOverride(); return; }
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
    }
}
