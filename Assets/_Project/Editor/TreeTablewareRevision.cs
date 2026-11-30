using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Editor
{
    public static class TreeTablewareRevision
    {
        [MenuItem("Aqui No Paso Nada/Arte/Actualizar árbol Meshy y vajilla")]
        public static void ApplyFromMenu()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; ApplyAll();
        }
        public static void ApplyForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try { ApplyAll(); EditorApplication.Exit(0); }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        private static void ApplyAll()
        {
            ShadeTreeAssets.Ensure(); PartyTablewareAssets.RefineCups();
            foreach(string name in ColoniaAssetPipeline.Scenes)
            {
                var scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+name+".unity"); InstallTrees(); PartyTablewareLayout.Apply();
                Physics.SyncTransforms(); EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar "+name);
            }
            AssetDatabase.SaveAssets();
        }
        private static void InstallTrees()
        {
            var scene=SceneManager.GetActiveScene(); if(scene.GetRootGameObjects().Any(item=>item.name=="Árboles Meshy · colonia")) return;
            Transform[] anchors=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include).Where(item=>item.name=="Árbol de patio"||item.name=="Ubicación para árbol con modelo").OrderBy(item=>item.position.x).ThenBy(item=>item.position.z).ToArray();
            Transform root=new GameObject("Árboles Meshy · colonia").transform;
            for(int index=0;index<anchors.Length;index++)
            {
                var tree=(GameObject)PrefabUtility.InstantiatePrefab(ShadeTreeAssets.Ensure(),root); tree.name="Árbol Meshy "+(index+1).ToString("00");
                Vector3 position=anchors[index].position; tree.transform.SetPositionAndRotation(position,Quaternion.Euler(0f,index*53f+17f,0f)); tree.transform.localScale=Vector3.one*(.92f+(index%4)*.05f);
                PrefabUtility.RecordPrefabInstancePropertyModifications(tree.transform);
            }
            Debug.Log(scene.name+": "+anchors.Length+" árboles Meshy compartidos.");
        }
    }
}
