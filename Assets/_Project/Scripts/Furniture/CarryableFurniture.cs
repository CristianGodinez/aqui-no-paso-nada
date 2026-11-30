using System;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Missions;
using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    [DisallowMultipleComponent]
    public sealed partial class CarryableFurniture : MonoBehaviour, IInteractable, IHighlightObjective
    {
        [SerializeField] private string identifier;
        [SerializeField] private string displayName = "silla";
        [SerializeField] private FurnitureCarryController carrier;
        [SerializeField] private Transform destination;
        [SerializeField] private GameObject destinationMarker;
        [SerializeField] private Vector3 placementSize = new Vector3(0.72f, 1.05f, 0.72f);
        [SerializeField] private FurnitureStack stack;
        [SerializeField, HideInInspector] private bool placed;
        private Transform originalParent;
        private Vector3 originalPosition;
        private Quaternion originalRotation;
        private Vector3 originalScale;
        private Vector3 originalWorldScale;
        private Collider[] colliders;
        private bool[] colliderStates;
        private Transform[] parts;
        private int[] layers;
        private bool carried;

        public event Action<CarryableFurniture> Placed;
        public string Identifier => identifier;
        public bool IsPlaced => placed;
        public HighlightKind HighlightKind=>HighlightKind.Furniture;
        public bool HighlightPending=>!placed && isActiveAndEnabled;
        public Transform HighlightRoot=>transform;
        public Texture HighlightMask=>null;
        public Transform Destination => destination;
        public Vector3 PlacementSize => Vector3.Scale(placementSize, carried ? originalWorldScale : transform.lossyScale);
        public FurnitureStack Stack => stack;
        public Transform MarkerTransform => destinationMarker != null ? destinationMarker.transform : null;
        public string Prompt => "[E] Cargar " + displayName;
        public bool CanInteract => isActiveAndEnabled && !placed && !carried && carrier != null && destination != null && carrier.CanBegin && (stack == null || stack.CanAccept(this));

        public void Configure(string id, FurnitureCarryController controller, Transform target, GameObject marker)
        {
            identifier = id;
            carrier = controller;
            destination = target;
            destinationMarker = marker;
        }

        public void ConfigureStack(FurnitureStack targetStack) { stack = targetStack; }

        private void OnEnable()
        {
            ApplyGroundPresentation(placed);
            originalParent = transform.parent;
            originalPosition = transform.position;
            originalRotation = transform.rotation;
            originalScale = transform.localScale;
            originalWorldScale = transform.lossyScale;
            colliders = GetComponentsInChildren<Collider>(true);
            colliderStates = new bool[colliders.Length];
            for (int index = 0; index < colliders.Length; index++)
                colliderStates[index] = colliders[index].enabled;
            parts = GetComponentsInChildren<Transform>(true);
            layers = new int[parts.Length];
            for (int index = 0; index < parts.Length; index++)
                layers[index] = parts[index].gameObject.layer;
            carried = false;
            SetMarker(false);
        }

        public bool Interact()
        {
            return CanInteract && carrier.TryBegin(this);
        }

        internal bool Begin(Transform anchor, Vector3 offset, float scale, Vector3 eulerAngles)
        {
            if (stack != null && !stack.PrepareDestination(this, destination)) return false;
            if(TryGetComponent<FurnitureDropBody>(out var physics)) physics.Freeze();
            originalPosition=transform.position; originalRotation=transform.rotation;
            carried = true;
            foreach (Collider collider in colliders)
                collider.enabled = false;
            foreach (Transform part in parts)
                part.gameObject.layer = 2;
            transform.SetParent(anchor, false);
            transform.localPosition = offset;
            transform.localRotation = Quaternion.Euler(eulerAngles);
            transform.localScale = originalScale * scale;
            SetMarker(true);
            return true;
        }

        internal void Restore()
        {
            transform.SetParent(originalParent, false);
            transform.SetPositionAndRotation(originalPosition, originalRotation);
            RestorePhysicalState();
        }

        internal void Place()
        {
            if (placed || destination == null)
                return;
            transform.SetParent(originalParent, false);
            transform.SetPositionAndRotation(destination.position, destination.rotation);
            ApplyGroundPresentation(true);
            RestorePhysicalState();
            placed = true;
            Placed?.Invoke(this);
        }

        internal void Drop(Vector3 position,Quaternion rotation,Vector3 forward,float floor,FurnitureHandlingSettings settings)
        {
            transform.SetParent(originalParent,false); transform.SetPositionAndRotation(position,rotation); RestorePhysicalState();
            if(!TryGetComponent<FurnitureDropBody>(out var physics)) physics=gameObject.AddComponent<FurnitureDropBody>();
            physics.Release(settings,forward,floor);
        }

        private void RestorePhysicalState()
        {
            if(TryGetComponent<FurnitureDropBody>(out var physics)) physics.Freeze();
            transform.localScale = originalScale;
            for (int index = 0; index < colliders.Length; index++)
                if (colliders[index] != null)
                    colliders[index].enabled = colliderStates[index];
            for (int index = 0; index < parts.Length; index++)
                if (parts[index] != null)
                    parts[index].gameObject.layer = layers[index];
            carried = false;
            SetMarker(false);
        }

        private void SetMarker(bool visible)
        {
            if (destinationMarker != null)
                destinationMarker.SetActive(visible);
        }
    }
}
