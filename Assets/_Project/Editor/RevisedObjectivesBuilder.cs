using System;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class RevisedObjectivesBuilder
    {
        internal static void Arrange()
        {
            ArrangeTrash();
            ArrangeStains();
            ArrangeChairs();
        }

        private static void ArrangeTrash()
        {
            TrashPickup[] items = UnityEngine.Object.FindObjectsByType<TrashPickup>().OrderBy(item => item.name).ToArray();
            if (items.Length != 16) throw new InvalidOperationException("La escena base debe contener 16 residuos.");
            Vector3[] positions =
            {
                new Vector3(-1.75f, 0.645f, 1.95f), new Vector3(-3.58f, 0.79f, -2.6f),
                new Vector3(-3.65f, 0.55f, 2.4f), new Vector3(2.68f, 0.825f, 0.18f),
                new Vector3(-2.5f, 0.69f, 4.08f), new Vector3(-2.6f, 0.02f, 0.65f),
                new Vector3(2.65f, 0.825f, -0.2f), new Vector3(3f, 0.02f, -1.55f),
                new Vector3(1.1f, 1.025f, 3.95f), new Vector3(3.86f, 1.025f, 2.05f),
                new Vector3(3.83f, 1.07f, 3.7f), new Vector3(2.9f, 0.02f, 2.65f),
                new Vector3(-2.6f, 0.645f, 1.75f), new Vector3(-3.45f, 0.02f, -1.75f),
                new Vector3(0.25f, 0.02f, -2.25f), new Vector3(2.8f, 0.02f, -3.6f)
            };
            int[] boxes = { 2, 6, 10, 13 };
            int[] cups = { 5, 9, 12 };
            int[] bottles = { 0, 3, 8, 14 };
            for (int index = 0; index < items.Length; index++)
            {
                TrashPickup item = items[index];
                item.transform.position = positions[index];
                if (bottles.Contains(index)) continue;
                foreach (Transform child in item.transform.Cast<Transform>().ToArray())
                    UnityEngine.Object.DestroyImmediate(child.gameObject);
                item.transform.localScale = Vector3.one;
                BoxCollider collider = item.GetComponent<BoxCollider>();
                bool pizza = boxes.Contains(index);
                bool cup = cups.Contains(index);
                collider.size = pizza ? new Vector3(0.44f, 0.07f, 0.44f) : cup ? new Vector3(0.17f, 0.22f, 0.17f) : new Vector3(0.15f, 0.24f, 0.15f);
                collider.center = Vector3.up * collider.size.y * 0.5f;
                if (pizza) Pizza(item.transform);
                else if (cup) Cup(item.transform);
                else Can(item.transform);
                item.transform.rotation = Quaternion.Euler(0f, index * 23f % 60f - 30f, 0f);
            }
        }

        private static void Pizza(Transform root)
        {
            Box("Caja pizza cartón", root, new Vector3(0f, 0.027f, 0f), new Vector3(0.43f, 0.054f, 0.43f), Wood, false);
            Box("Tapa de pizza", root, new Vector3(0f, 0.061f, 0f), new Vector3(0.44f, 0.015f, 0.44f), White, false);
            Box("Franja caja", root, new Vector3(0f, 0.071f, 0f), new Vector3(0.44f, 0.002f, 0.19f), Coral, false);
            Label("Pizza para la peda", root, "PIZZA\n2 × 1", new Vector3(0f, 0.075f, 0f), new Vector2(0.4f, 0.33f), 0.75f, Color.white,
                new Vector3(90f, 0f, 0f));
        }

        private static void Cup(Transform root)
        {
            LataMeshyInstaller.AddVisual(root);
        }

        private static void Can(Transform root)
        {
            LataMeshyInstaller.AddVisual(root);
        }

        private static void ArrangeStains()
        {
            CleanableStain[] items = UnityEngine.Object.FindObjectsByType<CleanableStain>().OrderBy(item => item.Identifier).ToArray();
            if (items.Length != 7) throw new InvalidOperationException("La escena base debe contener 7 manchas.");
            Vector3[] positions = { new Vector3(-2.1f, 0.645f, 2.05f), new Vector3(1.99f, 0.825f, 0.1f),
                new Vector3(1.1f, 1.025f, 3.1f), new Vector3(3.85f, 1.025f, 2.85f),
                new Vector3(-1.75f, 0.019f, 0.25f), new Vector3(2.65f, 0.019f, -1.9f), new Vector3(2.25f, 0.019f, 2.55f) };
            Vector2[] sizes = { new Vector2(0.7f, 0.65f), new Vector2(0.55f, 0.65f), new Vector2(0.5f, 0.9f),
                new Vector2(0.6f, 0.8f), new Vector2(1.05f, 0.85f), new Vector2(0.85f, 0.85f), new Vector2(0.9f, 0.95f) };
            for (int index = 0; index < items.Length; index++)
            {
                items[index].transform.position = positions[index];
                items[index].transform.localScale = new Vector3(sizes[index].x, sizes[index].y, 1f);
            }
        }

        private static void ArrangeChairs()
        {
            CarryableFurniture[] items = UnityEngine.Object.FindObjectsByType<CarryableFurniture>().OrderBy(item => item.Identifier).ToArray();
            if (items.Length != 2) throw new InvalidOperationException("La escena base debe contener 2 sillas.");
            Vector3[] starts = { new Vector3(-3.25f, 0f, -0.65f), new Vector3(3.35f, 0f, -2.85f) };
            Vector3[] targets = { new Vector3(1.05f, 0f, 0.05f), new Vector3(2.35f, 0f, -1.08f) };
            for (int index = 0; index < items.Length; index++)
            {
                CarryableFurniture item = items[index];
                item.transform.SetPositionAndRotation(starts[index], Quaternion.Euler(0f, index == 0 ? 25f : -65f, 0f));
                item.Destination.SetPositionAndRotation(targets[index], Quaternion.Euler(0f, index == 0 ? 90f : 0f, 0f));
                foreach (Renderer renderer in item.GetComponentsInChildren<Renderer>())
                    renderer.sharedMaterial = index == 0 ? Coral : Teal;
            }
        }
    }
}
