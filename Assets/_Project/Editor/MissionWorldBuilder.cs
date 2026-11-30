using System;
using AquiNoPasoNada.Cleaning;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    internal static class MissionWorldBuilder
    {
        internal const string MaterialRoot = "Assets/_Project/Materials/MissionH3";

        internal static void CreateApartment()
        {
            var root = new GameObject("Departamento de Beto");
            Material floor = Material("PisoTerracota", new Color(0.5f, 0.27f, 0.14f));
            Material kitchen = Material("PisoCocina", new Color(0.55f, 0.67f, 0.57f));
            Material wall = Material("ParedCrema", new Color(0.88f, 0.72f, 0.48f));
            Material wood = Material("Madera", new Color(0.34f, 0.17f, 0.08f));
            Material sofa = Material("SofaTurquesa", new Color(0.08f, 0.43f, 0.43f));
            Material white = Material("CocinaMarfil", new Color(0.83f, 0.84f, 0.72f));
            Box("Piso sala", root.transform, new Vector3(-3f, -0.15f, 1f), new Vector3(6f, 0.3f, 12f), floor);
            Box("Piso cocina", root.transform, new Vector3(3f, -0.15f, 1f), new Vector3(6f, 0.3f, 12f), kitchen);
            Box("Pared izquierda", root.transform, new Vector3(-6f, 1.6f, 1f), new Vector3(0.2f, 3.2f, 12f), wall);
            Box("Pared derecha", root.transform, new Vector3(6f, 1.6f, 1f), new Vector3(0.2f, 3.2f, 12f), wall);
            Box("Pared fondo", root.transform, new Vector3(0f, 1.6f, 7f), new Vector3(12f, 3.2f, 0.2f), wall);
            Box("Pared entrada", root.transform, new Vector3(0f, 1.6f, -5f), new Vector3(12f, 3.2f, 0.2f), wall);
            Box("Puerta entrada", root.transform, new Vector3(0f, 1.2f, -4.87f), new Vector3(1.4f, 2.4f, 0.12f), wood);
            Box("Recibidor izquierdo", root.transform, new Vector3(-1.6f, 1.4f, -4f), new Vector3(0.15f, 2.8f, 1.8f), wall);
            Box("Recibidor derecho", root.transform, new Vector3(1.6f, 1.4f, -4f), new Vector3(0.15f, 2.8f, 1.8f), wall);
            Box("Separación sala cocina", root.transform, new Vector3(0f, 1.6f, 4.5f), new Vector3(0.16f, 3.2f, 5f), wall);
            Box("Sofá asiento", root.transform, new Vector3(-5.2f, 0.25f, 3f), new Vector3(1f, 0.4f, 2.8f), sofa);
            Box("Sofá respaldo", root.transform, new Vector3(-5.65f, 0.8f, 3f), new Vector3(0.3f, 1.3f, 2.8f), sofa);
            Box("Sofá brazo A", root.transform, new Vector3(-5.2f, 0.6f, 1.5f), new Vector3(1f, 0.5f, 0.25f), sofa);
            Box("Sofá brazo B", root.transform, new Vector3(-5.2f, 0.6f, 4.5f), new Vector3(1f, 0.5f, 0.25f), sofa);
            Table("Mesa de centro", root.transform, new Vector3(-3.2f, 0.62f, 3f), new Vector3(1.6f, 0.14f, 1f), wood);
            Table("Comedor", root.transform, new Vector3(2.6f, 0.83f, 2.5f), new Vector3(2.2f, 0.18f, 1.6f), wood);
            Box("Mueble auxiliar", root.transform, new Vector3(-4.8f, 0.5f, 6f), new Vector3(1.6f, 1f, 0.8f), white);
            Box("Encimera", root.transform, new Vector3(4.9f, 0.5f, 5.2f), new Vector3(1.4f, 1f, 3f), white);
            Box("Refrigerador", root.transform, new Vector3(5.1f, 1f, 3.1f), new Vector3(1.1f, 2f, 0.9f), white);
            Box("Refrigerador separación", root.transform, new Vector3(5.1f, 1.2f, 2.64f), new Vector3(1f, 0.035f, 0.02f), wood);
            Box("Hielera", root.transform, new Vector3(4.7f, 0.3f, -3.4f), new Vector3(1f, 0.6f, 0.6f), sofa);
            Material pink = Material("FiestaRosa", new Color(0.9f, 0.16f, 0.37f));
            for (int index = 0; index < 9; index++)
            {
                GameObject flag = Box("Adorno de fiesta", root.transform, new Vector3(-4.7f + index * 1.15f, 2.7f, -1.9f),
                    new Vector3(0.45f, 0.3f, 0.025f), index % 2 == 0 ? pink : sofa);
                UnityEngine.Object.DestroyImmediate(flag.GetComponent<Collider>());
            }
        }

        private static void Table(string name, Transform parent, Vector3 position, Vector3 size, Material material)
        {
            Box(name, parent, position, size, material);
            foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1f, 1f })
                Box(name + " pata", parent, new Vector3(position.x + x * (size.x * 0.5f - 0.16f), position.y * 0.5f,
                    position.z + z * (size.z * 0.5f - 0.14f)), new Vector3(0.12f, position.y, 0.12f), material);
        }

        internal static GameObject Box(string name, Transform parent, Vector3 position, Vector3 size, Material material)
        {
            GameObject item = GameObject.CreatePrimitive(PrimitiveType.Cube);
            item.name = name;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = size;
            item.GetComponent<Renderer>().sharedMaterial = material;
            return item;
        }

        internal static Material Material(string name, Color color, bool transparent = false)
        {
            string path = MaterialRoot + "/" + name + ".mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
                return existing;
            Shader shader = Shader.Find(transparent ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("Falta un shader URP para la misión.");
            var material = new Material(shader) { name = name, color = color };
            if (transparent)
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0f);
                material.SetFloat("_Cull", (float)CullMode.Off);
                material.SetOverrideTag("RenderType", "Transparent");
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = (int)RenderQueue.Transparent;
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
