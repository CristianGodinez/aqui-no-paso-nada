using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class RevisionGeometry
    {
        internal const string MaterialRoot = "Assets/_Project/Materials/MissionH3_5";
        private static readonly Dictionary<string, Material> Materials = new Dictionary<string, Material>();
        internal static Material Cream => Material("YesoCalido", new Color(0.83f, 0.79f, 0.66f));
        internal static Material Teal => Material("Petroleo", new Color(0.12f, 0.31f, 0.32f));
        internal static Material Wood => Material("MaderaMiel", new Color(0.43f, 0.26f, 0.13f));
        internal static Material White => Material("Marfil", new Color(0.91f, 0.88f, 0.76f));
        internal static Material Coral => Material("Coral", new Color(0.72f, 0.23f, 0.16f));
        internal static Material Dark => Material("Carbon", new Color(0.045f, 0.065f, 0.07f));
        internal static Material Metal => Material("MetalMate", new Color(0.48f, 0.53f, 0.52f));

        internal static Material Material(string name, Color color)
        {
            if (Materials.TryGetValue(name, out Material cached) && cached != null) return cached;
            string path = MaterialRoot + "/" + name + ".mat";
            Material result = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (result == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) throw new InvalidOperationException("No se encontró URP/Lit.");
                result = new Material(shader) { name = name, color = color };
                result.SetFloat("_Smoothness", 0.18f);
                AssetDatabase.CreateAsset(result, path);
            }
            Materials[name] = result;
            return result;
        }

        internal static Transform Group(string name, Transform parent = null)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            return root.transform;
        }

        internal static GameObject Box(string name, Transform parent, Vector3 position, Vector3 size, Material material, bool solid = true)
        {
            return Shape(PrimitiveType.Cube, name, parent, position, size, material, solid);
        }

        internal static GameObject Cylinder(string name, Transform parent, Vector3 position, Vector3 size, Material material, bool solid = false)
        {
            return Shape(PrimitiveType.Cylinder, name, parent, position, size, material, solid);
        }

        internal static GameObject Shape(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 size, Material material, bool solid = false)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            item.name = name;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = size;
            item.GetComponent<Renderer>().sharedMaterial = material;
            if (!solid) UnityEngine.Object.DestroyImmediate(item.GetComponent<Collider>());
            return item;
        }

        internal static void Label(string name, Transform parent, string value, Vector3 position, Vector2 size,
            float fontSize, Color color, Vector3 rotation = default)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = position;
            root.transform.localRotation = Quaternion.Euler(rotation);
            TextMeshPro text = root.AddComponent<TextMeshPro>();
            text.font = TMP_Settings.defaultFontAsset;
            text.text = value;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.rectTransform.sizeDelta = size;
        }

        internal static void Table(string name, Transform root, Vector3 position, Vector3 size)
        {
            Box(name, root, position, size, Wood);
            foreach (float x in new[] { -1f, 1f })
            foreach (float z in new[] { -1f, 1f })
                Box(name + " · pata", root, new Vector3(position.x + x * (size.x * 0.5f - 0.12f), position.y * 0.5f,
                    position.z + z * (size.z * 0.5f - 0.12f)), new Vector3(0.08f, position.y, 0.08f), Dark);
        }
    }
}
