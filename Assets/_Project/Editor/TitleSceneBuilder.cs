using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class TitleSceneBuilder
    {
        public const string SettingsPath="Assets/_Project/Resources/UI/PantallaInicio.asset";
        public const string Evidence="C:/Proyectos/AquiNoPasoNada/Documentation/Verification/TitleScreen/";
        public static bool ValidationBuildActive { get; private set; }
        [MenuItem("Aqui No Paso Nada/Pantalla de inicio/Abrir escena")]
        public static void Open()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if(!File.Exists(TitleScreen.ScenePath)) { Debug.LogError("Falta la escena de título preparada."); return; }
            EditorSceneManager.OpenScene(TitleScreen.ScenePath);
        }
        public static void ApplyForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try { Generate(); EditorApplication.Exit(0); }
            catch(Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }
        public static void RefreshAmbienceForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try { TitleSoundAssets.RefreshAmbience(); AssetDatabase.SaveAssets(); EditorApplication.Exit(0); }
            catch(Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }
        public static void BuildForBatch()
        {
            BuildWindows(true);
        }
        public static void BuildForSharingBatch()
        {
            BuildWindows(false);
        }
        private static void BuildWindows(bool development)
        {
            ColoniaAssetPipeline.RequireCopy();
            string originalCompany=PlayerSettings.companyName,originalProduct=PlayerSettings.productName;
            int exit=1;
            try
            {
                if(!development) {PlayerSettings.companyName="DefaultCompany"; PlayerSettings.productName="AquiNoPasoNada";}
                string destination=development?"C:/Proyectos/AquiNoPasoNada/Logs/TitleVerification/Windows/AquiNoPasoNada.exe":"C:/Proyectos/AquiNoPasoNada/Logs/GitHubSharing/Windows/AquiNoPasoNada.exe";
                Directory.CreateDirectory(Path.GetDirectoryName(destination));
                string[] scenes=EditorBuildSettings.scenes.Where(item=>item.enabled).Select(item=>item.path).ToArray();
                ValidationBuildActive=true;
                foreach(string path in scenes) {EditorSceneManager.OpenScene(path); if(LightmapSettings.lightmaps.Any(map=>map.lightmapColor!=null)) ValidationBuildActive=false;}
                EditorSceneManager.OpenScene(TitleScreen.ScenePath);
                Debug.Log("Validación Windows sin variantes horneadas: "+ValidationBuildActive);
                var result=BuildPipeline.BuildPlayer(scenes,destination,BuildTarget.StandaloneWindows64,development?BuildOptions.Development:BuildOptions.None);
                ValidationBuildActive=false;
                string report=development?Evidence+"WindowsBuild.txt":"C:/Proyectos/AquiNoPasoNada/Logs/GitHubSharing/WindowsBuild.txt";
                File.WriteAllText(report,result.summary.result+"\n"+result.summary.totalTime+"\n"+result.summary.totalSize);
                exit=result.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded?0:1;
            }
            catch(Exception error) {ValidationBuildActive=false; Debug.LogException(error);}
            finally {PlayerSettings.companyName=originalCompany; PlayerSettings.productName=originalProduct; AssetDatabase.SaveAssets();}
            EditorApplication.Exit(exit);
        }
        private static void Generate()
        {
            Directory.CreateDirectory(Evidence); CampaignAssetsBuilder.EnsureFolder("Assets/_Project/Resources/UI");
            var catalog=AssetDatabase.LoadAssetAtPath<CampaignCatalog>("Assets/_Project/ScriptableObjects/Campaign/CatalogoSinRastro.asset");
            var contracts=catalog.Contracts.Select(item=>new {id=item.Identifier,path=item.ScenePath}).ToArray();
            TitleWorldManifest[] worlds=contracts.Select(contract=>
            {
                var loaded=EditorSceneManager.OpenScene(contract.path);
                var mission=loaded.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<MissionManager>(true)).Single();
                var extras=loaded.GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<BonusObjectives>(true)).Single();
                Debug.Log("Manifiesto de título: "+contract.id+" · "+mission.name+" · "+mission.Trash.Items.Count+"/"+mission.Stains.Items.Count+"/"+mission.Furniture.Items.Count);
                return new TitleWorldManifest {contract=contract.id,scene=contract.path,signature=new MissionCheckpointWorld(mission,extras).Signature,
                    trash=mission.Trash.Items.Select(item=>item.Identifier).ToArray(),furniture=mission.Furniture.Items.Select(item=>item.Identifier).ToArray(),extras=extras.Items.Select(item=>item.Identifier).ToArray(),
                    stains=mission.Stains.Items.Select(item=>new TitleStainManifest{id=item.Identifier,resolution=item.MaskResolution,seed=item.PatternSeed,threshold=new SerializedObject(item).FindProperty("completionThreshold").floatValue}).ToArray()};
            }).ToArray();
            var settings=AssetDatabase.LoadAssetAtPath<TitlePresentationSettings>(SettingsPath);
            if(settings==null) { settings=ScriptableObject.CreateInstance<TitlePresentationSettings>(); AssetDatabase.CreateAsset(settings,SettingsPath); }
            settings.worlds=worlds; TitleSoundAssets.Ensure(settings); EditorUtility.SetDirty(settings); AssetDatabase.SaveAssets();
            Scene source=EditorSceneManager.OpenScene("Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity");
            settings=AssetDatabase.LoadAssetAtPath<TitlePresentationSettings>(SettingsPath);
            catalog=AssetDatabase.LoadAssetAtPath<CampaignCatalog>("Assets/_Project/ScriptableObjects/Campaign/CatalogoSinRastro.asset");
            Scene title=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive); SceneManager.SetActiveScene(title);
            var world=new GameObject("Quinta después de la fiesta · solo presentación");
            File.WriteAllText(Evidence+"SourceRoots.txt",string.Join("\n",source.GetRootGameObjects().Select(item=>item.name)));
            foreach(GameObject root in source.GetRootGameObjects().Where(item=>item.name.StartsWith("Quinta mexicana") || item.name.StartsWith("Dirección visual de colonia")))
            foreach(MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>())
            {
                if(!renderer.enabled || renderer.GetComponentInParent<CarryableFurniture>()!=null || renderer.GetComponentInParent<CleanableStain>()!=null || renderer.shadowCastingMode==ShadowCastingMode.ShadowsOnly) continue;
                if(renderer.transform.GetComponentsInParent<Transform>().Any(item=>item.name.Contains("Vocho"))) continue;
                if(renderer.GetComponentInParent<Transform>().GetComponentsInParent<Transform>().Any(item=>item.name.Contains("ArbolSombra") || item.name.Contains("Árbol de sombra"))) continue;
                Copy(renderer,world.transform);
            }
            var props=new GameObject("Restos de la reunión · sin interacción");
            var trashProps=source.GetRootGameObjects().SelectMany(item=>item.GetComponentsInChildren<TrashPickup>()).OrderBy(item=>item.name).ToArray();
            var selectedProps=trashProps.Where(item=>item.name.Contains("botella")).Take(4).Concat(trashProps.Where(item=>item.name.Contains("lata")).Take(3)).Concat(trashProps.Where(item=>item.name.Contains("restos de comida")).Take(2)).Distinct();
            foreach(TrashPickup trash in selectedProps)
                foreach(MeshRenderer part in trash.GetComponentsInChildren<MeshRenderer>().Where(item=>item.enabled)) Copy(part,props.transform);
            var chair=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Furniture/SillaPlasticoMexicana_Modelo.prefab");
            PlaceVisual(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Colonia/Vocho.prefab"),new Vector3(3.4f,.014f,1.5f),130f,1f,props.transform);
            PlaceVisual(chair,new Vector3(6.9f,.02f,-1.8f),-28f,1.4f,props.transform);
            PlaceVisual(chair,new Vector3(6.9f,.02f,2.8f),138f,1.4f,props.transform);
            Transform fallen=PlaceVisual(chair,new Vector3(6.8f,.28f,4.5f),65f,1.4f,props.transform); fallen.rotation=Quaternion.Euler(0f,65f,78f);
            PlaceVisual(chair,new Vector3(1.4f,.02f,2.7f),-12f,1.4f,props.transform);
            PlaceVisual(chair,new Vector3(-3.5f,.02f,4.9f),52f,1.4f,props.transform);
            var trees=new System.Collections.Generic.List<Transform>();
            var tree=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Colonia/ArbolSombra_Meshy.prefab");
            foreach(Vector3 position in new[]{new Vector3(10.1f,0f,7.9f),new Vector3(14.5f,0f,14f),new Vector3(-15f,0f,12f)}) trees.Add(PlaceVisual(tree,position,position.x*7f,1f,world.transform));
            var session=new GameObject("Sesión de empresa"); session.SetActive(false); session.AddComponent<CampaignSession>().Configure(catalog); session.SetActive(true);
            var cameraObject=new GameObject("Cámara cinematográfica"); cameraObject.tag="MainCamera";
            Camera camera=cameraObject.AddComponent<Camera>(); cameraObject.AddComponent<AudioListener>(); cameraObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing=true;
            camera.transform.position=new Vector3(8.3f,2.2f,-8.2f); camera.transform.LookAt(new Vector3(.2f,.45f,2.3f)); camera.fieldOfView=53f; camera.nearClipPlane=.15f; camera.farClipPlane=130f;
            camera.clearFlags=CameraClearFlags.Skybox; camera.backgroundColor=new Color(.52f,.61f,.60f); camera.allowHDR=true;
            const string skyPath="Assets/_Project/Resources/UI/CieloPatio.mat";
            Material sky=AssetDatabase.LoadAssetAtPath<Material>(skyPath);
            if(sky==null)
            {
                sky=new Material(Shader.Find("Skybox/Procedural")){name="Cielo cálido de patio"}; sky.SetColor("_SkyTint",new Color(.62f,.67f,.72f)); sky.SetColor("_GroundColor",new Color(.46f,.40f,.31f)); sky.SetFloat("_AtmosphereThickness",1.25f); sky.SetFloat("_Exposure",1.15f); AssetDatabase.CreateAsset(sky,skyPath);
            }
            RenderSettings.skybox=sky;
            var sunObject=new GameObject("Última luz de la tarde"); Light sun=sunObject.AddComponent<Light>(); sun.type=LightType.Directional; sun.color=new Color(1f,.79f,.51f); sun.intensity=1.35f; sun.shadows=LightShadows.Soft; sun.shadowStrength=.7f; sunObject.transform.rotation=Quaternion.Euler(28f,-116f,0f);
            RenderSettings.sun=sun; RenderSettings.ambientMode=AmbientMode.Trilight; RenderSettings.ambientSkyColor=new Color(.50f,.57f,.62f); RenderSettings.ambientEquatorColor=new Color(.45f,.42f,.34f); RenderSettings.ambientGroundColor=new Color(.24f,.25f,.21f);
            RenderSettings.fog=true; RenderSettings.fogMode=FogMode.ExponentialSquared; RenderSettings.fogColor=new Color(.70f,.64f,.49f); RenderSettings.fogDensity=.007f;
            const string gradePath="Assets/_Project/Resources/UI/PantallaInicioLuz.asset";
            VolumeProfile grade=AssetDatabase.LoadAssetAtPath<VolumeProfile>(gradePath);
            if(grade==null)
            {
                grade=ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(grade,gradePath);
                var tone=grade.Add<Tonemapping>(true); tone.mode.Override(TonemappingMode.ACES);
                var color=grade.Add<ColorAdjustments>(true); color.contrast.Override(12f); color.saturation.Override(-6f); color.postExposure.Override(.05f);
                var bloom=grade.Add<Bloom>(true); bloom.intensity.Override(.13f); bloom.threshold.Override(1.3f);
                var vignette=grade.Add<Vignette>(true); vignette.intensity.Override(.17f); vignette.smoothness.Override(.45f);
                foreach(VolumeComponent component in grade.components) AssetDatabase.AddObjectToAsset(component,grade); EditorUtility.SetDirty(grade);
            }
            var grading=new GameObject("Color de tarde · perfil exclusivo del título"); Volume volume=grading.AddComponent<Volume>(); volume.isGlobal=true; volume.sharedProfile=grade;
            var bulbs=new System.Collections.Generic.List<Light>();
            for(int i=0;i<3;i++) {var lamp=new GameObject("Brillo discreto de guirnalda"); lamp.transform.position=new Vector3(-9f+i*4f,2.8f,5.7f); var light=lamp.AddComponent<Light>(); light.type=LightType.Point; light.range=4f; light.intensity=.75f; light.color=new Color(1f,.64f,.26f); light.shadows=LightShadows.None; bulbs.Add(light);}
            var controller=new GameObject("Presentación cinematográfica"); controller.AddComponent<TitleScreen>().Configure(settings); controller.AddComponent<TitleAmbientMotion>().Configure(camera,trees.ToArray(),bulbs.ToArray());
            var events=new GameObject("EventSystem título"); events.AddComponent<EventSystem>(); events.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
            EditorSceneManager.SaveScene(title,TitleScreen.ScenePath); EditorSceneManager.CloseScene(source,true);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(TitleScreen.ScenePath,true)}.Concat(EditorBuildSettings.scenes.Where(item=>item.path!=TitleScreen.ScenePath)).ToArray();
            AssetDatabase.SaveAssets();
            var renderers=Object.FindObjectsByType<MeshRenderer>();
            File.WriteAllText(Evidence+"Renderers.txt",string.Join("\n",renderers.OrderByDescending(item=>item.GetComponent<MeshFilter>().sharedMesh.triangles.Length).Select(item=>item.name+" · "+item.GetComponent<MeshFilter>().sharedMesh.triangles.Length/3+" · "+AssetDatabase.GetAssetPath(item.GetComponent<MeshFilter>().sharedMesh))));
            File.WriteAllText(Evidence+"Composition.json",JsonUtility.ToJson(new Metrics{renderers=renderers.Length,triangles=renderers.Sum(item=>item.GetComponent<MeshFilter>().sharedMesh.triangles.Length/3),colliders=Object.FindObjectsByType<Collider>().Length,rigidbodies=Object.FindObjectsByType<Rigidbody>().Length,missions=Object.FindObjectsByType<MissionManager>().Length},true));
        }
        private static void Copy(MeshRenderer source,Transform parent)
        {
            MeshFilter mesh=source.GetComponent<MeshFilter>(); if(mesh==null || mesh.sharedMesh==null) return;
            var part=new GameObject(source.name,typeof(MeshFilter),typeof(MeshRenderer)); part.transform.SetParent(parent,false);
            part.transform.SetPositionAndRotation(source.transform.position,source.transform.rotation); part.transform.localScale=source.transform.lossyScale;
            part.GetComponent<MeshFilter>().sharedMesh=TitleMeshAssets.Background(mesh.sharedMesh); var renderer=part.GetComponent<MeshRenderer>(); renderer.sharedMaterials=source.sharedMaterials; renderer.shadowCastingMode=ShadowCastingMode.On; renderer.receiveShadows=true;
        }
        private static Transform PlaceVisual(GameObject prefab,Vector3 position,float angle,float scale,Transform parent)
        {
            if(prefab==null) throw new InvalidOperationException("Falta un recurso visual reutilizado.");
            var instance=Object.Instantiate(prefab); instance.transform.position=position; instance.transform.rotation=Quaternion.Euler(0f,angle,0f); instance.transform.localScale*=scale;
            var group=new GameObject(prefab.name); group.transform.SetParent(parent,false); group.transform.SetPositionAndRotation(position,instance.transform.rotation); group.transform.localScale=Vector3.one*scale;
            foreach(MeshRenderer renderer in instance.GetComponentsInChildren<MeshRenderer>().Where(item=>item.enabled)) Copy(renderer,group.transform);
            foreach(Transform child in group.transform) child.localScale=Vector3.Scale(child.localScale,Vector3.one/scale);
            Object.DestroyImmediate(instance); return group.transform;
        }
        [Serializable] private sealed class Metrics { public int renderers,triangles,colliders,rigidbodies,missions; }
    }
}
