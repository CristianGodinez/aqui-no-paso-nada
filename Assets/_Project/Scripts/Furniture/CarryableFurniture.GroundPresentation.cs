using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    public sealed partial class CarryableFurniture
    {
        [SerializeField] private Transform groundedVisual;
        [SerializeField] private BoxCollider groundedCollider;
        [SerializeField] private Vector3 groundedVisualBase;
        [SerializeField] private Vector3 groundedColliderBase;
        [SerializeField] private float groundOffset;
        [SerializeField] private float placementGroundOffset;

        internal Vector3 PlacementPresentationOffset => groundedVisual != null && groundedCollider != null
            ? Vector3.up * ((placementGroundOffset - groundOffset) * Mathf.Abs(originalWorldScale.y)) : Vector3.zero;

        private void ApplyGroundPresentation(bool atDestination)
        {
            if (groundedVisual == null || groundedCollider == null) return;
            Vector3 offset = Vector3.up * (atDestination ? placementGroundOffset : groundOffset);
            groundedVisual.localPosition = groundedVisualBase + offset;
            groundedCollider.center = groundedColliderBase + offset;
        }
    }
}
