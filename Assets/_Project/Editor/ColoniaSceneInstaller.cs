using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Editor
{
    public static partial class ColoniaSceneInstaller
    {
        private static readonly HashSet<Material> Affected=new HashSet<Material>();
        private static Transform art,models;
        [MenuItem("Aqui No Paso Nada/Arte/Integrar revisión de colonia y HUD")]
        public static void InstallFromMenu()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Install();
        }
        public static void InstallForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try { Install(); EditorApplication.Exit(0); }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        private static void Install()
        {
            foreach(string name in ColoniaAssetPipeline.Scenes)
            {
                Scene scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+name+".unity");
                if(scene.GetRootGameObjects().Any(item=>item.name=="Dirección visual de colonia")) { Debug.Log(name+": se conserva la revisión existente."); continue; }
                Affected.Clear(); Transform root=RevisionGeometry.Group("Dirección visual de colonia"); art=RevisionGeometry.Group("Arquitectura y acabados",root); models=RevisionGeometry.Group("Modelos aportados",root);
                Transform world=scene.GetRootGameObjects().First(item=>item.name.StartsWith(name==ColoniaAssetPipeline.Scenes[0]?"Departamento revisado":name==ColoniaAssetPipeline.Scenes[1]?"Quinta mexicana":"Salón Los XV")).transform;
                if(name==ColoniaAssetPipeline.Scenes[0]) Apartment(world); else if(name==ColoniaAssetPipeline.Scenes[1]) Quinta(world); else Salon(world);
                Physics.SyncTransforms(); Snacks(); PartyPropRevision.ApplyToLoadedScene();
                MissionHud hud=UnityEngine.Object.FindAnyObjectByType<MissionHud>(); var settings=new SerializedObject(hud); settings.FindProperty("compactPresentation").boolValue=true; settings.ApplyModifiedPropertiesWithoutUndo();
                if(name!=ColoniaAssetPipeline.Scenes[0] && Affected.Count>0) EnvironmentMeshBaker.RebuildMaterials(world,Affected.ToArray());
                EnvironmentMeshBaker.Bake(art,ColoniaAssetPipeline.Generated+"/Escenarios/"+name);
                PresentationCleanup.ApplyToLoadedScene();
                EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar "+name);
            }
            AssetDatabase.SaveAssets();
        }
        private static void Hide(MeshRenderer renderer,bool batched=true)
        {
            if(renderer==null) return;
            if(batched && renderer.sharedMaterial!=null && renderer.shadowCastingMode!=ShadowCastingMode.Off) Affected.Add(renderer.sharedMaterial);
            renderer.enabled=false; renderer.shadowCastingMode=ShadowCastingMode.Off;
            if(PrefabUtility.IsPartOfPrefabInstance(renderer)) PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
        }
        private static void Reface(MeshRenderer renderer,Material material,bool batched=true)
        {
            var copy=new GameObject("Acabado · "+renderer.name); copy.transform.SetParent(art,false); copy.transform.SetPositionAndRotation(renderer.transform.position,renderer.transform.rotation); copy.transform.localScale=renderer.transform.lossyScale;
            copy.AddComponent<MeshFilter>().sharedMesh=renderer.GetComponent<MeshFilter>().sharedMesh; copy.AddComponent<MeshRenderer>().sharedMaterial=material; Hide(renderer,batched);
        }
        private static GameObject Model(string kind,Vector3 position,float yaw=0f)
        {
            var result=(GameObject)PrefabUtility.InstantiatePrefab(ColoniaAssetPipeline.EnsureModel(kind),models); result.transform.SetPositionAndRotation(position,Quaternion.Euler(0f,yaw,0f)); PrefabUtility.RecordPrefabInstancePropertyModifications(result.transform); return result;
        }
        private static Material Paint(string name,Color color,float smooth=.08f,bool porous=false,bool tile=false)=>ColoniaSurfaceAssets.Paint(name,color,smooth,porous,tile);
        private static void Snacks()
        {
            GameObject prefab=ColoniaAssetPipeline.EnsureModel("Botanas"); TrashPickup[] selected=ColoniaAssetPipeline.Snacks();
            if(selected.Length!=3) throw new InvalidOperationException("Cada contrato requiere tres grupos existentes para las bolsas de papas.");
            for(int index=0;index<selected.Length;index++)
            {
                TrashPickup pickup=selected[index];
                foreach(Transform child in pickup.transform)
                {
                    if(child.name.Contains("Confeti recogible")) continue;
                    foreach(Renderer renderer in child.GetComponentsInChildren<Renderer>(true)) { renderer.enabled=false; renderer.shadowCastingMode=ShadowCastingMode.Off; }
                }
                var visual=(GameObject)PrefabUtility.InstantiatePrefab(prefab,pickup.transform); visual.name="BolsaPapas_Visual";
                Vector3 scale=pickup.transform.lossyScale; visual.transform.localScale=new Vector3(1f/scale.x,1f/scale.y,1f/scale.z);
                visual.transform.rotation=pickup.transform.rotation*Quaternion.Euler(index==1?-90f:0f,index*23f,index==2?8f:0f);
                Bounds bounds=RecipientesCampanaRevision.VisualBounds(visual); visual.transform.position+=Vector3.up*(LataMeshyInstaller.Support(pickup.transform)+.003f-bounds.min.y);
                PrefabUtility.RecordPrefabInstancePropertyModifications(visual.transform);
                var data=new SerializedObject(pickup); data.FindProperty("displayName").stringValue="bolsa de papas"; data.ApplyModifiedPropertiesWithoutUndo();
            }
        }
        private static void Sign(string name,string text,Vector3 position,Vector2 size,float font,Color color,Vector3 angles=default)
        {
            RevisionGeometry.Label(name,art,text,position,size,font,color,angles);
        }
    }
}
