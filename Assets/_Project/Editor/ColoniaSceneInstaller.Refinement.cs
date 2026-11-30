using System;
using System.Linq;
using AquiNoPasoNada.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using AquiNoPasoNada.Cleaning;

namespace AquiNoPasoNada.Editor
{
    public static partial class ColoniaSceneInstaller
    {
        public static void RefineForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                var scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity");
                Transform group=scene.GetRootGameObjects().Single(item=>item.name=="Dirección visual de colonia").transform;
                Transform car=group.Find("Modelos aportados").Cast<Transform>().Single(item=>item.name=="Vocho");
                car.SetPositionAndRotation(new Vector3(-.8f,.014f,-8.5f),Quaternion.Euler(0f,130f,0f)); PrefabUtility.RecordPrefabInstancePropertyModifications(car);
                ParkCar(car);
                Material concrete=AssetDatabase.LoadAssetAtPath<Material>(ColoniaAssetPipeline.Generated+"/Superficies/Firme de cochera.mat");
                concrete.SetTextureScale("_BaseMap",new Vector2(24f,24f)); concrete.SetTextureScale("_BumpMap",new Vector2(24f,24f)); EditorUtility.SetDirty(concrete);
                QuintaLightingAndView(); Physics.SyncTransforms(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
                scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity");
                var title=UnityEngine.Object.FindObjectsByType<TMP_Text>().Single(item=>item.text=="Las Bugambilias");
                title.transform.position=new Vector3(0f,4.45f,-16.91f); title.rectTransform.sizeDelta=new Vector2(6.6f,.78f);
                title.fontSize=5f; title.enableAutoSizing=true; title.fontSizeMin=4f; title.fontSizeMax=5f; title.textWrappingMode=TextWrappingModes.NoWrap; title.GetComponent<Renderer>().enabled=true;
                Transform architecture=scene.GetRootGameObjects().Single(item=>item.name=="Dirección visual de colonia").transform.Find("Arquitectura y acabados");
                Transform board=architecture.Find("Tablero sólido de Las Bugambilias"); board.position=new Vector3(0f,4.45f,-16.85f); board.localScale=new Vector3(7f,.85f,.06f);
                EnvironmentMeshBaker.RebuildMaterials(architecture,board.GetComponent<MeshRenderer>().sharedMaterial);
                foreach(var sign in UnityEngine.Object.FindObjectsByType<TMP_Text>().Where(item=>item.name=="Recepción de Marisol"||item.name=="Acceso de servicio")) { sign.fontSize=2.1f; sign.textWrappingMode=TextWrappingModes.NoWrap; }
                EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); TuneSurfaces(); AssetDatabase.SaveAssets(); EditorApplication.Exit(0);
            }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        private static void QuintaLightingAndView()
        {
            foreach(Light light in UnityEngine.Object.FindObjectsByType<Light>()) if(light.type==LightType.Directional) light.color=new Color(1f,.97f,.91f);
            var player=UnityEngine.Object.FindAnyObjectByType<FirstPersonController>(); player.transform.rotation=Quaternion.Euler(0f,-60f,0f);
            player.GetComponentInChildren<Camera>().transform.localRotation=Quaternion.Euler(5f,0f,0f);
        }
        private static void ParkCar(Transform car)
        {
            var box=car.GetComponent<BoxCollider>(); var stains=UnityEngine.Object.FindObjectsByType<CleanableStain>();
            var candidates=Enumerable.Range(0,22).SelectMany(x=>Enumerable.Range(0,7).SelectMany(z=>new[]{90f,110f,130f}.Select(yaw=>new Vector3(-8.5f+x*.5f,-9f+z*.45f,yaw))))
                .OrderBy(value=>Mathf.Pow(value.x+.8f,2f)+Mathf.Pow(value.y+8.5f,2f)+Mathf.Abs(value.z-130f)*.01f);
            foreach(Vector3 candidate in candidates)
            {
                car.SetPositionAndRotation(new Vector3(candidate.x,.014f,candidate.y),Quaternion.Euler(0f,candidate.z,0f)); Physics.SyncTransforms();
                if(Physics.OverlapBox(car.TransformPoint(box.center)-Vector3.up*.02f,box.size*.5f+new Vector3(.3f,.02f,.3f),car.rotation,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore).Any(item=>!item.transform.IsChildOf(car))) continue;
                if(stains.Any(stain=>{ Vector3 point=car.InverseTransformPoint(stain.transform.position); float radius=stain.GetComponent<Renderer>().bounds.extents.magnitude; return Mathf.Abs(point.x)<box.size.x*.5f+radius+.3f && Mathf.Abs(point.z)<box.size.z*.5f+radius+.3f; })) continue;
                if(new[]{new Vector3(-3.5f,0f,-6f),new Vector3(6.3f,0f,-8.4f)}.Any(point=>{ Vector3 local=car.InverseTransformPoint(point); return Mathf.Abs(local.x)<box.size.x*.5f+.65f && Mathf.Abs(local.z)<box.size.z*.5f+.65f; })) continue;
                PrefabUtility.RecordPrefabInstancePropertyModifications(car); Debug.Log("Estacionamiento libre para Vocho: "+car.position+", giro "+candidate.z); return;
            }
            throw new InvalidOperationException("No hay un estacionamiento libre sin invadir objetivos.");
        }
        private static void TuneSurfaces()
        {
            foreach(string name in new[]{"Aplanado de quinta","Aplanado sencillo de salón","Aplanado crema habitado","Aplanado de vecino terracota"}) Tune(name,new Vector2(12f,8f),.12f,.10f);
            Tune("Vitropiso beige de departamento",new Vector2(16f,16f),.06f,.28f); Tune("Cortina sencilla de manta",new Vector2(12f,12f),.08f,.02f);
        }
        private static void Tune(string name,Vector2 repeat,float bump,float smooth)
        {
            Material material=AssetDatabase.LoadAssetAtPath<Material>(ColoniaAssetPipeline.Generated+"/Superficies/"+name+".mat"); if(material==null) return;
            material.SetTextureScale("_BaseMap",repeat); material.SetTextureScale("_BumpMap",repeat); material.SetFloat("_BumpScale",bump); material.SetFloat("_Smoothness",smooth); EditorUtility.SetDirty(material);
        }
    }
}
