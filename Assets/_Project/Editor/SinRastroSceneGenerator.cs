using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Editor
{
    public static class SinRastroSceneGenerator
    {
        public const string ScenePath = "Assets/_Project/Scenes/Hito4A_SinRastro.unity";
        [MenuItem("Aqui No Paso Nada/Hito 4A/Crear o abrir SinRastro")]
        public static void CreateOrOpen()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!File.Exists(ScenePath)) Generate();
            EditorSceneManager.OpenScene(ScenePath);
        }
        public static void GenerateForBatch()
        {
            try { Generate(); EditorApplication.Exit(0); }
            catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }
        private static void Generate()
        {
            CampaignCatalog catalog = CampaignAssetsBuilder.Create();
            CampaignSceneIntegration.Install();
            if (!File.Exists(ScenePath))
            {
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var session = new GameObject("Sesión de empresa"); session.SetActive(false);
                session.AddComponent<CampaignSession>().Configure(catalog); session.SetActive(true);
                var camera = new GameObject("Cámara SinRastro"); camera.transform.position = new Vector3(0f, 0f, -10f);
                Camera view = camera.AddComponent<Camera>(); view.orthographic = true; view.clearFlags = CameraClearFlags.SolidColor;
                view.backgroundColor = SinRastroUiBuilder.Ink; camera.AddComponent<UniversalAdditionalCameraData>();
                SinRastroUiBuilder.Create();
                var events = new GameObject("EventSystem SinRastro"); events.SetActive(false);
                events.AddComponent<EventSystem>(); events.AddComponent<InputSystemUIInputModule>().UnassignActions(); events.SetActive(true);
                EditorSceneManager.SaveScene(scene, ScenePath);
            }
            EditorBuildSettingsScene[] existing = EditorBuildSettings.scenes;
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true), new EditorBuildSettingsScene(MissionRevisionGenerator.ScenePath, true) }
                .Concat(existing.Where(item => item.path != ScenePath && item.path != MissionRevisionGenerator.ScenePath)).ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("Hito 4A generado: SinRastro, datos de campaña e integración aditiva en Hito 3.5.");
        }
    }
}
