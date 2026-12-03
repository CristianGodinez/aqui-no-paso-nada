using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    public static class PlaytestArtAssets
    {
        public const string AudioPath="Assets/_Project/Resources/Audio/FlowerbedFields.wav";
        public const string PaperPath="Assets/_Project/Prefabs/Party/CartelUsado_Visual.prefab";
        public static void PrepareForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                var audio=(AudioImporter)AssetImporter.GetAtPath(AudioPath);
                var sample=audio.defaultSampleSettings; sample.loadType=AudioClipLoadType.Streaming; sample.compressionFormat=AudioCompressionFormat.Vorbis; sample.quality=.7f;
                audio.defaultSampleSettings=sample; audio.loadInBackground=true; audio.SaveAndReimport(); EnsurePaper();
                var scene=EditorSceneManager.OpenScene(XvSceneGenerator.ScenePath); RestoreCollectiblePosters(); EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets(); EditorApplication.Exit(0);
            }
            catch(Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }
        public static void RestoreCollectiblePosters()
        {
            foreach(var item in UnityEngine.Object.FindObjectsByType<TrashPickup>())
            {
                TextMeshPro text=item.GetComponentInChildren<TextMeshPro>(true);
                if(text==null||item.transform.Find("Papel recogible visible")!=null) continue;
                if(item.GetComponentsInChildren<Renderer>().Any(part=>part.enabled&&part.gameObject.activeInHierarchy)) continue;
                var collider=item.GetComponent<BoxCollider>(); Vector3 center=collider.bounds.center;
                var visual=(GameObject)PrefabUtility.InstantiatePrefab(EnsurePaper(),item.transform); visual.name="Papel recogible visible";
                visual.transform.SetPositionAndRotation(center,text.transform.rotation);
                Vector3[] points=visual.GetComponent<MeshFilter>().sharedMesh.vertices.Select(vertex=>item.transform.InverseTransformPoint(visual.transform.TransformPoint(vertex))).ToArray();
                var bounds=new Bounds(points[0],Vector3.zero); foreach(Vector3 point in points) bounds.Encapsulate(point);
                collider.center=bounds.center; collider.size=Vector3.Max(bounds.size,Vector3.one*.025f);
                var data=new SerializedObject(item); data.FindProperty("interactionAnchor").objectReferenceValue=visual.transform; data.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.RecordPrefabInstancePropertyModifications(visual.transform);
            }
        }
        private static GameObject EnsurePaper()
        {
            var existing=AssetDatabase.LoadAssetAtPath<GameObject>(PaperPath); if(existing!=null) return existing;
            const string folder="Assets/_Project/Art/FiestaRevision";
            var material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="Papel crema usado",color=new Color(.80f,.74f,.60f)};
            material.SetFloat("_Cull",(float)CullMode.Off); material.SetFloat("_Smoothness",.08f); material.doubleSidedGI=true;
            AssetDatabase.CreateAsset(material,folder+"/PapelUsado.mat");
            var mesh=new Mesh{name="Papel plegado sin texto"};
            mesh.vertices=new[]{new Vector3(-.28f,-.18f,0f),new Vector3(0f,-.19f,-.025f),new Vector3(.27f,-.17f,.015f),new Vector3(-.27f,.18f,.015f),new Vector3(0f,.17f,-.02f),new Vector3(.28f,.19f,0f)};
            mesh.triangles=new[]{0,3,1,1,3,4,1,4,2,2,4,5}; mesh.uv=new[]{Vector2.zero,new Vector2(.5f,0f),Vector2.right,Vector2.up,new Vector2(.5f,1f),Vector2.one}; mesh.RecalculateNormals(); mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh,folder+"/PapelPlegado.asset");
            var root=new GameObject("CartelUsado_Visual"); root.AddComponent<MeshFilter>().sharedMesh=mesh; root.AddComponent<MeshRenderer>().sharedMaterial=material;
            try { return PrefabUtility.SaveAsPrefabAsset(root,PaperPath); } finally { UnityEngine.Object.DestroyImmediate(root); }
        }
    }
}
