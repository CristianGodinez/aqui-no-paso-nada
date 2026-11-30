using UnityEngine;

namespace AquiNoPasoNada.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController), typeof(PrototypeInput), typeof(CursorCapture))]
    public sealed partial class FirstPersonController : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField, Min(0.1f)] private float walkSpeed = 4.2f;
        [SerializeField, Min(0.1f)] private float sprintSpeed = 6.6f;
        [SerializeField, Min(0.1f)] private float acceleration = 21.6f;
        [SerializeField, Min(0.001f)] private float mouseSensitivity = 0.1f;
        [SerializeField, Range(1f, 89f)] private float pitchLimit = 80f;
        [SerializeField, Min(0.1f)] private float gravity = 22f;
        [SerializeField, Min(0.1f)] private float jumpHeight = 1.1f;
        [SerializeField, Min(0.1f)] private float crouchedHeight = 1.05f;
        [SerializeField, Min(0.1f)] private float crouchSpeed = 2.6f;
        [SerializeField, Min(0.1f)] private float stanceSmoothness = 12f;
        [SerializeField] private LayerMask standingObstructionMask = Physics.DefaultRaycastLayers;
        [SerializeField] private bool cameraBobbingEnabled = true;
        [SerializeField, Min(0f)] private float verticalBobAmplitude = 0.025f;
        [SerializeField, Min(0f)] private float lateralBobAmplitude = 0.012f;
        [SerializeField, Min(0.1f)] private float walkingBobFrequency = 1.8f;
        [SerializeField, Min(0.1f)] private float cameraMotionSmoothness = 10f;

        private CharacterController character;
        private PrototypeInput input;
        private IPlayerControlState controls;
        private Vector3 horizontalVelocity;
        private float verticalVelocity;
        private float pitch;
        private Vector3 restingCameraPosition;
        private Vector3 cameraMotionOffset;
        private float bobPhase;
        private CharacterStance stance;
        private Transform calibratedPivot;
        public Transform CameraPivot => cameraPivot;
        public bool SprintAllowed { get; set; } = true;
        public float SpeedMultiplier { get; set; }=1f;
        public float Sensitivity { get=>mouseSensitivity; set=>mouseSensitivity=Mathf.Clamp(value,.01f,2f); }
        public bool IsCrouching => stance != null && stance.IsCrouching;

        public void Configure(Transform pivot, IPlayerControlState controlState = null)
        {
            cameraPivot = pivot;
            controls = controlState ?? GetComponent<CursorCapture>();
        }

        private void OnEnable()
        {
            character = GetComponent<CharacterController>();
            input = GetComponent<PrototypeInput>();
            controls = GetComponent<CursorCapture>();
            if (cameraPivot == null)
            {
                Debug.LogError("FirstPersonController requiere un pivote de cámara.", this);
                enabled = false;
                return;
            }

            if (!TryGetComponent<PlayerShadow>(out _))
                gameObject.AddComponent<PlayerShadow>();

            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0f;
            stance ??= new CharacterStance(character);
            pitch = Mathf.DeltaAngle(0f, cameraPivot.localEulerAngles.x);
            if (calibratedPivot != cameraPivot)
            {
                restingCameraPosition = cameraPivot.localPosition;
                calibratedPivot = cameraPivot;
            }
            cameraMotionOffset = Vector3.zero;
            bobPhase = 0f;
        }

        private void OnDisable()
        {
            if (cameraPivot != null)
                cameraPivot.localPosition = restingCameraPosition + Vector3.up * (stance?.CameraHeightOffset ?? 0f);
        }

        private void Update()
        {
            if (!controls.IsCaptured)
            {
                horizontalVelocity = Vector3.zero;
                UpdateCameraMotion(0f);
                return;
            }

            Vector2 look = input.Look * mouseSensitivity;
            pitch = Mathf.Clamp(pitch - look.y, -pitchLimit, pitchLimit);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            transform.Rotate(Vector3.up, look.x, Space.Self);

            Vector2 movement = Vector2.ClampMagnitude(input.Move, 1f);
            bool grounded = character.isGrounded;
            stance.Update(input.CrouchHeld, crouchedHeight, stanceSmoothness, standingObstructionMask, Time.deltaTime);
            bool crouching = input.CrouchHeld || IsCrouching;
            float speed = crouching ? Mathf.Min(crouchSpeed, walkSpeed) :
                input.SprintHeld && SprintAllowed ? sprintSpeed : walkSpeed;
            Vector3 desiredVelocity = (transform.right * movement.x + transform.forward * movement.y) * speed * SpeedMultiplier;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, desiredVelocity, acceleration * Time.deltaTime);

            if (grounded)
            {
                if (verticalVelocity < 0f)
                    verticalVelocity = -2f;
                if (input.JumpPressed && !crouching)
                    verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight);
            }

            verticalVelocity -= gravity * Time.deltaTime;
            CollisionFlags collisions = character.Move((horizontalVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);
            if ((collisions & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
                verticalVelocity = 0f;
            float actualSpeed = new Vector2(character.velocity.x, character.velocity.z).magnitude;
            UpdateCameraMotion(character.isGrounded ? actualSpeed : 0f);
        }

        private void UpdateCameraMotion(float actualSpeed)
        {
            Vector3 targetOffset = Vector3.zero;
            if (cameraBobbingEnabled && actualSpeed > 0.1f)
            {
                float speedRatio = actualSpeed / Mathf.Max(0.1f, walkSpeed);
                bobPhase = Mathf.Repeat(bobPhase + actualSpeed * walkingBobFrequency * Mathf.PI * 2f *
                    Time.deltaTime / Mathf.Max(0.1f, walkSpeed), Mathf.PI * 4f);
                float intensity = Mathf.Clamp(speedRatio, 0f, 1.25f);
                targetOffset = new Vector3(Mathf.Sin(bobPhase * 0.5f) * lateralBobAmplitude,
                    Mathf.Sin(bobPhase) * verticalBobAmplitude, 0f) * intensity;
            }
            else
            {
                bobPhase = 0f;
            }

            float blend = 1f - Mathf.Exp(-cameraMotionSmoothness * Time.deltaTime);
            cameraMotionOffset = Vector3.Lerp(cameraMotionOffset, targetOffset, blend);
            cameraPivot.localPosition = restingCameraPosition + Vector3.up * stance.CameraHeightOffset + cameraMotionOffset;
        }
    }
}
