using System;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Player;
using UnityEngine;

namespace AquiNoPasoNada.Missions
{
    [DefaultExecutionOrder(200)]
    public sealed class MissionManager : MonoBehaviour
    {
        [SerializeField] private MissionDefinition definition;
        [SerializeField] private TrashCounter trash;
        [SerializeField] private StainCounter stains;
        [SerializeField] private FurnitureCounter furniture;
        [SerializeField] private PlayerActivityState activity;
        [SerializeField, HideInInspector] private bool completed;
        public event Action<MissionProgress> ProgressChanged;
        public event Action Completed;
        public MissionDefinition Definition => definition;
        public MissionProgress Progress { get; private set; }
        public bool IsCompleted => completed;
        public bool IsRestoring { get; private set; }
        public TrashCounter Trash=>trash;
        public StainCounter Stains=>stains;
        public FurnitureCounter Furniture=>furniture;
        public PlayerActivityState Activity=>activity;
        public void BeginRestore() { IsRestoring=true; activity.SetGameplayBlocked(true); }
        public void EndRestore() { IsRestoring=false; Refresh(0,0); activity.SetGameplayBlocked(completed); }

        public void Configure(MissionDefinition data, TrashCounter trashCounter, StainCounter stainCounter,
            FurnitureCounter furnitureCounter, PlayerActivityState playerActivity)
        {
            definition = data;
            trash = trashCounter;
            stains = stainCounter;
            furniture = furnitureCounter;
            activity = playerActivity;
        }

        private void OnEnable()
        {
            if (definition == null || trash == null || stains == null || furniture == null || activity == null)
            {
                Debug.LogError("MissionManager tiene referencias sin configurar.", this);
                enabled = false;
                return;
            }
            trash.Changed += Refresh;
            stains.Changed += Refresh;
            furniture.Changed += Refresh;
            Refresh(0, 0);
            if (completed)
                activity.SetGameplayBlocked(true);
            if(!TryGetComponent<MissionPolish>(out var polish)) polish=gameObject.AddComponent<MissionPolish>();
            polish.Initialize(this);
        }

        private void OnDisable()
        {
            if (trash != null) trash.Changed -= Refresh;
            if (stains != null) stains.Changed -= Refresh;
            if (furniture != null) furniture.Changed -= Refresh;
        }

        private void Refresh(int done, int total)
        {
            if(IsRestoring) return;
            Progress = new MissionProgress(trash.Collected, trash.Total, stains.Cleaned, stains.Total,
                furniture.Placed, furniture.Total, definition.CategoryWeights);
            ProgressChanged?.Invoke(Progress);
            if (!completed && Progress.IsComplete)
            {
                completed = true;
                activity.SetGameplayBlocked(true);
                Completed?.Invoke();
            }
        }
    }
}
