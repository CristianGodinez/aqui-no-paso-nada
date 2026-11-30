using UnityEditor;
using UnityEngine;
using static AquiNoPasoNada.Editor.RevisionGeometry;
using G = AquiNoPasoNada.Editor.CarnitaGeometry;

namespace AquiNoPasoNada.Editor
{
    internal static class QuintaGeometry
    {
        internal const string MaterialsRoot = "Assets/_Project/Materials/Quinta";
        internal static Material Concrete => Paint("Concreto", new Color(.49f,.48f,.43f));
        internal static Material Stucco => Paint("AplanadoCal", new Color(.80f,.72f,.54f));
        internal static Material Ochre => Paint("Ocre", new Color(.76f,.48f,.25f));
        internal static Material Rose => Paint("RosaQuemado", new Color(.64f,.33f,.28f));
        internal static Material Grass => Paint("Pasto", new Color(.27f,.37f,.18f));
        internal static Material Leaves => Paint("Follaje", new Color(.19f,.31f,.13f));
        internal static Material Asphalt => Paint("Asfalto", new Color(.20f,.22f,.22f));
        internal static Material Glass => Paint("VidrioSellado", new Color(.26f,.42f,.45f));
        internal static Material Earth => Paint("Terreno", new Color(.42f,.38f,.27f));

        internal static Material Paint(string name, Color color)
        {
            string path = MaterialsRoot + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name, color = color };
            material.SetFloat("_Smoothness", .12f); AssetDatabase.CreateAsset(material,path); return material;
        }

        internal static void Beam(string name, Transform parent, Vector3 from, Vector3 to, float width, Material material)
        {
            GameObject beam = Box(name,parent,(from+to)*.5f,new Vector3(width,(to-from).magnitude,width),material,false);
            beam.transform.localRotation = Quaternion.FromToRotation(Vector3.up,to-from);
        }

        internal static void Tree(Transform root, Vector3 position, float height = 4f)
        {
            GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(ShadeTreeAssets.PrefabPath);
            if(prefab==null) { Transform marker=Group("Ubicación para árbol con modelo",root); marker.localPosition=position; return; }
            var tree=(GameObject)PrefabUtility.InstantiatePrefab(prefab,root); tree.name="Árbol de sombra Meshy"; tree.transform.localPosition=position; tree.transform.localScale=Vector3.one*(height/5f);
            PrefabUtility.RecordPrefabInstancePropertyModifications(tree.transform);
        }

        internal static void Pot(Transform root, Vector3 position)
        {
            Cylinder("Maceta de barro",root,position+Vector3.up*.24f,new Vector3(.5f,.24f,.5f),G.Clay,true);
            Cylinder("Borde de maceta",root,position+Vector3.up*.47f,new Vector3(.55f,.045f,.55f),G.Clay);
            Cylinder("Tierra",root,position+Vector3.up*.52f,new Vector3(.45f,.01f,.45f),Earth);
            for(int i=0;i<5;i++)
            {
                float angle=i*72f*Mathf.Deg2Rad;
                Shape(PrimitiveType.Capsule,"Hoja de planta",root,position+new Vector3(Mathf.Cos(angle)*.15f,.79f,Mathf.Sin(angle)*.15f),new Vector3(.12f,.27f,.12f),Leaves);
            }
        }

        internal static void Window(Transform root, Vector3 position, Vector2 size)
        {
            Box("Ventana con marco",root,position,new Vector3(size.x+.18f,size.y+.18f,.12f),G.White);
            Box("Vidrio de ventana",root,position+Vector3.back*.075f,new Vector3(size.x,size.y,.025f),Glass,false);
            for(int i=0;i<7;i++)
                Box("Protección metálica",root,position+new Vector3(-size.x*.44f+i*size.x*.88f/6f,0f,-.12f),new Vector3(.025f,size.y,.035f),G.Dark,false);
            Box("Travesaño de protección",root,position+Vector3.back*.13f,new Vector3(size.x,.035f,.035f),G.Dark,false);
        }

        internal static void Tank(Transform root, Vector3 position)
        {
            Cylinder("Tinaco doméstico",root,position+Vector3.up*.49f,new Vector3(1.05f,.49f,1.05f),G.Dark);
            for(int i=0;i<5;i++) Cylinder("Refuerzo de tinaco",root,position+Vector3.up*(.13f+i*.18f),new Vector3(1.1f,.028f,1.1f),G.Dark);
            Cylinder("Tapa de tinaco",root,position+Vector3.up*1.02f,new Vector3(.65f,.04f,.65f),G.Dark);
            Beam("Tubería de bajada",root,position+new Vector3(.65f,.5f,0f),position+new Vector3(.65f,-2.5f,0f),.055f,G.White);
        }

        internal static void FoldingTable(Transform root, string name, Vector3 center, Vector2 size, Material top)
        {
            Box(name,root,center,new Vector3(size.x,.10f,size.y),top);
            foreach(float x in new[]{-1f,1f})
            {
                Beam("Pata plegable cruzada",root,center+new Vector3(x*(size.x*.5f-.25f),-.05f,-size.y*.35f),
                    new Vector3(center.x+x*(size.x*.5f-.48f),.035f,center.z+size.y*.35f),.06f,G.Steel);
                Beam("Pata plegable cruzada",root,center+new Vector3(x*(size.x*.5f-.25f),-.05f,size.y*.35f),
                    new Vector3(center.x+x*(size.x*.5f-.48f),.035f,center.z-size.y*.35f),.06f,G.Steel);
            }
        }
    }
}
