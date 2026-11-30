using System;
using System.IO;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class XvSceneGenerator
    {
        public const string ScenePath="Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity";
        public const string DefinitionPath="Assets/_Project/ScriptableObjects/Missions/LosXVDeLaDestruccion.asset";

        [MenuItem("Aqui No Paso Nada/Hito 4C/Crear o abrir Los XV de la destrucción")]
        public static void CreateOrOpen()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if(!File.Exists(ScenePath)) Generate();
            else XvCampaignBuilder.Install();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void GenerateForBatch()
        {
            try
            {
                if(!File.Exists(ScenePath)) Generate();
                else XvCampaignBuilder.Install();
                EditorApplication.Exit(0);
            }
            catch(Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }

        private static void Generate()
        {
            if(File.Exists(ScenePath)) throw new IOException("El salón existente se conserva. No se sobrescribe.");
            Scene scene=EditorSceneManager.OpenScene(MissionRevisionGenerator.ScenePath);
            if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException("No se pudo crear la escena independiente.");
            foreach(GameObject root in scene.GetRootGameObjects())
                if(root.name=="Departamento revisado · Hito 3.5") Object.DestroyImmediate(root);
            foreach(TrashPickup item in Object.FindObjectsByType<TrashPickup>()) Object.DestroyImmediate(item.gameObject);
            foreach(CleanableStain item in Object.FindObjectsByType<CleanableStain>()) Object.DestroyImmediate(item.gameObject);
            foreach(CarryableFurniture item in Object.FindObjectsByType<CarryableFurniture>())
            {
                Object.DestroyImmediate(item.Destination.gameObject); Object.DestroyImmediate(item.gameObject);
            }
            foreach(BonusPickup item in Object.FindObjectsByType<BonusPickup>(FindObjectsInactive.Include)) Object.DestroyImmediate(item.gameObject);
            XvFurnitureAssets.Ensure();
            Transform world=XvWorldBuilder.Create();
            FirstPersonController player=Object.FindAnyObjectByType<FirstPersonController>();
            player.transform.SetPositionAndRotation(new Vector3(0f,.035f,-22f),Quaternion.identity);
            Camera camera=player.GetComponentInChildren<Camera>();
            camera.transform.localRotation=Quaternion.Euler(0f,0f,0f); camera.farClipPlane=130f; camera.clearFlags=CameraClearFlags.Skybox;
            FurnitureCarryController carry=player.GetComponent<FurnitureCarryController>();
            var carrySettings=new SerializedObject(carry);
            carrySettings.FindProperty("carryVisualScale").floatValue=.78f;
            carrySettings.FindProperty("carryOffset").vector3Value=new Vector3(.52f,-.9f,1.15f);
            carrySettings.FindProperty("carryEulerAngles").vector3Value=new Vector3(8f,180f,-12f);
            carrySettings.ApplyModifiedPropertiesWithoutUndo();
            TrashCounter trash=Object.FindAnyObjectByType<TrashCounter>();
            StainCounter stains=Object.FindAnyObjectByType<StainCounter>();
            FurnitureCounter furniture=Object.FindAnyObjectByType<FurnitureCounter>();
            TrashPickup[] pickups=XvObjectivesBuilder.Trash(trash); trash.Configure(pickups);
            XvObjectivesBuilder.LinkConfetti(world,pickups);
            EnvironmentMeshBaker.Bake(world,"Assets/_Project/Art/LosXV/EntornoAgrupado");
            stains.Configure(XvObjectivesBuilder.Stains());
            furniture.Configure(XvObjectivesBuilder.Chairs(carry));
            BonusObjectives bonuses=Object.FindAnyObjectByType<BonusObjectives>(FindObjectsInactive.Include);
            XvObjectivesBuilder.Bonuses(bonuses);
            XvChaosDressing.Create(world);
            XvCompleteCleanupBuilder.Create(world);
            MissionManager mission=Object.FindAnyObjectByType<MissionManager>(); mission.name="Contrato 03 · Los XV de la destrucción";
            mission.Configure(Definition(),trash,stains,furniture,player.GetComponent<PlayerActivityState>());
            CampaignMissionBridge bridge=Object.FindAnyObjectByType<CampaignMissionBridge>();
            var bindings=new SerializedObject(bridge);
            TMP_Text label=(TMP_Text)bindings.FindProperty("bonusLabel").objectReferenceValue;
            Button claim=(Button)bindings.FindProperty("claimButton").objectReferenceValue;
            bridge.Configure(mission,Object.FindAnyObjectByType<MissionHud>(),player.GetComponent<ToolInventory>(),bonuses,label,claim,
                "Tiara: regalos · Zapato: pastel · USB y micrófono: DJ · Ramo: jardín");
            label.fontSize=17f; label.rectTransform.sizeDelta=new Vector2(880f,136f);
            ((RectTransform)label.transform.parent).sizeDelta=new Vector2(910f,146f);
            var hudBindings=new SerializedObject(Object.FindAnyObjectByType<MissionHud>());
            TMP_Text notice=(TMP_Text)hudBindings.FindProperty("view").FindPropertyRelative("NotificationText").objectReferenceValue;
            notice.name="Mensaje de Marisol"; notice.transform.parent.name="Notificación de Marisol";
            notice.enableAutoSizing=true; notice.fontSizeMin=19f; notice.fontSizeMax=23f;
            Lighting(); Physics.SyncTransforms();
            EditorSceneManager.MarkSceneDirty(scene);
            LaDesveladaInstaller.ApplyToLoadedScene();
            PresentationCleanup.ApplyToLoadedScene();
            if(!EditorSceneManager.SaveScene(scene,ScenePath)) throw new IOException("No se pudo guardar el salón.");
            XvCampaignBuilder.Install(); AssetDatabase.SaveAssets();
            Debug.Log("Hito 4C generado: todo el desorden es ordenable; 143 grupos de residuos, 19 manchas, 88 sillas y 5 extras.");
        }

        private static MissionDefinition Definition()
        {
            MissionDefinition data=AssetDatabase.LoadAssetAtPath<MissionDefinition>(DefinitionPath);
            if(data!=null) return data;
            data=ScriptableObject.CreateInstance<MissionDefinition>(); data.name="LosXVDeLaDestruccion";
            data.Configure("contrato-03","Los XV de la destrucción","Marisol",
                "Rescata recepción, banquetes, pista, escenario, cocina y jardín antes de que llegue el dueño del salón.",ScenePath,
                "Marisol: Debía ser una fiesta elegante. Encontraron un zapato junto al pastel y al DJ durmiendo con el micrófono. Recupera las cinco cosas antes de terminar: $100 extra por cada una.",
                "Marisol: Ya va a la mitad. Mi cuñado dice que él no bailó sobre la mesa. La mesa se niega a declarar. Que el dueño no vea cómo amaneció esto.",
                "Impecable. Ahora sí podemos decir que fue una reunión tranquila. Si preguntan por el zapato del pastel, era decoración conceptual.");
            var settings=new SerializedObject(data); settings.FindProperty("theoreticalPayment").intValue=1600;
            settings.FindProperty("tutorialEnabled").boolValue=false; settings.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(data,DefinitionPath); return data;
        }

        private static void Lighting()
        {
            foreach(Light light in Object.FindObjectsByType<Light>())
                if(light.type==LightType.Directional)
                {
                    light.transform.rotation=Quaternion.Euler(43f,-32f,0f); light.intensity=1.05f;
                    light.color=new Color(1f,.88f,.73f); light.shadows=LightShadows.Soft; RenderSettings.sun=light;
                }
            RenderSettings.skybox=AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Quinta/CieloTarde.mat");
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.62f,.68f,.75f); RenderSettings.ambientEquatorColor=new Color(.61f,.56f,.52f);
            RenderSettings.ambientGroundColor=new Color(.34f,.29f,.27f);
            RenderSettings.fog=true; RenderSettings.fogMode=FogMode.Linear; RenderSettings.fogColor=new Color(.64f,.68f,.7f);
            RenderSettings.fogStartDistance=65f; RenderSettings.fogEndDistance=110f;
        }
    }
}
