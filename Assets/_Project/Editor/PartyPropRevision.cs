using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using AquiNoPasoNada.Cleaning;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Editor
{
    public static partial class PartyPropRevision
    {
        public const float SnackHeight=.45f;
        private const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/PropsRevision/";
        [MenuItem("Aqui No Paso Nada/Arte/Actualizar utilería de fiesta")]
        public static void ApplyFromMenu()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; ApplyAll();
        }
        public static void ApplyForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try { ApplyAll(); EditorApplication.Exit(0); }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        public static void RefineForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try { PartyTablewareAssets.RefineCups(); ApplyAll(); EditorApplication.Exit(0); }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        private static void ApplyAll()
        {
            Directory.CreateDirectory(Evidence);
            Resize(LataMeshyAssets.PrefabPath,LataMeshyAssets.Height); Resize(LaDesveladaAssets.PrefabPath,LaDesveladaAssets.Height);
            Resize(ColoniaAssetPipeline.Prefabs+"/Botanas.prefab",SnackHeight); PartyTablewareAssets.Get(false); PartyTablewareAssets.Get(true);
            foreach(string name in ColoniaAssetPipeline.Scenes)
            {
                Scene scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+name+".unity"); ApplyToLoadedScene();
                EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar "+name);
            }
            AssetDatabase.SaveAssets();
        }
        public static void ApplyToLoadedScene()
        {
            RetireDecorations(); Tableware(); PartyTablewareLayout.Apply(); Physics.SyncTransforms();
            var pickups=UnityEngine.Object.FindObjectsByType<TrashPickup>(FindObjectsInactive.Include);
            foreach(var item in pickups)
            {
                Transform visual=item.transform.Find("LataModeloEspecial_Visual")??item.transform.Find("LaDesvelada_Visual"); if(visual==null) continue;
                float support=LataMeshyInstaller.Support(item.transform); visual.position+=Vector3.up*(support+.002f-RecipientesCampanaRevision.VisualBounds(visual.gameObject).min.y);
                PrefabUtility.RecordPrefabInstancePropertyModifications(visual); FitCollider(item,visual);
            }
            PlaceSnacks(pickups.Where(item=>item.transform.Find("BolsaPapas_Visual")!=null).OrderBy(item=>item.name).ToArray());
            UpdateQuintaDialogue(); Physics.SyncTransforms();
        }
        private static void Resize(string path,float height)
        {
            GameObject prefab=PrefabUtility.LoadPrefabContents(path);
            try
            {
                Bounds bounds=RecipientesCampanaRevision.VisualBounds(prefab); float factor=height/bounds.size.y;
                foreach(Transform child in prefab.transform) { child.localScale*=factor; child.localPosition*=factor; }
                bounds=RecipientesCampanaRevision.VisualBounds(prefab); foreach(Transform child in prefab.transform) child.localPosition-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
                BoxCollider collider=prefab.GetComponent<BoxCollider>();
                if(collider!=null) { bounds=RecipientesCampanaRevision.VisualBounds(prefab); collider.center=bounds.center; collider.size=bounds.size; }
                PrefabUtility.SaveAsPrefabAsset(prefab,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }
        }
        internal static void FitCollider(TrashPickup item,Transform visual)
        {
            if(visual.Find("Plato con borde y cavidad")!=null) { PartyTablewareLayout.FitColliders(item,visual); return; }
            var points=visual.GetComponentsInChildren<MeshFilter>().Where(filter=>filter.GetComponent<Renderer>()?.enabled==true).SelectMany(filter=>filter.sharedMesh.vertices.Select(vertex=>item.transform.InverseTransformPoint(filter.transform.TransformPoint(vertex)))).ToArray();
            Bounds bounds=new Bounds(points[0],Vector3.zero); foreach(Vector3 point in points.Skip(1)) bounds.Encapsulate(point);
            var collider=item.GetComponent<BoxCollider>(); if(collider==null) throw new InvalidOperationException("Se requiere el collider original de "+item.name);
            collider.center=bounds.center; collider.size=Vector3.Max(bounds.size,new Vector3(.045f,.035f,.045f));
            foreach(Collider child in visual.GetComponentsInChildren<Collider>(true)) { child.enabled=false; PrefabUtility.RecordPrefabInstancePropertyModifications(child); }
            PrefabUtility.RecordPrefabInstancePropertyModifications(collider);
        }
        private static void Tableware()
        {
            foreach(var item in UnityEngine.Object.FindObjectsByType<TrashPickup>(FindObjectsInactive.Include))
            {
                Transform plate=item.GetComponentsInChildren<Transform>(true).FirstOrDefault(part=>part.name=="Plato con pastel abandonado"||part.name=="Plato de banquete"); if(plate==null) continue;
                Transform existing=item.transform.Find("Vajilla_Visual"); if(existing!=null) { FitCollider(item,existing); continue; }
                bool cake=plate.name=="Plato con pastel abandonado"; Vector3 point=plate.position; Quaternion rotation=plate.rotation; float support=LataMeshyInstaller.Support(plate);
                foreach(Renderer renderer in item.GetComponentsInChildren<Renderer>(true)) { renderer.enabled=false; renderer.shadowCastingMode=ShadowCastingMode.Off; }
                GameObject model=(GameObject)PrefabUtility.InstantiatePrefab(PartyTablewareAssets.Get(cake),item.transform); model.name="Vajilla_Visual";
                model.transform.SetPositionAndRotation(new Vector3(point.x,support+.002f,point.z),rotation); Vector3 scale=item.transform.lossyScale; model.transform.localScale=new Vector3(1f/scale.x,1f/scale.y,1f/scale.z);
                PrefabUtility.RecordPrefabInstancePropertyModifications(model.transform); FitCollider(item,model.transform);
            }
        }
        private static void UpdateQuintaDialogue()
        {
            if(SceneManager.GetActiveScene().name!=ColoniaAssetPipeline.Scenes[1]) return;
            var mission=UnityEngine.Object.FindAnyObjectByType<Missions.MissionManager>(); var data=new SerializedObject(mission.Definition);
            data.FindProperty("introduction").stringValue="Carnal, te juro que solo invité a seis. Llegó hasta el primo que vive lejos. Patio, asador, terraza y servicio: todo se salió de control.";
            data.FindProperty("completionMessage").stringValue="No sé qué chingados pasó aquí, pero quedó mejor que antes. ¡Ya se puede volver a usar el patio!"; data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
