using System;
using System.Collections.Generic;
using System.Linq;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.UI;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Missions
{
    [DisallowMultipleComponent]
    public sealed class ObjectiveHighlighter : MonoBehaviour
    {
        [SerializeField] private ObjectiveHighlightSettings settings;
        private PrototypeInput input;
        private PlayerActivityState activity;
        private MissionManager mission;
        private Camera viewCamera;
        private ObjectiveHighlightView[] targets=Array.Empty<ObjectiveHighlightView>();
        private HighlightPulse pulse;
        private Mesh marker;
        private ObjectiveHighlightHud hud;
        private float nextHudUpdate;
        public IReadOnlyList<ObjectiveHighlightView> Targets=>targets;
        public bool IsHighlighting=>pulse!=null && pulse.IsActive(Time.timeAsDouble) && mission!=null && !mission.IsCompleted;
        public float CooldownRemaining=>pulse?.CooldownRemaining(Time.timeAsDouble)??0f;
        public ObjectiveHighlightSettings Settings=>settings;
        private float upgradeDuration,upgradeCooldown,upgradeDistance;
        public float Duration=>Mathf.Max(settings.Duration,upgradeDuration);
        public float ReuseSeconds=>upgradeDuration>0f?upgradeCooldown:settings.Cooldown;
        public float Distance=>Mathf.Max(settings.Distance,upgradeDistance);
        public void SetUpgrade(float seconds,float cooldown,float distance)
        {
            upgradeDuration=seconds; upgradeCooldown=cooldown; upgradeDistance=distance;
            pulse?.Reconfigure(Duration,ReuseSeconds); nextHudUpdate=0f;
        }
        public void Configure(PrototypeInput controls,PlayerActivityState state,Camera camera,MissionManager manager,ObjectiveHighlightSettings configuration)
        { input=controls; activity=state; viewCamera=camera; mission=manager; settings=configuration; }
        private void Start()
        {
            if(input==null || activity==null || viewCamera==null || mission==null || settings==null || settings.OverlayMaterial==null)
            { Debug.LogError("El resaltado requiere entrada, actividad, cámara, misión y configuración.",this); enabled=false; return; }
            targets=gameObject.scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<MonoBehaviour>(true)).OfType<IHighlightObjective>().Select(item=>new ObjectiveHighlightView(item)).ToArray();
            pulse=new HighlightPulse(Duration,ReuseSeconds); marker=ObjectiveHighlightView.CreateMarker();
            MissionHud missionHud=gameObject.scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<MissionHud>(true)).SingleOrDefault();
            if(missionHud!=null) { hud=ObjectiveHighlightHud.Create(missionHud.transform,this); ObjectiveLocatorHud.Create(missionHud.transform,this,viewCamera); }
        }
        public bool TryHighlight()
        {
            if(!isActiveAndEnabled || pulse==null || !activity.IsCaptured || mission.IsCompleted) return false;
            bool started=pulse.TryStart(Time.timeAsDouble); if(started) nextHudUpdate=0f; return started;
        }
        public int Remaining(HighlightKind kind)=>targets.Count(item=>item.IsPending && item.Objective.HighlightKind==kind);
        private void Update()
        {
            if(pulse==null) return;
            if(input.HighlightPressed) TryHighlight();
            if(Time.unscaledTime<nextHudUpdate) return;
            nextHudUpdate=Time.unscaledTime+.1f;
            if(hud!=null) hud.Refresh(mission.IsCompleted);
        }
        private void OnEnable()=>RenderPipelineManager.beginCameraRendering+=RenderForCamera;
        private void RenderForCamera(ScriptableRenderContext context,Camera camera)
        {
            if(camera!=viewCamera || !IsHighlighting || !activity.IsCaptured) return;
            foreach(ObjectiveHighlightView target in targets) target.Draw(viewCamera,settings,marker,Time.time,Distance);
        }
        private void OnDisable() { RenderPipelineManager.beginCameraRendering-=RenderForCamera; pulse?.Cancel(); if(hud!=null) hud.gameObject.SetActive(false); }
        private void OnDestroy() { if(marker!=null) Destroy(marker); if(hud!=null) Destroy(hud.gameObject); }
    }
}
