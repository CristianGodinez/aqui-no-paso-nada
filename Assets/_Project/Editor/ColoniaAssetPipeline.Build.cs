using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    public static partial class ColoniaAssetPipeline
    {
        public static void BuildForBatch()
        {
            RequireCopy();
            try { foreach(string kind in Kinds) EnsureModel(kind); AssetDatabase.SaveAssets(); EditorApplication.Exit(0); }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        public static GameObject EnsureModel(string kind)
        {
            CampaignAssetsBuilder.EnsureFolder(Generated+"/"+kind); CampaignAssetsBuilder.EnsureFolder(Prefabs);
            string prefabPath=Prefabs+"/"+kind+".prefab"; GameObject existing=AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath); if(existing!=null) return existing;
            string meshPath=Generated+"/"+kind+"/Modelo.asset"; Mesh mesh=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            Material original=ModelMaterial(kind);
            if(mesh==null)
            {
                mesh=ReadMesh(kind); if(kind=="CajaRefrescos") SplitGlass(mesh,original.GetTexture("_BaseMap") as Texture2D);
                AssetDatabase.CreateAsset(mesh,meshPath);
            }
            var root=new GameObject(kind);
            try
            {
                var model=new GameObject("Malla aportada · "+kind); model.transform.SetParent(root.transform,false); model.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=model.AddComponent<MeshRenderer>(); renderer.sharedMaterials=kind=="CajaRefrescos"?new[]{original,GlassMaterial()}:new[]{original};
                if(kind=="Vocho") model.transform.localRotation=Quaternion.Euler(0f,90f,0f);
                Bounds bounds=RecipientesCampanaRevision.VisualBounds(root);
                float scale=kind=="Vocho"?4.05f/bounds.size.z:kind=="Block"?.4f/bounds.size.x:kind=="Lavadero"?1.4f/bounds.size.x:
                    (kind=="Ventilador"?1.35f:kind=="CajaRefrescos"?.42f:PartyPropRevision.SnackHeight)/bounds.size.y;
                model.transform.localScale=Vector3.one*scale; bounds=RecipientesCampanaRevision.VisualBounds(root);
                model.transform.localPosition-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z); bounds=RecipientesCampanaRevision.VisualBounds(root);
                if(kind=="Botanas" || kind=="Vocho" || kind=="Lavadero" || kind=="CajaRefrescos")
                {
                    BoxCollider collider=root.AddComponent<BoxCollider>(); collider.center=bounds.center; collider.size=bounds.size;
                    if(kind=="Vocho") { collider.center=Vector3.up*.64f; collider.size=new Vector3(1.58f,1.13f,3.7f); }
                }
                if(kind=="Ventilador")
                {
                    BoxCollider foot=root.AddComponent<BoxCollider>(); foot.center=Vector3.up*.05f; foot.size=new Vector3(.4f,.1f,.4f);
                    BoxCollider pole=root.AddComponent<BoxCollider>(); pole.center=Vector3.up*.55f; pole.size=new Vector3(.08f,1.0f,.08f);
                }
                return PrefabUtility.SaveAsPrefabAsset(root,prefabPath);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }
        private static Mesh ReadMesh(string kind)
        {
            using(var reader=new BinaryReader(File.OpenRead(Work+"Meshes/"+kind+"_Ready.bin")))
            {
                int count=reader.ReadInt32(),indices=reader.ReadInt32(); var points=new Vector3[count]; var normals=new Vector3[count]; var uv=new Vector2[count]; var triangles=new int[indices];
                for(int index=0;index<count;index++)
                {
                    points[index]=new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle()); uv[index]=new Vector2(reader.ReadSingle(),reader.ReadSingle()); normals[index]=new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
                }
                for(int index=0;index<indices;index++) triangles[index]=reader.ReadInt32();
                var mesh=new Mesh{name=kind+" · malla preparada",indexFormat=count>65535?IndexFormat.UInt32:IndexFormat.UInt16};
                mesh.vertices=points; mesh.uv=uv; mesh.normals=normals; mesh.triangles=triangles; mesh.RecalculateBounds(); mesh.RecalculateTangents(); return mesh;
            }
        }
        private static void SplitGlass(Mesh mesh,Texture2D texture)
        {
            string path=AssetDatabase.GetAssetPath(texture); var importer=(TextureImporter)AssetImporter.GetAtPath(path); importer.isReadable=true; importer.SaveAndReimport(); texture=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            try
            {
                var preserved=new List<int>(); var glass=new List<int>(); Vector3[] points=mesh.vertices; Vector2[] uv=mesh.uv; int[] triangles=mesh.triangles; Bounds bounds=mesh.bounds;
                for(int index=0;index<triangles.Length;index+=3)
                {
                    int whites=0; float y=0f;
                    for(int corner=0;corner<3;corner++)
                    {
                        int vertex=triangles[index+corner]; Color color=texture.GetPixelBilinear(uv[vertex].x,uv[vertex].y); y+=points[vertex].y/3f;
                        float maximum=Mathf.Max(color.r,Mathf.Max(color.g,color.b)),minimum=Mathf.Min(color.r,Mathf.Min(color.g,color.b));
                        if(minimum>.45f && maximum-minimum<.22f) whites++;
                    }
                    float height=Mathf.InverseLerp(bounds.min.y,bounds.max.y,y); bool labelBand=height>.29f && height<.59f;
                    List<int> destination=whites==3 && !labelBand?glass:preserved;
                    for(int corner=0;corner<3;corner++) destination.Add(triangles[index+corner]);
                }
                if(glass.Count<100) throw new InvalidOperationException("No se identificaron las superficies de vidrio de la caja.");
                mesh.subMeshCount=2; mesh.SetTriangles(preserved,0); mesh.SetTriangles(glass,1); mesh.RecalculateBounds();
                File.WriteAllText(Evidence+"CajaMateriales.json","{\"triangles\":"+triangles.Length/3+",\"glassTriangles\":"+glass.Count/3+",\"preservedTriangles\":"+preserved.Count/3+",\"sourceTextureUnchanged\":true}");
            }
            finally { importer.isReadable=false; importer.SaveAndReimport(); }
        }
    }
}
