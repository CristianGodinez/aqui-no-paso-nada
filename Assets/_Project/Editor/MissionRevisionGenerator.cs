using System;
using System.IO;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Editor
{
    public static class MissionRevisionGenerator
    {
        public const string ScenePath = "Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity";
        public const string DefinitionPath = "Assets/_Project/ScriptableObjects/Missions/LaPedaDelViernes_Revision.asset";

        [MenuItem("Aqui No Paso Nada/Hito 3.5/Crear o abrir escenario revisado")]
        public static void CreateOrOpen()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (File.Exists(ScenePath)) EditorSceneManager.OpenScene(ScenePath);
            else Generate(ScenePath);
        }

        [MenuItem("Aqui No Paso Nada/Hito 3.5/Crear una copia nueva")]
        public static void CreateCopy()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                Generate(AssetDatabase.GenerateUniqueAssetPath(ScenePath));
        }

        public static void GenerateForBatch()
        {
            try
            {
                if (!File.Exists(ScenePath)) Generate(ScenePath);
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }

        private static void Generate(string path)
        {
            if (File.Exists(path)) throw new IOException("El generador no sobrescribe escenas existentes.");
            if (!File.Exists(MissionSceneGenerator.ScenePath)) throw new FileNotFoundException("Falta Hito 3 aprobado.");
            EnsureFolder(RevisionGeometry.MaterialRoot);
            Scene scene = EditorSceneManager.OpenScene(MissionSceneGenerator.ScenePath);
            if (!EditorSceneManager.SaveScene(scene, path)) throw new IOException("No se pudo guardar la copia de Hito 3.");
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.name == "Departamento de Beto") UnityEngine.Object.DestroyImmediate(root);
            Transform apartment = ApartmentRevisionBuilder.Create();
            PartySetDressingBuilder.Create(apartment);
            RevisedObjectivesBuilder.Arrange();
            foreach (TrashPickup item in UnityEngine.Object.FindObjectsByType<TrashPickup>())
                if (PrefabUtility.IsPartOfPrefabInstance(item))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(item.transform);
            FirstPersonController player = UnityEngine.Object.FindAnyObjectByType<FirstPersonController>();
            player.transform.SetPositionAndRotation(new Vector3(0f, 0.05f, -3.5f), Quaternion.identity);
            Camera camera = player.GetComponentInChildren<Camera>();
            camera.transform.localRotation = Quaternion.Euler(6f, -6f, 0f);
            MissionManager mission = UnityEngine.Object.FindAnyObjectByType<MissionManager>();
            MissionDefinition data = UnityEngine.Object.Instantiate(mission.Definition);
            data.name = "La peda del viernes · escenario revisado";
            data.Configure(data.Identifier, data.Title, data.Client, data.Description, path,
                data.Introduction, data.MidpointMessage, data.CompletionMessage);
            AssetDatabase.CreateAsset(data, AssetDatabase.GenerateUniqueAssetPath(DefinitionPath));
            mission.Configure(data, UnityEngine.Object.FindAnyObjectByType<TrashCounter>(),
                UnityEngine.Object.FindAnyObjectByType<StainCounter>(), UnityEngine.Object.FindAnyObjectByType<FurnitureCounter>(),
                player.GetComponent<PlayerActivityState>());
            Physics.SyncTransforms();
            EditorSceneManager.MarkSceneDirty(scene);
            LaDesveladaInstaller.ApplyToLoadedScene();
            PresentationCleanup.ApplyToLoadedScene();
            if (!EditorSceneManager.SaveScene(scene, path)) throw new IOException("No se pudo guardar la revisión.");
            AssetDatabase.SaveAssets();
            Debug.Log("Hito 3.5 generado: 16 residuos, 7 manchas y 2 muebles; mecánicas aprobadas conservadas. " + path);
        }

        private static void EnsureFolder(string path)
        {
            string current = "Assets";
            foreach (string part in path.Substring(7).Split('/'))
            {
                string next = current + "/" + part;
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, part);
                current = next;
            }
        }
    }
}
