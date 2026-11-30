using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Tools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    public static class UsabilityRevision
    {
        public const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/UsabilityRevision/";
        public static void ApplyForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                Directory.CreateDirectory(Evidence); var changed=new HashSet<string>();
                UsabilityAudioAssets.Ensure(); changed.Add(UsabilityAudioAssets.SpongePath); changed.Add(UsabilityAudioAssets.MopPath);
                AssignLoop("Sponge",UsabilityAudioAssets.SpongePath,changed); AssignLoop("Mop",UsabilityAudioAssets.MopPath,changed);
                const string settingsPath="Assets/_Project/Resources/Furniture/TransporteMuebles.asset";
                var settings=new SerializedObject(AssetDatabase.LoadMainAssetAtPath(settingsPath));
                settings.FindProperty("aimPadding").floatValue=.25f; settings.FindProperty("aimScreenMargin").floatValue=.18f;
                const string materialPath="Assets/_Project/Materials/Furniture/RastroMuebles.mat";
                Material material=AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                if(material==null)
                {
                    material=new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name="Rastro azul de muebles" };
                    material.SetColor("_BaseColor",new Color(.08f,.78f,1f,1f)); material.SetFloat("_Cull",0f);
                    AssetDatabase.CreateAsset(material,materialPath);
                }
                settings.FindProperty("guidanceMaterial").objectReferenceValue=material; settings.ApplyModifiedPropertiesWithoutUndo(); changed.Add(settingsPath); changed.Add(materialPath);
                foreach(string name in ColoniaAssetPipeline.Scenes)
                {
                    var scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+name+".unity");
                    if(name=="Hito4B_RevisionQuinta")
                    {
                        Transform firm=scene.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).Single(item=>item.name=="Firme de patio y pasos");
                        Vector3 position=firm.localPosition,size=firm.localScale; position.z=.025f; size.z=9.05f; firm.localPosition=position; firm.localScale=size;
                        Material floor=firm.GetComponent<MeshRenderer>().sharedMaterial;
                        Transform root=firm.transform.parent;
                        if(EnvironmentMeshBaker.RebuildMaterials(root,floor))
                            changed.Add(AssetDatabase.GetAssetPath(root.GetComponentsInChildren<MeshRenderer>(true).Single(item=>item.name=="Geometría agrupada · "+floor.name).GetComponent<MeshFilter>().sharedMesh));
                    }
                    foreach(string asset in PresentationCleanup.ApplyToLoadedScene()) changed.Add(asset);
                    EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new IOException(scene.path);
                    changed.Add(scene.path);
                }
                AssetDatabase.SaveAssets();
                File.WriteAllText(Evidence+"Changed.json",JsonUtility.ToJson(new Changes {paths=changed.OrderBy(item=>item).ToArray()},true));
                EditorApplication.Exit(0);
            }
            catch(Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }
        private static void AssignLoop(string name,string path,HashSet<string> changed)
        {
            string target="Assets/_Project/ScriptableObjects/Tools/"+name+".asset";
            var data=new SerializedObject(AssetDatabase.LoadAssetAtPath<ToolDefinition>(target)); data.FindProperty("cleaningLoop").objectReferenceValue=AssetDatabase.LoadAssetAtPath<AudioClip>(path); data.ApplyModifiedPropertiesWithoutUndo(); changed.Add(target);
        }
        [Serializable] private sealed class Changes { public string[] paths; }
    }
}
