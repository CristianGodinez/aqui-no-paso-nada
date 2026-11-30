using UnityEditor;
using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class XvGeometry
    {
        internal const string MaterialRoot = "Assets/_Project/Materials/LosXV";
        internal static Material Ivory => Paint("MarfilSalon", new Color(.92f, .88f, .77f));
        internal static Material White => Paint("FundaBlanca", new Color(.96f, .94f, .87f));
        internal static Material Rose => Paint("RosaFiestaXV", new Color(.78f, .34f, .46f));
        internal static Material PaleRose => Paint("RosaPared", new Color(.84f, .65f, .62f));
        internal static Material Gold => Paint("DoradoChampan", new Color(.65f, .47f, .22f), .45f);
        internal static Material Tile => Paint("LosetaSalon", new Color(.64f, .54f, .44f));
        internal static Material Dance => Paint("PistaMarfil", new Color(.83f, .77f, .61f), .35f);
        internal static Material Dark => Paint("EquipoCarbon", new Color(.055f, .065f, .08f));
        internal static Material Wood => Paint("TarimaNogal", new Color(.33f, .17f, .11f));
        internal static Material Steel => Paint("AceroCocina", new Color(.48f, .55f, .56f), .5f);
        internal static Material Glass => Paint("CristalAzul", new Color(.25f, .45f, .51f), .65f);
        internal static Material Light => Paint("LuzCalidaXV", new Color(1f, .82f, .46f));

        internal static Material Paint(string name, Color color, float smoothness = .18f)
        {
            string path = MaterialRoot + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            CampaignAssetsBuilder.EnsureFolder(MaterialRoot);
            material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name, color = color };
            material.SetFloat("_Smoothness", smoothness);
            if (name == "LuzCalidaXV")
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 1.3f);
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        internal static GameObject MeshObject(string name, Transform parent, Mesh mesh, Material material)
        {
            Transform item = Group(name, parent);
            item.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            item.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
            return item.gameObject;
        }

        internal static void Flowers(Transform root, Vector3 position, float scale = 1f)
        {
            Transform arrangement=Group("Ubicación para arreglo floral con modelo",root); arrangement.localPosition=position; arrangement.localScale=Vector3.one*scale;
        }

        internal static void BalloonArch(Transform parent, Vector3 position, float radius = 2.4f)
        {
            Transform arch = Group("Arco de globos rosa y marfil", parent);
            arch.localPosition = position;
            foreach(float side in new[]{-1f,1f})
            {
                Cylinder("Base del arco",arch,new Vector3(side*radius,.025f,0f),new Vector3(.35f,.025f,.35f),Gold);
                QuintaGeometry.Beam("Soporte del arco",arch,new Vector3(side*radius,0f,0f),new Vector3(side*radius,.65f,0f),.025f,Gold);
            }
            for (int index = 0; index < 17; index++)
            {
                float angle = index * Mathf.PI / 16f;
                Vector3 point = new Vector3(Mathf.Cos(angle) * radius, .6f + Mathf.Sin(angle) * radius, 0f);
                Shape(PrimitiveType.Sphere, "Globo de XV", arch, point, new Vector3(.45f, .53f, .45f), index % 3 == 0 ? Gold : index % 2 == 0 ? Rose : White);
            }
        }

        internal static void Sign(Transform parent, string name, string text, Vector3 point, Vector2 size, float font = 4f, Vector3 rotation = default)
        {
            Label(name, parent, text, point, size, font, Gold.color, rotation);
        }
    }
}
