using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    internal static class PartyTablewareAssets
    {
        internal const string Folder="Assets/_Project/Art/FiestaRevision";
        internal const string Prefabs="Assets/_Project/Prefabs/Party";
        internal const float PlateDiameter=.38f;
        internal const float CupHeight=.22f;
        internal static GameObject Get(bool cake)
        {
            string path=Prefabs+(cake?"/PlatoPastelYVaso_Visual.prefab":"/VajillaBanquete_Visual.prefab");
            GameObject existing=AssetDatabase.LoadAssetAtPath<GameObject>(path); if(existing!=null) return existing;
            CampaignAssetsBuilder.EnsureFolder(Folder); CampaignAssetsBuilder.EnsureFolder(Prefabs);
            var root=new GameObject(cake?"PlatoPastelYVaso_Visual":"VajillaBanquete_Visual");
            try
            {
                Add(root.transform,"Plato con borde y cavidad",Lathe("Plato",new[]{new Vector2(0f,0f),new Vector2(.082f,0f),new Vector2(.105f,.003f),new Vector2(.133f,.013f),new Vector2(.142f,.021f),new Vector2(.141f,.026f),new Vector2(.135f,.026f),new Vector2(.112f,.012f),new Vector2(.082f,.006f),new Vector2(0f,.006f)},48),Material("Loza marfil",new Color(.92f,.90f,.83f),.38f));
                Material glass=Material("Vaso transparente",new Color(.81f,.90f,.92f,.22f),.86f);
                glass.SetFloat("_Surface",1f); glass.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha); glass.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha); glass.SetFloat("_ZWrite",0f); glass.SetOverrideTag("RenderType","Transparent"); glass.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); glass.renderQueue=3000; EditorUtility.SetDirty(glass);
                var cup=Add(root.transform,"Vaso hueco de plástico",Lathe("VasoHueco",new[]{new Vector2(0f,0f),new Vector2(.024f,0f),new Vector2(.026f,.003f),new Vector2(.034f,.112f),new Vector2(.034f,.122f),new Vector2(.032f,.122f),new Vector2(.0315f,.112f),new Vector2(.024f,.008f),new Vector2(0f,.008f)},40),glass);
                cup.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off; cup.transform.localPosition=new Vector3(.17f,0f,.105f);
                if(cake)
                {
                    cup.transform.localRotation=Quaternion.Euler(0f,-22f,-82f); Bounds bounds=RecipientesCampanaRevision.VisualBounds(cup); cup.transform.position+=Vector3.up*(.001f-bounds.min.y);
                    var slice=Add(root.transform,"Rebanada con capas",Slice(),CakeMaterial()); slice.transform.localPosition=new Vector3(-.04f,.009f,-.035f); slice.transform.localRotation=Quaternion.Euler(0f,15f,0f);
                }
                return PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }
        internal static void RefineCups()
        {
            foreach(bool cake in new[]{false,true})
            {
                string path=AssetDatabase.GetAssetPath(Get(cake)); GameObject root=PrefabUtility.LoadPrefabContents(path);
                try
                {
                    root.transform.Find("Plato con borde y cavidad").localScale=Vector3.one*(PlateDiameter/.284f);
                    Transform cup=root.transform.Find("Vaso hueco de plástico"); cup.localScale=Vector3.one*(CupHeight/.122f); cup.localPosition=new Vector3(.27f,0f,.17f); cup.localRotation=cake?Quaternion.Euler(0f,-22f,-84f):Quaternion.identity;
                    Material glass=cup.GetComponent<Renderer>().sharedMaterial; glass.color=new Color(.81f,.90f,.92f,.28f); EditorUtility.SetDirty(glass);
                    Transform slice=root.transform.Find("Rebanada con capas"); if(slice!=null) slice.localPosition=new Vector3(-.04f,.011f,-.035f);
                    Bounds bounds=RecipientesCampanaRevision.VisualBounds(cup.gameObject); cup.position+=Vector3.up*(.001f-bounds.min.y); PrefabUtility.SaveAsPrefabAsset(root,path);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
        }
        private static GameObject Add(Transform parent,string name,Mesh mesh,Material material)
        {
            var root=new GameObject(name); root.transform.SetParent(parent,false); root.AddComponent<MeshFilter>().sharedMesh=mesh; root.AddComponent<MeshRenderer>().sharedMaterial=material; return root;
        }
        private static Material Material(string name,Color color,float smooth)
        {
            string path=Folder+"/"+name+".mat"; Material existing=AssetDatabase.LoadAssetAtPath<Material>(path); if(existing!=null) return existing;
            var material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name,color=color}; material.SetFloat("_Smoothness",smooth); AssetDatabase.CreateAsset(material,path); return material;
        }
        private static Material CakeMaterial()
        {
            Material material=Material("Pastel con crema y bizcocho",Color.white,.12f); if(material.GetTexture("_BaseMap")!=null) return material;
            string path=Folder+"/CapasPastel.png"; var image=new Texture2D(128,128,TextureFormat.RGB24,false); var colors=new Color[128*128];
            for(int y=0;y<128;y++) for(int x=0;x<128;x++)
            {
                float t=y/127f; bool cream=t>.80f||t>.32f&&t<.47f; Color color=cream?new Color(.95f,.91f,.78f):new Color(.69f,.47f,.26f);
                float noise=Mathf.Repeat(Mathf.Sin(x*73.2f+y*29.8f)*31847f,1f); colors[y*128+x]=color*(cream?.94f+noise*.06f:.73f+noise*.27f);
            }
            image.SetPixels(colors); image.Apply(); File.WriteAllBytes(path,image.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(image); AssetDatabase.ImportAsset(path);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path); importer.wrapMode=TextureWrapMode.Clamp; importer.SaveAndReimport(); material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(path)); EditorUtility.SetDirty(material); return material;
        }
        private static Mesh Lathe(string name,Vector2[] profile,int sides)
        {
            string path=Folder+"/"+name+".asset"; Mesh existing=AssetDatabase.LoadAssetAtPath<Mesh>(path); if(existing!=null) return existing;
            var points=new Vector3[(sides+1)*profile.Length]; var normals=new Vector3[points.Length]; var uv=new Vector2[points.Length]; var indices=new int[sides*(profile.Length-1)*6]; int cursor=0;
            for(int side=0;side<=sides;side++) for(int row=0;row<profile.Length;row++)
            {
                float angle=side*Mathf.PI*2f/sides; int index=side*profile.Length+row; Vector2 edge=(profile[Mathf.Min(row+1,profile.Length-1)]-profile[Mathf.Max(0,row-1)]).normalized;
                points[index]=new Vector3(Mathf.Cos(angle)*profile[row].x,profile[row].y,Mathf.Sin(angle)*profile[row].x); normals[index]=new Vector3(Mathf.Cos(angle)*edge.y,-edge.x,Mathf.Sin(angle)*edge.y); uv[index]=new Vector2(side/(float)sides,row/(float)(profile.Length-1));
                if(side==sides||row==profile.Length-1) continue; int a=index,b=index+profile.Length,c=index+1,d=b+1;
                foreach(int vertex in new[]{a,c,b,b,c,d}) indices[cursor++]=vertex;
            }
            var mesh=new Mesh{name=name}; mesh.vertices=points; mesh.normals=normals; mesh.uv=uv; mesh.triangles=indices; mesh.RecalculateBounds(); mesh.RecalculateTangents(); AssetDatabase.CreateAsset(mesh,path); return mesh;
        }
        private static Mesh Slice()
        {
            string path=Folder+"/Rebanada.asset"; Mesh existing=AssetDatabase.LoadAssetAtPath<Mesh>(path); if(existing!=null) return existing;
            Vector2[] polygon=new[]{Vector2.zero}.Concat(Enumerable.Range(0,9).Select(index=>new Vector2(Mathf.Cos((index*10f-40f)*Mathf.Deg2Rad),Mathf.Sin((index*10f-40f)*Mathf.Deg2Rad))*.13f)).ToArray();
            var points=new System.Collections.Generic.List<Vector3>(); var uv=new System.Collections.Generic.List<Vector2>(); var triangles=new System.Collections.Generic.List<int>();
            for(int face=0;face<2;face++)
            {
                int start=points.Count; float y=face==0?.082f:0f;
                foreach(Vector2 point in polygon) { points.Add(new Vector3(point.x,y,point.y)); uv.Add(new Vector2(point.x/.13f,face==0?.98f:.02f)); }
                for(int index=1;index<polygon.Length-1;index++) triangles.AddRange(face==0?new[]{start,start+index+1,start+index}:new[]{start,start+index,start+index+1});
            }
            for(int index=0;index<polygon.Length;index++)
            {
                Vector2 a=polygon[index],b=polygon[(index+1)%polygon.Length]; int start=points.Count;
                points.AddRange(new[]{new Vector3(a.x,0f,a.y),new Vector3(a.x,.082f,a.y),new Vector3(b.x,.082f,b.y),new Vector3(b.x,0f,b.y)}); uv.AddRange(new[]{new Vector2(0,0),new Vector2(0,1),new Vector2(1,1),new Vector2(1,0)}); triangles.AddRange(new[]{start,start+1,start+2,start,start+2,start+3});
            }
            var mesh=new Mesh{name="Rebanada triangular con capas"}; mesh.SetVertices(points); mesh.SetUVs(0,uv); mesh.SetTriangles(triangles,0); mesh.RecalculateNormals(); mesh.RecalculateBounds(); mesh.RecalculateTangents(); AssetDatabase.CreateAsset(mesh,path); return mesh;
        }
    }
}
