using System;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Tools;
using UnityEngine;

namespace AquiNoPasoNada.Player
{
    [DefaultExecutionOrder(100)]
    [DisallowMultipleComponent]
    public sealed class PlayerActivityState : MonoBehaviour, IPlayerControlState
    {
        private CursorCapture cursor;
        private FirstPersonController movement;
        private PlayerInteractor interactor;
        private ToolCleaningController cleaning;
        private ToolInventory inventory;
        private IPlayerControlState captureState;
        public event Action Changed;
        public bool IsCarrying { get; private set; }
        public bool GameplayBlocked { get; private set; }
        public bool IsPaused { get; private set; }
        private float carrySpeedFactor=1f;
        public bool IsCaptured => !GameplayBlocked && !IsPaused && captureState != null && captureState.IsCaptured;
        public bool CanUseTools => !GameplayBlocked && !IsPaused && !IsCarrying;
        public bool CanInteract => !GameplayBlocked && !IsPaused && !IsCarrying;
        public bool CanSprint => !GameplayBlocked && !IsPaused && !IsCarrying;
        public void SetPaused(bool value) { IsPaused=value; ApplyRestrictions(); Changed?.Invoke(); }
        public void SetCarrySpeed(float value) { carrySpeedFactor=Mathf.Clamp(value,1f,1.2f); ApplyRestrictions(); }

        private void OnEnable()
        {
            cursor = GetComponent<CursorCapture>();
            movement = GetComponent<FirstPersonController>();
            interactor = GetComponent<PlayerInteractor>();
            cleaning = GetComponent<ToolCleaningController>();
            inventory = GetComponent<ToolInventory>();
            captureState = cursor;
            IsCarrying = false;
            GameplayBlocked = false;
            IsPaused=false;
            if (cursor == null || movement == null || interactor == null || cleaning == null || inventory == null)
            {
                Debug.LogError("PlayerActivityState requiere los componentes FPS y herramientas.", this);
                enabled = false;
                return;
            }
            movement.Configure(movement.CameraPivot, this);
            interactor.Configure(interactor.ViewCamera, new ActionControls(this, false));
            cleaning.Configure(cleaning.ViewCamera, new ActionControls(this, true));
            inventory.SetControlState(new ActionControls(this, true));
            ApplyRestrictions();
        }

        public void SetCaptureState(IPlayerControlState state)
        {
            captureState = state ?? cursor;
        }

        public void SetCarrying(bool value)
        {
            if (IsCarrying == value)
                return;
            IsCarrying = value;
            ApplyRestrictions();
            Changed?.Invoke();
        }

        public void SetGameplayBlocked(bool value)
        {
            if (GameplayBlocked == value)
                return;
            GameplayBlocked = value;
            ApplyRestrictions();
            Changed?.Invoke();
        }

        private void ApplyRestrictions()
        {
            if (!isActiveAndEnabled)
                return;
            if (movement != null)
            {
                movement.SprintAllowed = CanSprint;
                movement.SpeedMultiplier=IsCarrying?carrySpeedFactor:1f;
            }
            if (inventory != null)
                inventory.SetPresentationVisible(CanUseTools);
            if (cursor != null)
                cursor.SetCaptureAllowed(!GameplayBlocked && !IsPaused);
        }

        private void OnDisable()
        {
            if (movement != null)
            {
                movement.SprintAllowed = true;
                movement.Configure(movement.CameraPivot, cursor);
            }
            if (interactor != null) interactor.Configure(interactor.ViewCamera, cursor);
            if (cleaning != null) cleaning.Configure(cleaning.ViewCamera, cursor);
            if (inventory != null)
            {
                inventory.SetControlState(cursor);
                inventory.SetPresentationVisible(true);
            }
            if (cursor != null) cursor.SetCaptureAllowed(true);
        }

        private sealed class ActionControls : IPlayerControlState
        {
            private readonly PlayerActivityState owner;
            private readonly bool tools;
            public ActionControls(PlayerActivityState activity, bool toolActions)
            {
                owner = activity;
                tools = toolActions;
            }
            public bool IsCaptured => owner.IsCaptured && (tools ? owner.CanUseTools : owner.CanInteract);
        }
    }
}
