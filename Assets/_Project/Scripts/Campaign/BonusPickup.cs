using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Missions;
using UnityEngine;

namespace AquiNoPasoNada.Campaign
{
    public sealed class BonusPickup : MonoBehaviour, IInteractable, IHighlightObjective
    {
        [SerializeField] private string identifier;
        [SerializeField] private string displayName;
        [SerializeField] private BonusObjectives objectives;
        private bool collected;
        private System.Func<bool> gameplayGate;
        public bool IsCollected=>collected;
        public void SetGameplayGate(System.Func<bool> gate) { gameplayGate=gate; }
        public void RestoreCollected(bool value) { collected=value; gameObject.SetActive(!value); }
        public string Identifier => identifier;
        public HighlightKind HighlightKind=>HighlightKind.Extra;
        public bool HighlightPending=>!collected && isActiveAndEnabled && objectives!=null && objectives.CanCollect;
        public Transform HighlightRoot=>transform;
        public Texture HighlightMask=>null;
        public string DisplayName => displayName;
        public bool CanInteract => !collected && isActiveAndEnabled && objectives != null && objectives.CanCollect && (gameplayGate?.Invoke()??true);
        public string Prompt => "[E] Guardar " + displayName + (objectives != null && objectives.RewardsAvailable ? $" · Extra +${objectives.UnitReward}" : " · Sin pago en repetición");
        public void Configure(string id, string title, BonusObjectives tracker) { identifier = id; displayName = title; objectives = tracker; }
        public bool Interact()
        {
            if (!CanInteract || !objectives.TryCollect(this)) return false;
            collected = true; gameObject.SetActive(false); return true;
        }
    }
}
