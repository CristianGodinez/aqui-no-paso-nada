using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Cleaning;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Editor
{
    public static class LaDesveladaInstaller
    {
        private static readonly string[] Scenes={"Hito3_5_LaPedaDelViernes","Hito4B_RevisionQuinta","Hito4C_LosXVDeLaDestruccion"};
        private static readonly string[] OldParts={"Cuerpo","Cuello","Etiqueta","Tapa","Botella de vidrio","Cuello de botella"};
        [MenuItem("Aqui No Paso Nada/Hito 5A/Integrar La Desvelada en los tres contratos")]
        public static void InstallFromMenu()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            InstallAll();
        }
        public static void InstallForBatch()
        {
            if(!Application.dataPath.Replace('\\','/').Contains("/Logs/Hito4CVerification/")) throw new InvalidOperationException("El comando batch requiere la copia aislada.");
            try { InstallAll(); EditorApplication.Exit(0); }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        private static void InstallAll()
        {
            foreach(string name in Scenes)
            {
                Scene scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+name+".unity");
                if(!ApplyToLoadedScene()) continue;
                EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar "+name);
            }
            AssetDatabase.SaveAssets();
        }
        internal static bool ApplyToLoadedScene()
        {
            bool changed=false;
            GameObject prefab=LaDesveladaAssets.Ensure();
            TrashPickup[] bottles=UnityEngine.Object.FindObjectsByType<TrashPickup>(FindObjectsInactive.Include).Where(IsBottle).OrderBy(item=>item.Identifier).ToArray();
            if(bottles.Length==0) throw new InvalidOperationException("La escena oficial no contiene botellas reconocibles.");
            foreach(TrashPickup pickup in bottles)
            {
                Transform root=pickup.transform; Transform installed=root.Find("LaDesvelada_Visual");
                MeshRenderer[] original=root.GetComponentsInChildren<MeshRenderer>(true).Where(item=>OldParts.Contains(item.name)).ToArray();
                if(original.Any(item=>item.isPartOfStaticBatch) || installed==null && original.Any(item=>!item.enabled && item.shadowCastingMode!=ShadowCastingMode.Off))
                    throw new InvalidOperationException("Revisar el lote que contiene la botella antes de sustituir: "+pickup.name);
                if(installed==null && original.Length<3) throw new InvalidOperationException("Faltan piezas originales de la botella: "+pickup.name);
                foreach(MeshRenderer part in original)
                {
                    if(!part.enabled && part.shadowCastingMode==ShadowCastingMode.Off) continue;
                    changed=true;
                    part.enabled=false; part.shadowCastingMode=ShadowCastingMode.Off;
                    if(PrefabUtility.IsPartOfPrefabInstance(part)) PrefabUtility.RecordPrefabInstancePropertyModifications(part);
                }
                if(installed==null) { AddVisual(root,false,prefab); changed=true; }
            }
            return changed;
        }
        internal static bool IsBottle(TrashPickup pickup)
        {
            if(pickup.transform.Find("LaDesvelada_Visual")!=null || pickup.name.IndexOf("botella",StringComparison.OrdinalIgnoreCase)>=0) return true;
            string[] parts=pickup.GetComponentsInChildren<MeshRenderer>(true).Select(item=>item.name).ToArray();
            return parts.Contains("Botella de vidrio")&&parts.Contains("Cuello de botella") || parts.Contains("Cuerpo")&&parts.Contains("Cuello")&&parts.Contains("Etiqueta");
        }
        internal static void AddVisual(Transform root,bool lying=false,GameObject prefab=null)
        {
            if(root.Find("LaDesvelada_Visual")!=null) return;
            if(prefab==null) prefab=LaDesveladaAssets.Ensure();
            float support=Physics.RaycastAll(root.position+Vector3.up*.1f,Vector3.down,.6f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
                .Where(hit=>!hit.collider.transform.IsChildOf(root) && hit.collider.GetComponentInParent<TrashPickup>()==null && hit.collider.GetComponentInParent<CleanableStain>()==null && hit.point.y<=root.position.y+.025f)
                .Select(hit=>hit.point.y).DefaultIfEmpty(root.position.y).Max();
            GameObject visual=(GameObject)PrefabUtility.InstantiatePrefab(prefab,root); visual.name="LaDesvelada_Visual";
            Vector3 scale=root.lossyScale;
            if(Mathf.Min(Mathf.Abs(scale.x),Mathf.Abs(scale.y),Mathf.Abs(scale.z))<.0001f) throw new InvalidOperationException("La botella tiene una escala nula: "+root.name);
            visual.transform.localScale=new Vector3(1f/scale.x,1f/scale.y,1f/scale.z);
            visual.transform.rotation=root.rotation*(lying?Quaternion.Euler(-90f,0f,0f):Quaternion.identity);
            Bounds bounds=LaDesveladaAssets.Bounds(visual); visual.transform.position+=Vector3.up*(support+.002f-bounds.min.y);
            foreach(Transform part in visual.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(part.gameObject,0);
            PrefabUtility.RecordPrefabInstancePropertyModifications(visual.transform);
        }
    }
}
