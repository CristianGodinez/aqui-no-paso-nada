using System.Collections.Generic;
using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    public sealed class FurniturePlacementClearance
    {
        private readonly List<Shape> shapes = new List<Shape>();
        private readonly Collider[] overlaps = new Collider[128];
        public Bounds LocalBounds { get; private set; }

        public void Capture(CarryableFurniture item)
        {
            shapes.Clear();
            Quaternion inverse = Quaternion.Inverse(item.transform.rotation);
            foreach (Collider collider in item.GetComponentsInChildren<Collider>())
            {
                if (!collider.enabled || collider.isTrigger) continue;
                Shape shape;
                if (collider is BoxCollider box)
                    shape = new Shape
                    {
                        center = inverse * (box.transform.TransformPoint(box.center) - item.transform.position),
                        rotation = inverse * box.transform.rotation,
                        half = Vector3.Scale(box.size, Abs(box.transform.lossyScale)) * .5f
                    };
                else
                    shape = new Shape { center = inverse * (collider.bounds.center - item.transform.position), rotation = inverse, half = collider.bounds.extents };
                shape.center += item.PlacementPresentationOffset;
                shapes.Add(shape);
            }
            if (shapes.Count == 0)
                shapes.Add(new Shape { center = Vector3.up * item.PlacementSize.y * .5f, rotation = Quaternion.identity, half = item.PlacementSize * .5f });
            Bounds bounds = new Bounds(shapes[0].center, Vector3.zero);
            foreach (Shape shape in shapes)
            for (int corner = 0; corner < 8; corner++)
                bounds.Encapsulate(shape.center + shape.rotation * Vector3.Scale(shape.half,
                    new Vector3((corner & 1) == 0 ? -1f : 1f, (corner & 2) == 0 ? -1f : 1f, (corner & 4) == 0 ? -1f : 1f)));
            LocalBounds = bounds;
        }

        public bool IsClear(CarryableFurniture item, int mask)
        {
            foreach (Shape shape in shapes)
            {
                Vector3 half = Vector3.Max(Vector3.one * .004f, shape.half - Vector3.one * .012f);
                int count = Physics.OverlapBoxNonAlloc(item.Destination.position + item.Destination.rotation * shape.center,
                    half, overlaps, item.Destination.rotation * shape.rotation, mask, QueryTriggerInteraction.Ignore);
                if (count == overlaps.Length) return false;
                for (int index = 0; index < count; index++)
                    if (!Allows(item, overlaps[index])) return false;
            }
            return true;
        }

        public static bool Allows(CarryableFurniture item, Collider collider)
        {
            if (collider.transform.IsChildOf(item.transform)) return true;
            CarryableFurniture other = collider.GetComponentInParent<CarryableFurniture>();
            return item.Stack != null && other != null && other.IsPlaced && other.Stack == item.Stack;
        }

        private static Vector3 Abs(Vector3 value) => new Vector3(Mathf.Abs(value.x), Mathf.Abs(value.y), Mathf.Abs(value.z));
        private struct Shape { public Vector3 center, half; public Quaternion rotation; }
    }
}
