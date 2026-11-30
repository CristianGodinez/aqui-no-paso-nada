using System;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using UnityEngine;

namespace AquiNoPasoNada.Cleaning
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ToolInventory), typeof(PrototypeInput), typeof(CursorCapture))]
    public sealed class ToolCleaningController : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField, Min(0.1f)] private float cleaningDistance = 2.5f;
        [SerializeField] private LayerMask cleaningMask = Physics.DefaultRaycastLayers;
        [SerializeField, Range(0f, 30f)] private float aimTolerancePixels = 12f;
        [SerializeField, Min(0f)] private float proximityHintDistance = 1f;
        private static readonly Func<Collider, bool> TargetFilter = IsCleaningTarget;
        private ToolInventory inventory;
        private PrototypeInput input;
        private IPlayerControlState controls;
        public event Action FocusChanged;
        public event Action<bool, Vector3, Vector3> ContactChanged;
        public CleanableStain FocusedStain { get; private set; }
        public string Context { get; private set; } = string.Empty;
        public bool IsCleaning { get; private set; }
        public bool CanCleanFocusedStain { get; private set; }
        public ToolInventory Inventory => inventory;
        public Camera ViewCamera => viewCamera;
        public Vector3 ContactPoint { get; private set; }
        public Vector3 ContactNormal { get; private set; }=Vector3.up;

        public void Configure(Camera camera, IPlayerControlState controlState = null)
        {
            viewCamera = camera;
            controls = controlState ?? GetComponent<CursorCapture>();
        }

        private void OnEnable()
        {
            inventory = GetComponent<ToolInventory>();
            input = GetComponent<PrototypeInput>();
            controls = GetComponent<CursorCapture>();
            if (viewCamera == null)
            {
                Debug.LogError("ToolCleaningController requiere una cámara.", this);
                enabled = false;
            }
        }

        private void LateUpdate()
        {
            Tick(Time.deltaTime, input.UseToolHeld);
        }

        public void Tick(float deltaTime, bool useHeld)
        {
            CleanableStain target = null;
            string context = string.Empty;
            bool cleaning = false;
            bool canClean = false;
            Vector3 point = Vector3.zero;
            Vector3 normal = Vector3.up;
            ToolDefinition tool = inventory.Selected;
            if (controls != null && controls.IsCaptured && viewCamera != null &&
                CameraTargeting.TryGetHit(viewCamera, cleaningDistance + proximityHintDistance, aimTolerancePixels,
                    cleaningMask, TargetFilter, out RaycastHit hit))
            {
                bool inRange = Vector3.Distance(viewCamera.transform.position, hit.point) <= cleaningDistance;
                target = hit.collider.GetComponentInParent<CleanableStain>();
                ContactPoint=hit.point; ContactNormal=hit.normal;
                if (target != null && !target.IsCompleted)
                {
                    bool correctTool = tool != null && tool.Kind == target.RequiredTool;
                    canClean = correctTool && inRange;
                    context = correctTool ? (inRange ? "Mantén clic izquierdo y frota la mancha" : "Acércate para limpiar") :
                        target.RequiredTool == ToolKind.Sponge ? "Requiere ESPONJA · tecla 2" : "Requiere TRAPEADOR · tecla 3";
                    if (canClean && useHeld && !input.ReleaseCursorPressed)
                    {
                        cleaning = target.TryClean(tool, hit.textureCoord, deltaTime, inventory.CleaningSpeedMultiplier, inventory.CleaningRadiusMultiplier);
                        if(target.IsCompleted) cleaning=false;
                        if (!cleaning && !target.IsCompleted)
                            context = "Zona limpia: mueve la mira hacia la suciedad restante";
                    }
                    point = hit.point;
                    normal = hit.normal;
                }
                else if (hit.collider.GetComponentInParent<TrashPickup>() != null)
                {
                    if (tool == null || tool.Kind != ToolKind.TrashBag)
                        context = "Equipa BOLSA DE BASURA · tecla 1";
                    else if (!inRange)
                        context = "Acércate para recoger la botella";
                }
            }

            if (FocusedStain != target || Context != context || CanCleanFocusedStain != canClean)
            {
                FocusedStain = target;
                Context = context;
                CanCleanFocusedStain = canClean;
                FocusChanged?.Invoke();
            }
            IsCleaning = cleaning;
            ContactChanged?.Invoke(cleaning, point, normal);
        }

        private void OnDisable()
        {
            FocusedStain = null;
            Context = string.Empty;
            IsCleaning = false;
            CanCleanFocusedStain = false;
            FocusChanged?.Invoke();
            ContactChanged?.Invoke(false, Vector3.zero, Vector3.up);
        }

        private static bool IsCleaningTarget(Collider collider)
        {
            return collider.GetComponentInParent<CleanableStain>() != null ||
                collider.GetComponentInParent<IInteractable>() != null;
        }
    }
}
