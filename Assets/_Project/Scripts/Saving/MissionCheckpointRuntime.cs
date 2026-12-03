using System;
using System.Diagnostics;
using System.Threading.Tasks;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using UnityEngine;

namespace AquiNoPasoNada.Saving
{
    [DisallowMultipleComponent]
    public sealed class MissionCheckpointRuntime:MonoBehaviour
    {
        [SerializeField,Min(1f)] private float autosaveInterval=55f;
        private CampaignSession session;
        private MissionManager mission;
        private BonusObjectives bonuses;
        private Task<WriteOutcome> job;
        private int revision,capturedRevision;
        private double nextAuto,importantDue=double.PositiveInfinity;
        private bool subscribed;
        private readonly Stopwatch captureWatch=new Stopwatch();
        public event Action Changed;
        public MissionCheckpointWorld World { get; private set; }
        public bool IsReady { get; private set; }
        public bool IsSaving=>job!=null;
        public string Status { get; private set; }=string.Empty;
        public string Error { get; private set; }=string.Empty;
        public double LastCaptureMilliseconds { get; private set; }
        public double LastWriteMilliseconds { get; private set; }
        public float AutosaveInterval { get=>autosaveInterval; set { autosaveInterval=Mathf.Max(.1f,value); if(IsReady) nextAuto=Time.timeAsDouble+autosaveInterval; } }
        public void Initialize(CampaignSession owner,MissionManager manager,BonusObjectives extras)
        {
            session=owner; mission=manager; bonuses=extras; session.AttachMission(this); mission.BeginRestore();
        }
        private void Start()
        {
            if(session==null || mission==null) { enabled=false; return; }
            try
            {
                World=new MissionCheckpointWorld(mission,bonuses);
                CheckpointLoad saved=session.Checkpoints.Load(session.ActiveContractId);
                if(!saved.CanContinue) { Fail(saved.Message); return; }
                if(saved.HasProgress && !World.Restore(saved.Data,session.ActiveContractId,out string error)) { Fail(error); return; }
                if(!saved.HasProgress) mission.EndRestore();
                IsReady=true; Status=string.IsNullOrEmpty(saved.Message)?saved.HasProgress?"Misión restaurada.":"Misión lista.":saved.Message;
                Subscribe(); nextAuto=Time.timeAsDouble+autosaveInterval; Changed?.Invoke();
            }
            catch(Exception exception) when(exception is InvalidOperationException || exception is ArgumentException)
            { Fail("No se pudo preparar el guardado de misión: "+exception.Message); }
        }
        private void Subscribe()
        {
            if(subscribed) return; subscribed=true;
            mission.Trash.Changed+=Important; mission.Stains.StainCompleted+=StainDone; mission.Furniture.FurniturePlaced+=FurnitureDone; bonuses.Changed+=BonusDone;
            foreach(CleanableStain stain in mission.Stains.Items) stain.ProgressChanged+=StainChanged;
            mission.Completed+=MissionDone; session.Progress.Changed+=CompanyChanged;
        }
        private void Important(int done,int total)=>Schedule();
        private void StainDone(CleanableStain stain)=>Schedule();
        private void FurnitureDone(CarryableFurniture item)=>Schedule();
        private void BonusDone()=>Schedule();
        private void MissionDone() { if(IsReady && !mission.IsRestoring) TrySave(out _); }
        private void CompanyChanged() { if(mission.IsCompleted && IsReady) TrySave(out _); else Schedule(); }
        private void StainChanged(CleanableStain stain) { if(!mission.IsRestoring) revision++; }
        private void Schedule()
        {
            if(!IsReady || mission.IsRestoring) return;
            revision++; importantDue=Time.timeAsDouble+1.5d;
        }
        private void Update()
        {
            if(job!=null && job.IsCompleted) FinishJob(true);
            if(!IsReady || session==null || session.IsLoading || job!=null || mission.Activity.IsPaused || mission.IsRestoring) return;
            if(Time.timeAsDouble<nextAuto && Time.timeAsDouble<importantDue) return;
            MissionCheckpoint snapshot=Capture(); CheckpointRepository repository=session.Checkpoints;
            capturedRevision=revision; Status="Guardando..."; Changed?.Invoke();
            job=Task.Run(()=>Write(repository,snapshot));
        }
        private MissionCheckpoint Capture()
        {
            captureWatch.Restart(); MissionCheckpoint snapshot=World.Capture(session.ActiveContractId); captureWatch.Stop();
            LastCaptureMilliseconds=captureWatch.Elapsed.TotalMilliseconds; return snapshot;
        }
        private sealed class WriteOutcome { public bool success; public string error; public double milliseconds; }
        private static WriteOutcome Write(CheckpointRepository repository,MissionCheckpoint snapshot)
        {
            var watch=Stopwatch.StartNew();
            try { bool success=repository.TrySave(snapshot,out string error); return new WriteOutcome{success=success,error=error,milliseconds=watch.Elapsed.TotalMilliseconds}; }
            catch(Exception exception) when(exception is InvalidOperationException || exception is ArgumentException || exception is System.IO.IOException)
            { return new WriteOutcome{success=false,error="No se pudo escribir el checkpoint. Reintenta el guardado.",milliseconds=watch.Elapsed.TotalMilliseconds}; }
        }
        private void ApplyOutcome(WriteOutcome outcome,bool notify)
        {
            LastWriteMilliseconds=outcome.milliseconds; Error=outcome.success?string.Empty:outcome.error;
            Status=outcome.success?"Partida guardada":outcome.error;
            nextAuto=Time.timeAsDouble+(outcome.success?autosaveInterval:10f);
            if(outcome.success) importantDue=capturedRevision==revision?double.PositiveInfinity:Time.timeAsDouble+1.5d;
            else if(!outcome.success) importantDue=Time.timeAsDouble+10d;
            if(notify) Changed?.Invoke();
        }
        private void FinishJob(bool notify)
        {
            Task<WriteOutcome> pending=job; job=null;
            try { ApplyOutcome(pending.GetAwaiter().GetResult(),notify); }
            catch(Exception exception) when(exception is AggregateException || exception is InvalidOperationException) { Fail("No se pudo completar el guardado automático."); }
        }
        public bool TrySave(out string error)
        {
            if(job!=null) FinishJob(true);
            if(!IsReady || session==null) { error=string.IsNullOrEmpty(Error)?"La misión todavía no está lista para guardarse.":Error; return false; }
            Status="Guardando..."; Changed?.Invoke(); capturedRevision=revision;
            WriteOutcome outcome=Write(session.Checkpoints,Capture()); ApplyOutcome(outcome,true); error=Error; return outcome.success;
        }
        public bool TryRecoverBackup(out string error)
        {
            if(World==null) { error=Error; return false; }
            CheckpointLoad backup=session.Checkpoints.Load(session.ActiveContractId,true);
            if(!backup.HasProgress || !World.Restore(backup.Data,session.ActiveContractId,out error)) { error=backup.Message+" No hay un respaldo compatible."; return false; }
            if(!session.Checkpoints.TrySave(backup.Data,out error,true)) return false;
            IsReady=true; Error=string.Empty; Status="Misión recuperada del respaldo."; Subscribe(); nextAuto=Time.timeAsDouble+autosaveInterval; Changed?.Invoke(); return true;
        }
        public void AbandonForConfirmedRestart() { if(job!=null) FinishJob(false); IsReady=false; }
        private void Fail(string error) { IsReady=false; Error=error; Status=error; Changed?.Invoke(); }
        private void OnDestroy()
        {
            if(job!=null) FinishJob(false);
            if(session!=null) { session.DetachMission(this); if(subscribed) session.Progress.Changed-=CompanyChanged; }
            if(mission==null || !subscribed) return;
            mission.Trash.Changed-=Important; mission.Stains.StainCompleted-=StainDone; mission.Furniture.FurniturePlaced-=FurnitureDone; mission.Completed-=MissionDone;
            if(bonuses!=null) bonuses.Changed-=BonusDone;
            foreach(CleanableStain stain in mission.Stains.Items) if(stain!=null) stain.ProgressChanged-=StainChanged;
        }
    }
}
