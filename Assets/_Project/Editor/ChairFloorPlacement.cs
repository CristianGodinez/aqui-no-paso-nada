using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    internal static class ChairFloorPlacement
    {
        internal static bool Align(Transform root) => Align(root, Vector3.one);

        internal static bool Align(Transform root, Vector3 footprintScale)
        {
            float height = SupportHeight(root, footprintScale) + .001f;
            if (Mathf.Abs(root.position.y - height) < .0001f) return false;
            Vector3 position = root.position; position.y = height; root.position = position;
            return true;
        }

        private static float SupportHeight(Transform root, Vector3 footprintScale)
        {
            float height = 0f;
            foreach (float x in new[] { -.24f, .24f })
            foreach (float z in new[] { -.23f, .23f })
                height = Mathf.Max(height, HeightAt(root.TransformPoint(Vector3.Scale(new Vector3(x, 0f, z), footprintScale))));
            return height;
        }

        internal static float HeightAt(Vector3 worldPoint)
        {
            float height = 0f;
            foreach (MeshFilter floor in Object.FindObjectsByType<MeshFilter>())
            {
                if (floor.name.StartsWith("Geometría agrupada", StringComparison.Ordinal) || floor.sharedMesh == null) continue;
                Bounds local = floor.sharedMesh.bounds; Vector3 scale = floor.transform.lossyScale;
                if (Mathf.Abs(Vector3.Dot(floor.transform.up, Vector3.up)) < .999f) continue;
                float top = floor.transform.TransformPoint(local.center).y + local.extents.y * Mathf.Abs(scale.y);
                if (top > .08f || top < 0f || local.size.y * Mathf.Abs(scale.y) > .04f) continue;
                Vector3 point = floor.transform.InverseTransformPoint(worldPoint);
                if (point.x >= local.min.x && point.x <= local.max.x && point.z >= local.min.z && point.z <= local.max.z) height = Mathf.Max(height, top);
            }
            return height;
        }
    }
}
