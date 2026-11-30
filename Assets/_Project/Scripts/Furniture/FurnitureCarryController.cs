using System;
using AquiNoPasoNada.Player;
using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(200)]
    [RequireComponent(typeof(PlayerActivityState), typeof(PrototypeInput))]
    public sealed class FurnitureCarryController : MonoBehaviour
    {
        [SerializeField] private Camera viewCamera;
        [SerializeField] private Vector3 carryOffset = new Vector3(0.48f, -0.52f, 1.15f);
        [SerializeField, Range(0.1f, 1.2f)] private float carryVisualScale = 0.42f;
        [SerializeField] private Vector3 carryEulerAngles = new Vector3(0f, 180f, 0f);
        [SerializeField] private LayerMask placementMask = Physics.DefaultRaycastLayers;
        [SerializeField] private FurnitureHandlingSettings handlingSettings;
        private readonly RaycastHit[] sightHits = new RaycastHit[32];
        private static readonly Vector3[] assistedSightPoints={new Vector3(0f,.85f,0f),new Vector3(0f,.5f,0f),new Vector3(0f,.25f,0f),new Vector3(-.3f,.75f,0f),new Vector3(.3f,.75f,0f)};
        private PrototypeInput input;
        private PlayerActivityState activity;
        private int startedFrame;
        private float nextHintUpdate;
        private readonly FurnitureDropPlacement dropPlacement=new FurnitureDropPlacement();
        private readonly FurnitureDestinationVisual destinationVisual=new FurnitureDestinationVisual();
        private readonly FurniturePlacementClearance placementClearance=new FurniturePlacementClearance();
        private readonly FurnitureGuidanceTrail guidance=new FurnitureGuidanceTrail();
        private enum PlacementState { Ready, Unavailable, OutOfRange, AimAway, Occluded, Occupied }
        public FurnitureGuidanceTrail Guidance=>guidance;
        public Color DestinationColor=>destinationVisual.Color;
        public event Action Changed;
        public CarryableFurniture Current { get; private set; }
        public bool IsCarrying => Current != null;
        public bool CanBegin => isActiveAndEnabled && Current == null && activity != null && activity.IsCaptured && activity.CanInteract;
        public string Hint { get; private set; } = string.Empty;
        public bool ReadyToPlace=>Current!=null && !activity.GameplayBlocked && activity.IsCaptured && CanPlace(Current);
        public FurnitureHandlingSettings HandlingSettings=>handlingSettings;
        private float upgradedRange,upgradedMargin;
        public float PlacementDistance=>Mathf.Max(handlingSettings.PlacementDistance,upgradedRange);
        public float AimScreenMargin=>Mathf.Max(handlingSettings.AimScreenMargin,upgradedMargin);
        public void SetUpgrade(float distance,float margin) { upgradedRange=distance; upgradedMargin=margin; }
        public bool RestoreCarried(CarryableFurniture furniture)
        {
            if(furniture==null || furniture.IsPlaced || Current!=null) return false;
            placementClearance.Capture(furniture);
            if(!furniture.Begin(viewCamera.transform,carryOffset,carryVisualScale,carryEulerAngles)) return false;
            Current=furniture; destinationVisual.Show(furniture,handlingSettings.DestinationMaterial); activity.SetCarrying(true);
            UpdateGuidance();
            input.ConsumeInteraction(); startedFrame=Time.frameCount; nextHintUpdate=0f; Hint=CarryHint(); Changed?.Invoke(); return true;
        }

        public void Configure(Camera camera)
        {
            viewCamera = camera;
        }

        private void OnEnable()
        {
            input = GetComponent<PrototypeInput>();
            activity = GetComponent<PlayerActivityState>();
            if(handlingSettings==null) handlingSettings=Resources.Load<FurnitureHandlingSettings>("Furniture/TransporteMuebles");
            Current = null;
            Hint = string.Empty;
            if (viewCamera == null || handlingSettings==null || handlingSettings.DestinationMaterial==null)
            {
                Debug.LogError("FurnitureCarryController requiere cámara y configuración de transporte.", this);
                enabled = false;
            }
        }

        public bool TryBegin(CarryableFurniture furniture)
        {
            if (!CanBegin || furniture == null || !furniture.isActiveAndEnabled || furniture.IsPlaced || furniture.Destination == null)
                return false;
            placementClearance.Capture(furniture);
            if (!furniture.Begin(viewCamera.transform, carryOffset, carryVisualScale, carryEulerAngles)) return false;
            Current = furniture;
            input.ConsumeInteraction(); destinationVisual.Show(furniture,handlingSettings.DestinationMaterial);
            startedFrame = Time.frameCount;
            nextHintUpdate=0f;
            activity.SetCarrying(true);
            UpdateGuidance();
            Hint = CarryHint();
            Changed?.Invoke();
            return true;
        }

        private void LateUpdate()
        {
            if (Current != null && activity.IsCaptured && input.InteractPressed)
                ReleaseCurrent();
            if(Current!=null) UpdateGuidance();
            if (Current == null || !activity.IsCaptured || Time.frameCount == startedFrame || Time.unscaledTime<nextHintUpdate)
                return;
            PlacementState state=EvaluatePlacement(Current);
            string hint=state==PlacementState.Ready?"[E] Colocar en su destino":state==PlacementState.OutOfRange?CarryHint():
                state==PlacementState.AimAway?"Mira hacia la silueta · [E] Soltar aquí con físicas":
                state==PlacementState.Occupied?"Destino ocupado: despeja la silueta roja · [E] Soltar aquí con físicas":
                "Acércate por el rastro: hay un obstáculo delante · [E] Soltar aquí con físicas";
            if (hint != Hint)
            {
                Hint = hint;
                Changed?.Invoke();
            }
        }

        public bool ReleaseCurrent()
        {
            if(Current==null || activity.GameplayBlocked || !activity.IsCaptured || Time.frameCount==startedFrame) return false;
            input.ConsumeInteraction();
            if(TryPlaceCurrent()) return true;
            return TryDropCurrent();
        }

        public bool TryDropCurrent()
        {
            if(Current==null || activity.GameplayBlocked || !activity.IsCaptured) return false;
            Physics.SyncTransforms();
            if(!dropPlacement.TryFind(Current,transform,viewCamera,handlingSettings,placementMask,out Vector3 position,out Quaternion rotation,out float floor))
            {
                Hint="No hay espacio seguro para soltar: sepárate de los obstáculos · [E] Reintentar"; nextHintUpdate=Time.unscaledTime+1f; Changed?.Invoke(); return false;
            }
            CarryableFurniture item=Current; Current=null; destinationVisual.Hide(); guidance.Hide();
            Vector3 forward=Vector3.ProjectOnPlane(position-transform.position,Vector3.up).normalized;
            item.Drop(position,rotation,forward,floor,handlingSettings); activity.SetCarrying(false); Hint=string.Empty; Changed?.Invoke(); return true;
        }

        public bool TryPlaceCurrent()
        {
            if (Current == null || activity.GameplayBlocked || !activity.IsCaptured || !CanPlace(Current))
                return false;
            CarryableFurniture item = Current;
            Current = null;
            destinationVisual.Hide();
            guidance.Hide();
            activity.SetCarrying(false);
            Hint = string.Empty;
            item.Place();
            Changed?.Invoke();
            return true;
        }

        private bool CanPlace(CarryableFurniture item)
        {
            return EvaluatePlacement(item)==PlacementState.Ready;
        }

        private PlacementState EvaluatePlacement(CarryableFurniture item)
        {
            Transform target = item.Destination;
            if(target==null || activity.GameplayBlocked || !activity.IsCaptured) return PlacementState.Unavailable;
            if(!WithinPlacementRange(item)) return PlacementState.OutOfRange;
            if(!TryAimAtDestination(item,out Vector3 aimPoint,out _)) return PlacementState.AimAway;
            Physics.SyncTransforms();
            if(!HasClearSight(item,aimPoint) && !HasAssistedSight(item)) return PlacementState.Occluded;
            return placementClearance.IsClear(item,placementMask)?PlacementState.Ready:PlacementState.Occupied;
        }

        private bool HasClearSight(CarryableFurniture item,Vector3 point)
        {
            Vector3 sight=point-viewCamera.transform.position;
            int count=Physics.RaycastNonAlloc(viewCamera.transform.position,sight.normalized,sightHits,Mathf.Max(0f,sight.magnitude-.01f),placementMask,QueryTriggerInteraction.Ignore);
            if(count==sightHits.Length) return false;
            for(int index=0;index<count;index++) if(!AllowedCollider(item,sightHits[index].collider)) return false;
            return true;
        }

        private bool HasAssistedSight(CarryableFurniture item)
        {
            foreach(Vector3 fraction in assistedSightPoints)
            {
                Bounds bounds=placementClearance.LocalBounds;
                Vector3 local=bounds.min+Vector3.Scale(bounds.size,new Vector3(.5f+fraction.x,fraction.y,.5f+fraction.z));
                Vector3 point=item.Destination.position+item.Destination.rotation*local;
                if(HasClearSight(item,point)) return true;
            }
            return false;
        }

        private bool WithinPlacementRange(CarryableFurniture item)
        {
            Vector3 distance=item.Destination.position-transform.position;
            distance.y=0f;
            return distance.sqrMagnitude<=PlacementDistance*PlacementDistance;
        }

        private bool TryAimAtDestination(CarryableFurniture item,out Vector3 point,out bool directAim)
        {
            Transform target=item.Destination;
            Quaternion inverse=Quaternion.Inverse(target.rotation);
            var ray=new Ray(inverse*(viewCamera.transform.position-target.position),inverse*viewCamera.transform.forward);
            var bounds=new Bounds(Vector3.up*(item.PlacementSize.y*.5f),item.PlacementSize);
            var expanded=new Bounds(bounds.center,bounds.size+Vector3.one*(handlingSettings.AimPadding*2f));
            point=default;
            directAim=false;
            if(!FurnitureDestinationAim.IsNear(viewCamera,target,expanded,AimScreenMargin)) return false;
            Vector3 local;
            directAim=bounds.IntersectRay(ray,out float distance);
            if(directAim) local=ray.GetPoint(distance);
            else
            {
                float depth=Mathf.Max(0f,Vector3.Dot(bounds.center-ray.origin,ray.direction));
                local=bounds.ClosestPoint(ray.GetPoint(depth));
            }
            point=target.position+target.rotation*local;
            return true;
        }

        private static bool AllowedCollider(CarryableFurniture item, Collider collider)
        {
            return FurniturePlacementClearance.Allows(item,collider);
        }

        private void UpdateGuidance()
        {
            destinationVisual.SetState(ReadyToPlace,handlingSettings);
            guidance.Tick(Current,transform,activity.IsCaptured && !activity.GameplayBlocked,placementMask,handlingSettings,placementClearance.LocalBounds.max.y);
        }

        private string CarryHint() => Current != null && Current.Stack != null ?
            "Sigue el rastro azul hacia " + Current.Stack.DisplayName + " · " + Current.Stack.Placed + "/" + Current.Stack.Capacity + " · [E] Soltar aquí con físicas" :
            "Sigue el rastro azul hasta la silueta · [E] Soltar aquí con físicas";

        public void Cancel()
        {
            if (Current == null)
                return;
            if (input != null)
                input.ConsumeInteraction();
            CarryableFurniture item = Current;
            Current = null;
            destinationVisual.Hide();
            guidance.Hide();
            item.Restore();
            activity.SetCarrying(false);
            Hint = string.Empty;
            Changed?.Invoke();
        }

        private void OnDisable()
        {
            Cancel();
        }
        private void OnDestroy() { guidance.Dispose(); }
    }
}
