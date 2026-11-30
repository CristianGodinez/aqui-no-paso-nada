using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    public static partial class ShadeTreeAssets
    {
        public const string Source="Assets/_Project/Art/Models/Vegetacion/ArbolSombra/Meshy";
        public const string Folder="Assets/_Project/Art/ArbolSombra";
        public const string PrefabPath="Assets/_Project/Prefabs/Colonia/ArbolSombra_Meshy.prefab";
        public const string Work="C:/Proyectos/AquiNoPasoNada/Logs/TreeTableware/";
        public const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/TreeTableware/";
        private static string ModelPath=>AssetDatabase.FindAssets("t:Model",new[]{Source}).Select(AssetDatabase.GUIDToAssetPath).Single();
        public static void InspectForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                Directory.CreateDirectory(Evidence); Directory.CreateDirectory(Work); var model=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath));
                try
                {
                    var filters=model.GetComponentsInChildren<MeshFilter>(); if(filters.Length!=1) throw new InvalidOperationException("Revisar las partes del árbol: "+filters.Length);
                    MeshFilter part=filters[0]; Mesh mesh=part.sharedMesh; Vector3[] points=mesh.vertices,normals=mesh.normals; Vector2[] uv=mesh.uv; int[] triangles=mesh.triangles;
                    using(var writer=new BinaryWriter(File.Create(Work+"Tree.bin")))
                    {
                        writer.Write(points.Length); writer.Write(triangles.Length);
                        for(int index=0;index<points.Length;index++)
                        {
                            Vector3 point=part.transform.TransformPoint(points[index]),normal=part.transform.TransformDirection(normals[index]);
                            foreach(float value in new[]{point.x,point.y,point.z,uv[index].x,uv[index].y,normal.x,normal.y,normal.z}) writer.Write(value);
                        }
                        foreach(int index in triangles) writer.Write(index);
                    }
                    Bounds bounds=RecipientesCampanaRevision.VisualBounds(model);
                    File.WriteAllText(Evidence+"Source.json",JsonUtility.ToJson(new Info{vertices=mesh.vertexCount,triangles=triangles.Length/3,submeshes=mesh.subMeshCount,size=bounds.size},true));
                }
                finally { UnityEngine.Object.DestroyImmediate(model); }
                EditorApplication.Exit(0);
            }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        [Serializable] private sealed class Info { public int vertices,triangles,submeshes; public Vector3 size; }
    }
}
