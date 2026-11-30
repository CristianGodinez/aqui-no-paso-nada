using System;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Cleaning;
using UnityEngine;

namespace AquiNoPasoNada.Interaction
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PrototypeInput), typeof(CursorCapture))]
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField, Min(0.1f)] private float interactionDistance = 2.5f;
        [SerializeField] private LayerMask interactionMask = Physics.DefaultRaycastLayers;
        [SerializeField, Range(0f, 30f)] private float aimTolerancePixels = 12f;
        [SerializeField, Min(0f)] private float proximityHintDistance = 1f;
        private static readonly Func<Collider, bool> TargetFilter = IsInteractable;

        private PrototypeInput input;
        private IPlayerControlState controls;
        private IInteractable focusedTarget;
        private string currentPrompt = string.Empty;

        public event Action<string> FocusChanged;
        public event Action<IInteractable> Interacted;
        public float TrashRange { get; set; }
        public Func<IInteractable, bool> InteractionFilter { get; set; }
        public string CurrentPrompt => currentPrompt;
        public float InteractionDistance => interactionDistance;
        public bool HasTarget => focusedTarget != null;
        public Camera ViewCamera => viewCamera;

        public void Configure(Camera camera, IPlayerControlState controlState = null)
        {
            viewCamera = camera;
            controls = controlState ?? GetComponent<CursorCapture>();
        }

        private void OnEnable()
        {
            input = GetComponent<PrototypeInput>();
            controls = GetComponent<CursorCapture>();
            if (viewCamera == null)
            {
                Debug.LogError("PlayerInteractor requiere una cámara.", this);
                enabled = false;
            }
        }

        private void LateUpdate()
        {
            RefreshTarget();
            if (input.InteractPressed && controls.IsCaptured)
                TryInteract();
        }

        private void OnDisable()
        {
            SetTarget(null);
        }

        public void RefreshTarget()
        {
            IInteractable target = null;
            string prompt = string.Empty;
            if (controls != null && controls.IsCaptured && viewCamera != null &&
                CameraTargeting.TryGetHit(viewCamera, Mathf.Max(interactionDistance,TrashRange) + proximityHintDistance, aimTolerancePixels,
                    interactionMask, TargetFilter, out RaycastHit hit))
            {
                target = hit.collider.GetComponentInParent<IInteractable>();
                if (target != null && (!target.CanInteract || (InteractionFilter != null && !InteractionFilter(target))))
                    target = null;
                if (target != null)
                {
                    float range=target is TrashPickup?Mathf.Max(interactionDistance,TrashRange):interactionDistance;
                    bool inRange = Vector3.Distance(viewCamera.transform.position, hit.point) <= range;
                    prompt = inRange ? target.Prompt : "Acércate para interactuar";
                    if (!inRange)
                        target = null;
                }
            }

            SetTarget(target, prompt);
        }

        public bool TryInteract()
        {
            RefreshTarget();
            if (focusedTarget == null)
                return false;

            IInteractable selected=focusedTarget;
            bool succeeded = selected.Interact();
            if(succeeded) Interacted?.Invoke(selected);
            RefreshTarget();
            return succeeded;
        }

        private static bool IsInteractable(Collider collider)
        {
            return collider.GetComponentInParent<IInteractable>() != null;
        }

        private void SetTarget(IInteractable target, string prompt = "")
        {
            focusedTarget = target;
            if (prompt == currentPrompt)
                return;

            currentPrompt = prompt;
            FocusChanged?.Invoke(currentPrompt);
        }
    }
}
