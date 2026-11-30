using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    public static partial class ColoniaAssetPipeline
    {
        public const string Source="Assets/_Project/Art/Models/Colonia";
        public const string Generated="Assets/_Project/Art/Colonia";
        public const string Prefabs="Assets/_Project/Prefabs/Colonia";
        public const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/ColoniaHud/";
        public const string Work="C:/Proyectos/AquiNoPasoNada/Logs/ColoniaHud/";
        public static readonly string[] Kinds={"Botanas","Block","Ventilador","CajaRefrescos","Lavadero","Vocho"};
        public static readonly string[] Scenes={"Hito3_5_LaPedaDelViernes","Hito4B_RevisionQuinta","Hito4C_LosXVDeLaDestruccion"};
        public static void InspectForBatch()
        {
            RequireCopy();
            try
            {
                Directory.CreateDirectory(Work+"Meshes"); Directory.CreateDirectory(Evidence);
                var inspection=new Inspection();
                inspection.models=Kinds.Select(kind=>
                {
                    string path=ModelPath(kind); var model=UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
                    try
                    {
                        var filters=model.GetComponentsInChildren<MeshFilter>();
                        if(filters.Length!=1) throw new InvalidOperationException("Revisar las mallas y materiales de "+kind+": "+filters.Length);
                        MeshFilter part=filters[0]; Mesh mesh=part.sharedMesh; Vector3[] vertices=mesh.vertices,normals=mesh.normals; Vector2[] uv=mesh.uv; int[] triangles=mesh.triangles;
                        using(var writer=new BinaryWriter(File.Create(Work+"Meshes/"+kind+".bin")))
                        {
                            writer.Write(vertices.Length); writer.Write(triangles.Length);
                            for(int index=0;index<vertices.Length;index++)
                            {
                                Vector3 point=part.transform.TransformPoint(vertices[index]),normal=part.transform.TransformDirection(normals[index]);
                                writer.Write(point.x); writer.Write(point.y); writer.Write(point.z); writer.Write(uv[index].x); writer.Write(uv[index].y); writer.Write(normal.x); writer.Write(normal.y); writer.Write(normal.z);
                            }
                            foreach(int index in triangles) writer.Write(index);
                        }
                        Bounds bounds=LaDesveladaAssets.Bounds(model);
                        return new ModelInfo{kind=kind,path=path,vertices=mesh.vertexCount,triangles=triangles.Length/3,submeshes=mesh.subMeshCount,size=bounds.size,center=bounds.center};
                    }
                    finally { UnityEngine.Object.DestroyImmediate(model); }
                }).ToArray();
                inspection.scenes=Scenes.Select(name=>
                {
                    var scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+name+".unity");
                    return new SceneInfo{name=name,renderers=scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<MeshRenderer>(true)).Select(item=>new RendererInfo{name=item.name,path=Hierarchy(item.transform),enabled=item.enabled,position=item.transform.position,size=item.bounds.size,material=item.sharedMaterial!=null?item.sharedMaterial.name:"",shadow=item.shadowCastingMode.ToString()}).ToArray(),trash=UnityEngine.Object.FindObjectsByType<TrashPickup>(FindObjectsInactive.Include).OrderBy(item=>item.name).Select(item=>new TrashInfo{name=item.name,id=item.Identifier,position=item.transform.position}).ToArray()};
                }).ToArray();
                File.WriteAllText(Evidence+"Inspection.json",JsonUtility.ToJson(inspection,true)); EditorApplication.Exit(0);
            }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        public static string ModelPath(string kind)=>AssetDatabase.FindAssets("t:Model",new[]{Source+"/"+kind}).Select(AssetDatabase.GUIDToAssetPath).Single();
        public static TrashPickup[] Snacks()
        {
            bool apartment=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name==Scenes[0];
            return UnityEngine.Object.FindObjectsByType<TrashPickup>(FindObjectsInactive.Include).Where(item=>apartment?item.name.Contains("caja")&&!item.name.StartsWith("Residuo 11"):item.name.Contains("restos de comida")).OrderBy(item=>item.name).Take(3).ToArray();
        }
        private static string Hierarchy(Transform value)=>value.parent!=null?Hierarchy(value.parent)+"/"+value.name:value.name;
        internal static void RequireCopy()
        {
            if(!Application.dataPath.Replace('\\','/').Contains("/Logs/Hito4CVerification/")) throw new InvalidOperationException("El modo batch requiere la copia aislada.");
        }
        [Serializable] private sealed class Inspection { public ModelInfo[] models; public SceneInfo[] scenes; }
        [Serializable] private sealed class ModelInfo { public string kind,path; public int vertices,triangles,submeshes; public Vector3 size,center; }
        [Serializable] private sealed class SceneInfo { public string name; public RendererInfo[] renderers; public TrashInfo[] trash; }
        [Serializable] private sealed class RendererInfo { public string name,path,material,shadow; public bool enabled; public Vector3 position,size; }
        [Serializable] private sealed class TrashInfo { public string name,id; public Vector3 position; }
    }
}
