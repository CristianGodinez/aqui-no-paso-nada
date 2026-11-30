using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    public static class LataMeshyInstaller
    {
        private static readonly string[] OldParts={"Lata cuerpo","Lata banda","Lata metal","Anilla de lata","Lata de fiesta","Banda de lata","Tapa de aluminio","Anilla","Vaso rojo","Borde del vaso","Interior vacío","Borde blanco vaso","Interior vaso"};
        [MenuItem("Aqui No Paso Nada/Arte/Integrar latas Meshy en campaña")]
        public static void InstallFromMenu()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            InstallAll();
        }
        public static void InstallForBatch()
        {
            if(!Application.dataPath.Replace('\\','/').Contains("/Logs/Hito4CVerification/")) throw new InvalidOperationException("La integración batch requiere la copia aislada.");
            try { InstallAll(); EditorApplication.Exit(0); }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        public static void RefineForBatch()
        {
            if(!Application.dataPath.Replace('\\','/').Contains("/Logs/Hito4CVerification/")) throw new InvalidOperationException("El ajuste batch requiere la copia aislada.");
            try
            {
                var prefab=PrefabUtility.LoadPrefabContents(LataMeshyAssets.PrefabPath);
                try
                {
                    Transform model=prefab.transform.GetChild(0);
                    string path=AssetDatabase.GetAssetPath(model.GetComponentInChildren<MeshFilter>().sharedMesh);
                    model.localRotation=Quaternion.AngleAxis(LataMeshyAssets.LabelYaw,Vector3.up)*AssetDatabase.LoadAssetAtPath<GameObject>(path).transform.localRotation;
                    model.localPosition=Vector3.zero; Bounds bounds=LaDesveladaAssets.Bounds(prefab); model.localPosition-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
                    PrefabUtility.SaveAsPrefabAsset(prefab,LataMeshyAssets.PrefabPath);
                }
                finally { PrefabUtility.UnloadPrefabContents(prefab); }
                foreach(string name in LataMeshyAssets.Scenes)
                {
                    var scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+name+".unity"); Physics.SyncTransforms();
                    foreach(TrashPickup item in UnityEngine.Object.FindObjectsByType<TrashPickup>(FindObjectsInactive.Include))
                    {
                        Transform visual=item.transform.Find("LataModeloEspecial_Visual"); if(visual==null) continue;
                        PlaceOnSupport(visual,item.transform);
                    }
                    EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar "+name);
                }
                AssetDatabase.SaveAssets(); EditorApplication.Exit(0);
            }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        private static void InstallAll()
        {
            GameObject prefab=LataMeshyAssets.Ensure();
            foreach(string name in LataMeshyAssets.Scenes)
            {
                var scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+name+".unity"); Physics.SyncTransforms();
                int changed=ApplyToLoadedScene(prefab);
                if(changed>0) { EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar "+name); }
                Debug.Log(name+": "+changed+" latas sustituidas.");
            }
            AssetDatabase.SaveAssets();
        }
        public static int ApplyToLoadedScene(GameObject prefab=null)
        {
            if(prefab==null) prefab=LataMeshyAssets.Ensure();
            Transform[] roots=UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).Where(item=>item.name=="Lata cuerpo" || item.name=="Lata de fiesta" || item.name=="Vaso rojo").Select(item=>item.transform.parent).Distinct().OrderBy(item=>item.name).ToArray();
            int changed=0;
            for(int index=0;index<roots.Length;index++)
            {
                Transform root=roots[index]; if(root.Find("LataModeloEspecial_Visual")!=null) continue;
                MeshRenderer[] parts=root.GetComponentsInChildren<MeshRenderer>(true).Where(item=>OldParts.Contains(item.name)).ToArray();
                if(parts.Any(item=>item.isPartOfStaticBatch || !item.enabled && item.shadowCastingMode!=ShadowCastingMode.Off)) throw new InvalidOperationException("Revisar el lote de la lata antes de sustituirla: "+root.name);
                foreach(MeshRenderer part in parts)
                {
                    part.enabled=false; part.shadowCastingMode=ShadowCastingMode.Off;
                    if(PrefabUtility.IsPartOfPrefabInstance(part)) PrefabUtility.RecordPrefabInstancePropertyModifications(part);
                }
                AddVisual(root,index%3==1,prefab); changed++;
            }
            return changed;
        }
        internal static void AddVisual(Transform root,bool lying=false,GameObject prefab=null)
        {
            if(root.Find("LataModeloEspecial_Visual")!=null) return;
            if(prefab==null) prefab=LataMeshyAssets.Ensure();
            Physics.SyncTransforms(); Vector3 scale=root.lossyScale;
            if(Mathf.Min(Mathf.Abs(scale.x),Mathf.Abs(scale.y),Mathf.Abs(scale.z))<.0001f) throw new InvalidOperationException("La lata tiene escala nula: "+root.name);
            var visual=(GameObject)PrefabUtility.InstantiatePrefab(prefab,root); visual.name="LataModeloEspecial_Visual";
            visual.transform.localScale=new Vector3(1f/scale.x,1f/scale.y,1f/scale.z);
            visual.transform.rotation=root.rotation*(lying?Quaternion.Euler(-90f,0f,0f):Quaternion.identity);
            PlaceOnSupport(visual.transform,root);
            foreach(Transform child in visual.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(child.gameObject,0);
            PrefabUtility.RecordPrefabInstancePropertyModifications(visual.transform);
            TrashPickup pickup=root.GetComponent<TrashPickup>();
            if(pickup!=null)
            {
                var data=new SerializedObject(pickup); data.FindProperty("displayName").stringValue="lata"; data.ApplyModifiedPropertiesWithoutUndo();
            }
        }
        private static void PlaceOnSupport(Transform visual,Transform root)
        {
            float lowest=visual.GetComponentsInChildren<MeshFilter>().Min(item=>item.sharedMesh.vertices.Min(vertex=>item.transform.TransformPoint(vertex).y));
            visual.position+=Vector3.up*(Support(root)+.0015f-lowest);
            PrefabUtility.RecordPrefabInstancePropertyModifications(visual);
        }
        public static float Support(Transform root)
        {
            return Physics.RaycastAll(root.position+Vector3.up*.05f,Vector3.down,.6f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                .Where(hit=>hit.normal.y>.8f && !hit.collider.transform.IsChildOf(root) && hit.collider.GetComponentInParent<TrashPickup>()==null && hit.collider.GetComponentInParent<CleanableStain>()==null && hit.point.y<=root.position.y+.03f)
                .Select(hit=>hit.point.y).DefaultIfEmpty(root.position.y).Max();
        }
    }
}
