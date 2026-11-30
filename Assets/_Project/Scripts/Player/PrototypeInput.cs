using UnityEngine;
using UnityEngine.InputSystem;

namespace AquiNoPasoNada.Player
{
    [DisallowMultipleComponent]
    public sealed class PrototypeInput : MonoBehaviour
    {
        private InputActionMap actions;
        private InputAction move;
        private InputAction look;
        private InputAction sprint;
        private InputAction interact;
        private InputAction releaseCursor;
        private InputAction captureCursor;
        private InputAction useTool;
        private InputAction selectBag;
        private InputAction selectSponge;
        private InputAction selectMop;
        private InputAction objectives;
        private InputAction jump;
        private InputAction crouch;
        private InputAction highlight;
        private int consumedInteractionFrame = -1;
        private int blockedThroughFrame=-1;
        public void DiscardGameplayInput() { blockedThroughFrame=Time.frameCount+1; ConsumeInteraction(); }
        private bool GameplayInputReady=>Time.frameCount>blockedThroughFrame;

        public Vector2 Move => GameplayInputReady?(move?.ReadValue<Vector2>()??Vector2.zero):Vector2.zero;
        public Vector2 Look => GameplayInputReady?(look?.ReadValue<Vector2>()??Vector2.zero):Vector2.zero;
        public bool SprintHeld => GameplayInputReady && (sprint?.IsPressed()??false);
        public bool InteractPressed => GameplayInputReady && consumedInteractionFrame != Time.frameCount && (interact?.WasPressedThisFrame() ?? false);
        public bool ReleaseCursorPressed => releaseCursor?.WasPressedThisFrame() ?? false;
        public bool CaptureCursorPressed => captureCursor?.WasPressedThisFrame() ?? false;
        public bool UseToolHeld => GameplayInputReady && (useTool?.IsPressed()??false);
        public bool SelectBagPressed => GameplayInputReady && (selectBag?.WasPressedThisFrame()??false);
        public bool SelectSpongePressed => GameplayInputReady && (selectSponge?.WasPressedThisFrame()??false);
        public bool SelectMopPressed => GameplayInputReady && (selectMop?.WasPressedThisFrame()??false);
        public bool ObjectivesPressed => GameplayInputReady && (objectives?.WasPressedThisFrame()??false);
        public bool JumpPressed => GameplayInputReady && (jump?.WasPressedThisFrame()??false);
        public bool CrouchHeld => GameplayInputReady && (crouch?.IsPressed()??false);
        public bool HighlightPressed => GameplayInputReady && (highlight?.WasPressedThisFrame()??false);

        public void ConsumeInteraction()
        {
            consumedInteractionFrame = Time.frameCount;
        }

        private void OnEnable()
        {
            consumedInteractionFrame = -1;
            if (actions == null)
            {
                actions = new InputActionMap("Prototype");
                move = actions.AddAction("Move", InputActionType.Value);
                move.AddCompositeBinding("2DVector")
                    .With("Up", "<Keyboard>/w")
                    .With("Down", "<Keyboard>/s")
                    .With("Left", "<Keyboard>/a")
                    .With("Right", "<Keyboard>/d");
                look = actions.AddAction("Look", InputActionType.Value, "<Mouse>/delta");
                sprint = actions.AddAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
                interact = actions.AddAction("Interact", InputActionType.Button, "<Keyboard>/e");
                releaseCursor = actions.AddAction("ReleaseCursor", InputActionType.Button, "<Keyboard>/escape");
                captureCursor = actions.AddAction("CaptureCursor", InputActionType.Button, "<Mouse>/leftButton");
                useTool = actions.AddAction("UseTool", InputActionType.Button, "<Mouse>/leftButton");
                selectBag = actions.AddAction("SelectBag", InputActionType.Button, "<Keyboard>/1");
                selectSponge = actions.AddAction("SelectSponge", InputActionType.Button, "<Keyboard>/2");
                selectMop = actions.AddAction("SelectMop", InputActionType.Button, "<Keyboard>/3");
                objectives = actions.AddAction("Objectives", InputActionType.Button, "<Keyboard>/tab");
                jump = actions.AddAction("Jump", InputActionType.Button, "<Keyboard>/space");
                crouch = actions.AddAction("Crouch", InputActionType.Button, "<Keyboard>/leftCtrl");
                highlight = actions.AddAction("Highlight", InputActionType.Button, "<Keyboard>/r");
            }

            actions.Enable();
        }

        private void OnDisable()
        {
            actions?.Disable();
        }

        private void OnDestroy()
        {
            actions?.Dispose();
            actions = null;
        }
    }
}
