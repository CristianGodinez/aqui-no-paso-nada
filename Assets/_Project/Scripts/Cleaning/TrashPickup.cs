using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Missions;
using UnityEngine;

namespace AquiNoPasoNada.Cleaning
{
    [DisallowMultipleComponent]
    public sealed class TrashPickup : MonoBehaviour, IInteractable, IHighlightObjective
    {
        [SerializeField] private TrashCounter counter;
        [SerializeField] private string identifier;
        [SerializeField] private string displayName = "botella";
        [SerializeField, HideInInspector] private bool collected;
        [SerializeField] private Transform interactionAnchor;

        public string Prompt => $"[E] Recoger {displayName}";
        private System.Func<bool> gameplayGate;
        public string Identifier=>identifier;
        public Vector3 InteractionPosition=>interactionAnchor!=null?interactionAnchor.position:transform.position;
        public bool CanInteract => !collected && isActiveAndEnabled && counter != null && (gameplayGate?.Invoke()??true);
        public void SetIdentifier(string value) { identifier=value; }
        public void SetGameplayGate(System.Func<bool> gate) { gameplayGate=gate; }
        public void RestoreCollected(bool value) { collected=value; gameObject.SetActive(!value); }
        public bool IsCollected => collected;
        public HighlightKind HighlightKind=>HighlightKind.Trash;
        public bool HighlightPending=>!collected && isActiveAndEnabled;
        public Transform HighlightRoot=>transform;
        public Texture HighlightMask=>null;

        public void Configure(TrashCounter trashCounter, string label = null)
        {
            if(string.IsNullOrEmpty(identifier)) identifier=System.Guid.NewGuid().ToString("N");
            counter = trashCounter;
            if (!string.IsNullOrEmpty(label))
                displayName = label;
        }

        public bool Interact()
        {
            if (!CanInteract)
                return false;

            collected = true;
            if (!counter.TryCollect(this))
            {
                collected = false;
                return false;
            }

            gameObject.SetActive(false);
            return true;
        }
    }
}
