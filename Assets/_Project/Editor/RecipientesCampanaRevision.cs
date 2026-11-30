using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    public static class RecipientesCampanaRevision
    {
        [MenuItem("Aqui No Paso Nada/Arte/Actualizar tamaño de latas y botellas")]
        public static void ApplyFromMenu()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Apply();
        }
        public static void ApplyForBatch()
        {
            if(!Application.dataPath.Replace('\\','/').Contains("/Logs/Hito4CVerification/")) throw new InvalidOperationException("Usar la copia aislada para la revisión batch.");
            try { Apply(); EditorApplication.Exit(0); }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        private static void Apply()
        {
            Resize(LataMeshyAssets.PrefabPath,LataMeshyAssets.Height); Resize(LaDesveladaAssets.PrefabPath,LaDesveladaAssets.Height);
            var report=new Report();
            report.scenes=LataMeshyAssets.Scenes.Select(name=>
            {
                var scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+name+".unity"); Physics.SyncTransforms();
                int reds=UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).Count(item=>item.name=="Vaso rojo" && item.enabled);
                int converted=LataMeshyInstaller.ApplyToLoadedScene();
                var pickups=UnityEngine.Object.FindObjectsByType<TrashPickup>(FindObjectsInactive.Include);
                int cans=0,bottles=0;
                foreach(TrashPickup pickup in pickups)
                {
                    Transform visual=pickup.transform.Find("LataModeloEspecial_Visual");
                    if(visual!=null) cans++;
                    else { visual=pickup.transform.Find("LaDesvelada_Visual"); if(visual!=null) bottles++; }
                    if(visual==null) continue;
                    float bottom=VisualBounds(visual.gameObject).min.y;
                    visual.position+=Vector3.up*(LataMeshyInstaller.Support(pickup.transform)+.002f-bottom);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(visual);
                }
                EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar "+name);
                return new SceneInfo{scene=name,redContainers=reds,converted=converted,cans=cans,bottles=bottles};
            }).ToArray();
            AssetDatabase.SaveAssets(); Directory.CreateDirectory("C:/Proyectos/AquiNoPasoNada/Documentation/Verification/RecipientesYMesas");
            File.WriteAllText("C:/Proyectos/AquiNoPasoNada/Documentation/Verification/RecipientesYMesas/Installation.json",JsonUtility.ToJson(report,true));
        }
        private static void Resize(string path,float height)
        {
            var prefab=PrefabUtility.LoadPrefabContents(path);
            try
            {
                Bounds bounds=VisualBounds(prefab); float scale=height/bounds.size.y;
                foreach(Transform child in prefab.transform) { child.localScale*=scale; child.localPosition*=scale; }
                bounds=VisualBounds(prefab);
                foreach(Transform child in prefab.transform) child.localPosition-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
                BoxCollider collider=prefab.GetComponent<BoxCollider>();
                if(collider!=null) { bounds=VisualBounds(prefab); collider.center=bounds.center; collider.size=bounds.size; }
                PrefabUtility.SaveAsPrefabAsset(prefab,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }
        }
        public static Bounds VisualBounds(GameObject root)
        {
            MeshFilter[] filters=root.GetComponentsInChildren<MeshFilter>(true); bool first=true; Bounds bounds=default;
            foreach(MeshFilter filter in filters) foreach(Vector3 vertex in filter.sharedMesh.vertices)
            {
                Vector3 point=filter.transform.TransformPoint(vertex);
                if(first) { bounds=new Bounds(point,Vector3.zero); first=false; } else bounds.Encapsulate(point);
            }
            if(first) throw new InvalidOperationException("El recipiente no tiene malla: "+root.name);
            return bounds;
        }
        [Serializable] private sealed class Report { public SceneInfo[] scenes; }
        [Serializable] private sealed class SceneInfo { public string scene; public int redContainers,converted,cans,bottles; }
    }
}
