using System;
using UnityEngine;

namespace AquiNoPasoNada.Interaction
{
    public static class CameraTargeting
    {
        private static readonly Vector2[] SampleOffsets =
        {
            Vector2.right, Vector2.left, Vector2.up, Vector2.down,
            new Vector2(0.7071068f, 0.7071068f), new Vector2(-0.7071068f, 0.7071068f),
            new Vector2(0.7071068f, -0.7071068f), new Vector2(-0.7071068f, -0.7071068f)
        };

        public static bool TryGetHit(Camera camera, float searchDistance, float tolerancePixels, LayerMask mask,
            Func<Collider, bool> isTarget, out RaycastHit hit)
        {
            hit = default;
            if (camera == null || isTarget == null || searchDistance <= 0f)
                return false;
            Vector2 center = camera.pixelRect.center;
            if (TrySample(camera, center, searchDistance, mask, isTarget, out hit))
                return true;
            if (tolerancePixels <= 0f)
                return false;

            float radius = tolerancePixels * Mathf.Max(1f, camera.pixelHeight) / 1080f;
            bool found = false;
            float closest = float.PositiveInfinity;
            foreach (Vector2 offset in SampleOffsets)
            {
                if (!TrySample(camera, center + offset * radius, searchDistance, mask, isTarget, out RaycastHit candidate))
                    continue;
                if (candidate.distance >= closest)
                    continue;
                hit = candidate;
                closest = candidate.distance;
                found = true;
            }
            return found;
        }

        private static bool TrySample(Camera camera, Vector2 screenPosition, float distance, LayerMask mask,
            Func<Collider, bool> isTarget, out RaycastHit hit)
        {
            Ray ray = camera.ScreenPointToRay(screenPosition);
            return Physics.Raycast(ray, out hit, distance, mask, QueryTriggerInteraction.Ignore) && isTarget(hit.collider);
        }
    }
}
