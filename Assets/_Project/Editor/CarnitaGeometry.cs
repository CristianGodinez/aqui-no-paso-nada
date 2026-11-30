using UnityEditor;
using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class CarnitaGeometry
    {
        internal const string MaterialRoot = "Assets/_Project/Materials/Carnita";
        internal static Material Sand => Paint("PisoArena", new Color(0.63f, 0.49f, 0.34f));
        internal static Material Clay => Paint("Terracota", new Color(0.64f, 0.25f, 0.13f));
        internal static Material Cream => Paint("Yeso", new Color(0.88f, 0.76f, 0.53f));
        internal static Material Teal => Paint("VerdePatio", new Color(0.12f, 0.42f, 0.38f));
        internal static Material White => Paint("PlasticoMarfil", new Color(0.91f, 0.88f, 0.73f));
        internal static Material Yellow => Paint("Mostaza", new Color(0.96f, 0.62f, 0.13f));
        internal static Material Red => Paint("RojoFiesta", new Color(0.78f, 0.17f, 0.12f));
        internal static Material Blue => Paint("AzulHielera", new Color(0.13f, 0.37f, 0.62f));
        internal static Material Dark => Paint("Carbon", new Color(0.045f, 0.055f, 0.052f));
        internal static Material Steel => Paint("Acero", new Color(0.46f, 0.51f, 0.48f));
        internal static Material Wood => Paint("Madera", new Color(0.38f, 0.21f, 0.11f));

        internal static Material Paint(string name, Color color)
        {
            string path = MaterialRoot + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name, color = color };
            material.SetFloat("_Smoothness", 0.18f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        internal static void Table(string name, Transform root, Vector3 position, Vector2 size, Material top)
        {
            Box(name + " · cubierta", root, position, new Vector3(size.x, 0.10f, size.y), top);
            foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1f, 1f })
                Box(name + " · pata", root, new Vector3(position.x + x * (size.x * 0.5f - 0.13f), position.y * 0.5f,
                    position.z + z * (size.y * 0.5f - 0.13f)), new Vector3(0.09f, position.y, 0.09f), Steel);
        }

        internal static void Cooler(Transform root, Vector3 position, Material color)
        {
            Transform item = Group("Hielera con tapa y asas", root); item.localPosition = position;
            Box("Cuerpo aislante", item, new Vector3(0f, 0.28f, 0f), new Vector3(0.85f, 0.56f, 0.6f), color);
            Box("Tapa blanca", item, new Vector3(0f, 0.59f, 0f), new Vector3(0.91f, 0.08f, 0.65f), White);
            foreach (float x in new[] { -0.47f, 0.47f })
                Box("Asa", item, new Vector3(x, 0.37f, 0f), new Vector3(0.08f, 0.08f, 0.29f), White, false);
            Label("Marca de hielera", item, "FRÍO\nY MALAS IDEAS", new Vector3(0f, 0.31f, -0.306f), new Vector2(0.74f, 0.36f), 0.7f, Color.white);
        }

        internal static GameObject Chair(string name, Material color, bool physical)
        {
            Transform root = Group(name); root.gameObject.layer = physical ? 0 : 2;
            Box("Asiento de plástico", root, new Vector3(0f, 0.46f, 0f), new Vector3(0.62f, 0.09f, 0.60f), color, false);
            foreach (float x in new[] { -0.25f, 0.25f })
            {
                Box("Lateral del respaldo", root, new Vector3(x, 0.76f, -0.25f), new Vector3(0.075f, 0.58f, 0.09f), color, false);
                foreach (float z in new[] { -0.23f, 0.23f })
                    Box("Pata abierta", root, new Vector3(x, 0.22f, z), new Vector3(0.07f, 0.44f, 0.07f), color, false);
            }
            Box("Borde superior curvo", root, new Vector3(0f, 1.01f, -0.25f), new Vector3(0.62f, 0.09f, 0.09f), color, false);
            for (int i = -1; i <= 1; i++)
                Box("Lama del respaldo", root, new Vector3(i * 0.13f, 0.77f, -0.25f), new Vector3(0.075f, 0.39f, 0.065f), color, false);
            if (physical)
            {
                BoxCollider body = root.gameObject.AddComponent<BoxCollider>();
                body.center = new Vector3(0f, 0.525f, 0f); body.size = new Vector3(0.72f, 1.05f, 0.72f);
            }
            else foreach (Transform part in root) part.gameObject.layer = 2;
            return root.gameObject;
        }

        internal static void Sign(Transform root, string text, Vector3 position, Vector2 size)
        {
            Box("Cartel pintado", root, position, new Vector3(size.x + 0.12f, size.y + 0.12f, 0.045f), Teal, false);
            Label("Humor del patio", root, text, position + Vector3.back * 0.03f, size, 1.5f, Color.white);
        }
    }
}
