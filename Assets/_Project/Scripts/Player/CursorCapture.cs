using UnityEngine;

namespace AquiNoPasoNada.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PrototypeInput))]
    public sealed class CursorCapture : MonoBehaviour, IPlayerControlState
    {
        private PrototypeInput input;
        private bool captured;
        private bool focused = true;
        private bool captureAllowed = true;

        public bool IsCaptured => captured && focused && Cursor.lockState == CursorLockMode.Locked;
        public bool CaptureRequested => captured;
        public System.Action PauseRequested { get; set; }

        private void OnEnable()
        {
            input = GetComponent<PrototypeInput>();
            focused = true;
            captureAllowed = true;
            SetCaptured(true);
        }

        private void Update()
        {
            if(input.ReleaseCursorPressed && PauseRequested!=null) { PauseRequested(); return; }
            if (!captureAllowed)
                return;
            if (input.ReleaseCursorPressed)
                SetCaptured(false);
            else if (focused && input.CaptureCursorPressed && !IsCaptured)
                SetCaptured(true);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            focused = hasFocus;
            if (!hasFocus)
                SetCaptured(false);
        }

        private void OnDisable()
        {
            SetCaptured(false);
        }

        public void SetCaptured(bool value)
        {
            captured = value && captureAllowed;
            Cursor.lockState = captured ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !captured;
        }

        public void SetCaptureAllowed(bool allowed)
        {
            captureAllowed = allowed;
            if (!allowed)
                SetCaptured(false);
        }
    }
}
