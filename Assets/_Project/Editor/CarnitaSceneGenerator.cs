using System;
using System.IO;
using System.Linq;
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
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class CarnitaSceneGenerator
    {
        public const string ScenePath = "Assets/_Project/Scenes/Hito4B_LaCarnita.unity";
        public const string DefinitionPath = "Assets/_Project/ScriptableObjects/Missions/LaCarnita.asset";

        [MenuItem("Aqui No Paso Nada/Hito 4B/Crear o abrir La carnita")]
        public static void CreateOrOpen()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!File.Exists(ScenePath)) Generate();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void GenerateForBatch()
        {
            try
            {
                if (!File.Exists(ScenePath)) Generate();
                else CarnitaCampaignBuilder.Install();
                EditorApplication.Exit(0);
            }
            catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }

        private static void Generate()
        {
            if (File.Exists(ScenePath)) throw new IOException("El generador no sobrescribe La carnita existente.");
            CampaignAssetsBuilder.EnsureFolder(CarnitaGeometry.MaterialRoot);
            Scene scene = EditorSceneManager.OpenScene(MissionRevisionGenerator.ScenePath);
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("No se pudo crear la escena independiente.");
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.name == "Departamento revisado · Hito 3.5") Object.DestroyImmediate(root);
            foreach (TrashPickup item in Object.FindObjectsByType<TrashPickup>()) Object.DestroyImmediate(item.gameObject);
            foreach (CleanableStain item in Object.FindObjectsByType<CleanableStain>()) Object.DestroyImmediate(item.gameObject);
            foreach (CarryableFurniture item in Object.FindObjectsByType<CarryableFurniture>())
            {
                Object.DestroyImmediate(item.Destination.gameObject); Object.DestroyImmediate(item.gameObject);
            }
            foreach (BonusPickup item in Object.FindObjectsByType<BonusPickup>(FindObjectsInactive.Include)) Object.DestroyImmediate(item.gameObject);
            CarnitaWorldBuilder.Create();
            FirstPersonController player = Object.FindAnyObjectByType<FirstPersonController>();
            player.transform.SetPositionAndRotation(new Vector3(0f, .035f, -4.6f), Quaternion.identity);
            player.GetComponentInChildren<Camera>().transform.localRotation = Quaternion.Euler(5f, -12f, 0f);
            TrashCounter trash = Object.FindAnyObjectByType<TrashCounter>();
            StainCounter stains = Object.FindAnyObjectByType<StainCounter>();
            FurnitureCounter furniture = Object.FindAnyObjectByType<FurnitureCounter>();
            trash.Configure(CarnitaObjectivesBuilder.Trash(trash));
            stains.Configure(CarnitaObjectivesBuilder.Stains());
            furniture.Configure(CarnitaObjectivesBuilder.Chairs(player.GetComponent<FurnitureCarryController>()));
            BonusObjectives bonuses = Object.FindAnyObjectByType<BonusObjectives>(FindObjectsInactive.Include);
            CarnitaObjectivesBuilder.Bonuses(bonuses);
            MissionManager mission = Object.FindAnyObjectByType<MissionManager>();
            mission.name = "Contrato 02 · La carnita se salió de control";
            mission.Configure(Definition(), trash, stains, furniture, player.GetComponent<PlayerActivityState>());
            ConfigureCampaign(mission, player.GetComponent<ToolInventory>(), bonuses);
            Physics.SyncTransforms();
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("No se pudo guardar La carnita.");
            CarnitaCampaignBuilder.Install();
            AssetDatabase.SaveAssets();
            Debug.Log("Hito 4B generado: 28 residuos, 12 manchas, 4 sillas y 5 extras. Escenas anteriores conservadas.");
        }

        private static MissionDefinition Definition()
        {
            MissionDefinition data = AssetDatabase.LoadAssetAtPath<MissionDefinition>(DefinitionPath);
            if (data != null) return data;
            data = ScriptableObject.CreateInstance<MissionDefinition>();
            data.Configure("contrato-02", "La carnita se salió de control", "Toño",
                "Limpia patio, asador, terraza y servicio. Guarda los cinco objetos personales antes de terminar los obligatorios.", ScenePath,
                "Carnal, te juro que solo invité a seis. No sé quién trajo un inflable. Patio, asador, terraza y servicio: todo se salió de control.",
                "Si encuentras unas pinzas de asador, son mías. Si encuentras un diente, ese no. Mi cartera, llaves, celular y bocina también pagan extra.",
                "No sé qué chingados pasó aquí, pero quedó mejor que antes. ¡Hasta el inflable parece arrepentido!");
            var settings = new SerializedObject(data);
            settings.FindProperty("theoreticalPayment").intValue = 850;
            settings.FindProperty("tutorialEnabled").boolValue = false;
            settings.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(data, DefinitionPath); return data;
        }

        private static void ConfigureCampaign(MissionManager mission, ToolInventory inventory, BonusObjectives bonuses)
        {
            CampaignMissionBridge bridge = Object.FindAnyObjectByType<CampaignMissionBridge>();
            var bindings = new SerializedObject(bridge);
            TMP_Text label = (TMP_Text)bindings.FindProperty("bonusLabel").objectReferenceValue;
            Button claim = (Button)bindings.FindProperty("claimButton").objectReferenceValue;
            bridge.Configure(mission, Object.FindAnyObjectByType<MissionHud>(), inventory, bonuses, label, claim,
                "Llaves: entrada · Celular: terraza · Cartera: hielera azul\nPinzas: preparación · Bocina: servicio");
            label.fontSize = 18f;
            ((RectTransform)label.transform.parent).sizeDelta = new Vector2(790f, 146f);
            label.rectTransform.sizeDelta = new Vector2(760f, 138f);
            bridge.name = "Integración de campaña · La carnita";
        }
    }
}
