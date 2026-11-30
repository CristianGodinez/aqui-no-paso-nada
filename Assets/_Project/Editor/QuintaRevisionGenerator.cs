using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class QuintaRevisionGenerator
    {
        public const string ScenePath="Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity";
        public const string DefinitionPath="Assets/_Project/ScriptableObjects/Missions/LaCarnita_Quinta.asset";

        [MenuItem("Aqui No Paso Nada/Hito 4B.5/Crear o abrir quinta revisada")]
        public static void CreateOrOpen()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if(!File.Exists(ScenePath)) Generate();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void GenerateForBatch()
        {
            try { if(!File.Exists(ScenePath)) Generate(); else ActivateCampaign(); EditorApplication.Exit(0); }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }

        private static void Generate()
        {
            if(File.Exists(ScenePath)) throw new IOException("La revisión existente se conserva.");
            CampaignAssetsBuilder.EnsureFolder(QuintaGeometry.MaterialsRoot);
            Scene scene=EditorSceneManager.OpenScene(CarnitaSceneGenerator.ScenePath);
            if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException("No se pudo crear la revisión independiente.");
            foreach(GameObject item in scene.GetRootGameObjects())
                if(item.name=="Patio de Toño · La carnita") Object.DestroyImmediate(item);
            Transform root=RevisionGeometry.Group("Quinta mexicana · Revisión Hito 4B.5");
            NeighborhoodBuilder.Create(root,new Bounds(Vector3.zero,new Vector3(24f,5f,22f)));
            QuintaArchitectureBuilder.Create(root); QuintaSocialBuilder.Create(root); QuintaPartyBuilder.Create(root);
            EnvironmentMeshBaker.Bake(root,"Assets/_Project/Art/GeneratedQuinta");
            QuintaObjectivesBuilder.Arrange();
            LevelTwoChairCorrection.ApplyToLoadedScene();
            QuintaChairPartyLayout.ApplyToLoadedScene();
            FirstPersonController player=Object.FindAnyObjectByType<FirstPersonController>();
            player.transform.SetPositionAndRotation(new Vector3(6.4f,.035f,-9.4f),Quaternion.identity);
            Camera camera=player.GetComponentInChildren<Camera>(); camera.transform.localRotation=Quaternion.Euler(5f,-24f,0f); camera.farClipPlane=120f; camera.clearFlags=CameraClearFlags.Skybox;
            MissionManager mission=Object.FindAnyObjectByType<MissionManager>();
            MissionDefinition data=AssetDatabase.LoadAssetAtPath<MissionDefinition>(DefinitionPath);
            if(data==null)
            {
                data=Object.Instantiate(mission.Definition); data.name="La carnita · Quinta mexicana";
                data.Configure(data.Identifier,data.Title,data.Client,"Limpia la quinta de Toño: entrada, patio, terraza, asador y jardín con servicio.",
                    ScenePath,data.Introduction,data.MidpointMessage,data.CompletionMessage);
                AssetDatabase.CreateAsset(data,DefinitionPath);
            }
            mission.Configure(data,Object.FindAnyObjectByType<TrashCounter>(),Object.FindAnyObjectByType<StainCounter>(),
                Object.FindAnyObjectByType<FurnitureCounter>(),player.GetComponent<PlayerActivityState>());
            var bridge=new SerializedObject(Object.FindAnyObjectByType<CampaignMissionBridge>());
            bridge.FindProperty("bonusHints").stringValue="Llaves: banco del portón · Celular: terraza · Cartera: hielera azul\nPinzas: preparación · Bocina: servicio junto al jardín";
            bridge.ApplyModifiedPropertiesWithoutUndo(); Lighting(); Physics.SyncTransforms();
            LaDesveladaInstaller.ApplyToLoadedScene();
            LataMeshyInstaller.ApplyToLoadedScene();
            PresentationCleanup.ApplyToLoadedScene();
            EditorSceneManager.MarkSceneDirty(scene); if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException("No se pudo guardar la quinta.");
            ActivateCampaign(); AssetDatabase.SaveAssets(); Debug.Log("Quinta revisada generada: 24 x 22 m, colonia exterior y objetivos originales.");
        }

        private static void Lighting()
        {
            foreach(Light light in Object.FindObjectsByType<Light>())
            {
                if(light.type!=LightType.Directional) continue;
                light.transform.rotation=Quaternion.Euler(36f,-36f,0f); light.intensity=1.35f; light.color=new Color(1f,.85f,.65f);
                light.shadows=LightShadows.Soft; RenderSettings.sun=light;
            }
            const string path=QuintaGeometry.MaterialsRoot+"/CieloTarde.mat";
            Material sky=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(sky==null)
            {
                sky=new Material(Shader.Find("Skybox/Procedural")){name="Cielo de tarde"}; sky.SetFloat("_AtmosphereThickness",1f);
                sky.SetColor("_SkyTint",new Color(.5f,.5f,.5f)); sky.SetColor("_GroundColor",new Color(.64f,.68f,.70f));
                AssetDatabase.CreateAsset(sky,path);
            }
            RenderSettings.skybox=sky; RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.58f,.67f,.76f); RenderSettings.ambientEquatorColor=new Color(.58f,.53f,.44f);
            RenderSettings.ambientGroundColor=new Color(.3f,.26f,.2f); RenderSettings.fog=true; RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogColor=new Color(.64f,.68f,.70f); RenderSettings.fogStartDistance=60f; RenderSettings.fogEndDistance=105f;
        }

        private static void ActivateCampaign()
        {
            CampaignCatalog catalog=CampaignAssetsBuilder.Create(); ContractDefinition job=catalog.Contract("contrato-02");
            if(job.HasScene && job.ScenePath!=CarnitaSceneGenerator.ScenePath && job.ScenePath!=ScenePath)
                throw new InvalidOperationException("El contrato apunta a otra escena personalizada; no se sobrescribe.");
            QuintaChairLayoutSettings layout=AssetDatabase.LoadAssetAtPath<QuintaChairLayoutSettings>(QuintaChairPartyLayout.SettingsPath);
            int chairCount=layout!=null?layout.TotalChairs:24;
            job.Configure(job.Identifier,job.Title,job.Client,"Una quinta familiar: llegaron cuarenta a una carnita de seis. 28 residuos, 12 manchas y "+chairCount+" sillas entre patio, terraza y jardín; la mayoría se apilan.",
                job.BaseReward,ScenePath,job.InitiallyUnlocked,job.Prerequisite,job.MaximumBonuses,job.BonusIdentifiers);
            BusinessMessage ending=catalog.Messages.FirstOrDefault(item=>item.Identifier=="chayo-cierre");
            if(ending!=null) ending.Body="Dos jales, cero preguntas. Ya eres experto nacional en borrar pedas. Falta el tercer contrato obligatorio: Los XV de la destrucción.";
            var settings=new SerializedObject(catalog); settings.FindProperty("plannedContractCount").intValue=3; settings.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(job); EditorUtility.SetDirty(catalog);
            if(!EditorBuildSettings.scenes.Any(item=>item.path==ScenePath))
                EditorBuildSettings.scenes=EditorBuildSettings.scenes.Concat(new[]{new EditorBuildSettingsScene(ScenePath,true)}).ToArray();
            else EditorBuildSettings.scenes=EditorBuildSettings.scenes.Select(item=>item.path==ScenePath?new EditorBuildSettingsScene(ScenePath,true):item).ToArray();
            AssetDatabase.SaveAssets();
        }
    }
}
