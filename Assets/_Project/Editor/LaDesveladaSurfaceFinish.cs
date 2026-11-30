using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class LaDesveladaSurfaceFinish
    {
        internal static Vector3 Apply(GameObject root,Material label)
        {
            Vector3 facing=Vector3.zero;
            string path=LaDesveladaAssets.Folder+"/LaDesvelada_VidrioAmbar.mat";
            Material glass=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(glass==null)
            {
                glass=new Material(label){name="La Desvelada · vidrio ámbar"}; glass.SetTexture("_BaseMap",null); glass.SetColor("_BaseColor",new Color(.3f,.135f,.04f,1f)); glass.SetFloat("_Smoothness",.9f); AssetDatabase.CreateAsset(glass,path);
            }
            label.SetFloat("_Smoothness",.4f); label.name="La Desvelada · etiqueta original"; EditorUtility.SetDirty(label);
            Texture2D albedo=label.GetTexture("_BaseMap") as Texture2D; string texturePath=AssetDatabase.GetAssetPath(albedo);
            var importer=(TextureImporter)AssetImporter.GetAtPath(texturePath); importer.isReadable=true; importer.SaveAndReimport(); albedo=AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
            try
            {
                foreach(MeshFilter part in root.GetComponentsInChildren<MeshFilter>())
                {
                    Mesh original=part.sharedMesh;
                    if(AssetDatabase.GetAssetPath(original).StartsWith(LaDesveladaAssets.Folder,StringComparison.Ordinal))
                    {
                        string source=AssetDatabase.FindAssets("t:Model",new[]{LaDesveladaAssets.Source}).Select(AssetDatabase.GUIDToAssetPath).First(item=>item.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase));
                        original=AssetDatabase.LoadAssetAtPath<GameObject>(source).GetComponentInChildren<MeshFilter>().sharedMesh;
                    }
                    string meshPath=LaDesveladaAssets.Folder+"/"+original.name+"_Superficies.asset";
                    Mesh split=AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
                    {
                        Vector2[] uv=original.uv; Vector3[] vertices=original.vertices,normals=original.normals; int[] triangles=original.triangles; var paper=new List<int>(); var amber=new List<int>();
                        Bounds worldBounds=part.GetComponent<Renderer>().bounds;
                        float low=worldBounds.min.y+worldBounds.size.y*.045f,high=worldBounds.min.y+worldBounds.size.y*.56f;
                        for(int index=0;index<triangles.Length;index+=3)
                        {
                            Vector2 a=uv[triangles[index]],b=uv[triangles[index+1]],c=uv[triangles[index+2]];
                            if(!Yellow((a+b+c)/3f)) continue;
                            Vector3 first=part.transform.TransformPoint(vertices[triangles[index]]),second=part.transform.TransformPoint(vertices[triangles[index+1]]),third=part.transform.TransformPoint(vertices[triangles[index+2]]);
                            float height=(first.y+second.y+third.y)/3f; if(height<low || height>high) continue;
                            Vector3 normal=(normals[triangles[index]]+normals[triangles[index+1]]+normals[triangles[index+2]])/3f;
                            facing+=part.transform.TransformDirection(normal).normalized*Vector3.Cross(second-first,third-first).magnitude;
                        }
                        for(int index=0;index<triangles.Length;index+=3)
                        {
                            float y=(part.transform.TransformPoint(vertices[triangles[index]]).y+part.transform.TransformPoint(vertices[triangles[index+1]]).y+part.transform.TransformPoint(vertices[triangles[index+2]]).y)/3f;
                            bool printed=y>=low && y<=high;
                            List<int> output=printed?paper:amber; output.Add(triangles[index]); output.Add(triangles[index+1]); output.Add(triangles[index+2]);
                        }
                        if(paper.Count==0 || amber.Count==0) throw new InvalidOperationException("No se pudo separar etiqueta y vidrio manteniendo la geometría original.");
                        var updated=UnityEngine.Object.Instantiate(original); updated.name="La Desvelada · mismas posiciones, normales y UV"; updated.subMeshCount=2; updated.SetTriangles(amber,0,false); updated.SetTriangles(paper,1,false); updated.RecalculateBounds();
                        if(split==null) { split=updated; AssetDatabase.CreateAsset(split,meshPath); }
                        else { EditorUtility.CopySerialized(updated,split); EditorUtility.SetDirty(split); UnityEngine.Object.DestroyImmediate(updated); }
                    }
                    part.sharedMesh=split; part.GetComponent<MeshRenderer>().sharedMaterials=new[]{glass,label};
                }
            }
            finally { importer.isReadable=false; importer.SaveAndReimport(); }
            return Vector3.ProjectOnPlane(facing,Vector3.up).normalized;
            bool Yellow(Vector2 uv)
            {
                Color color=albedo.GetPixelBilinear(uv.x,uv.y); return color.r>.25f && color.g>.22f && color.g>color.b*1.5f && color.g>color.r*.75f;
            }
        }
    }
}
