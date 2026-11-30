using System;
using System.IO;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Editor
{
    public static class MissionSceneGenerator
    {
        public const string ScenePath = "Assets/_Project/Scenes/Hito3_LaPedaDelViernes.unity";

        [MenuItem("Aqui No Paso Nada/Hito 3/Crear o abrir La peda del viernes")]
        public static void CreateOrOpen()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            if (File.Exists(ScenePath))
                EditorSceneManager.OpenScene(ScenePath);
            else
                Generate(ScenePath);
        }

        [MenuItem("Aqui No Paso Nada/Hito 3/Crear una copia nueva")]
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
            if (!File.Exists(CleaningSceneGenerator.ScenePath))
                throw new FileNotFoundException("Falta la escena aprobada del Hito 2.");
            EnsureFolder(MissionWorldBuilder.MaterialRoot);
            EnsureFolder("Assets/_Project/ScriptableObjects/Missions");
            Scene scene = EditorSceneManager.OpenScene(CleaningSceneGenerator.ScenePath);
            if (!EditorSceneManager.SaveScene(scene, path))
                throw new IOException("No se pudo guardar la copia de la misión.");
            FirstPersonController player = UnityEngine.Object.FindAnyObjectByType<FirstPersonController>();
            Camera camera = player.GetComponentInChildren<Camera>();
            TrashCounter trashCounter = UnityEngine.Object.FindAnyObjectByType<TrashCounter>();
            StainCounter stainCounter = UnityEngine.Object.FindAnyObjectByType<StainCounter>();
            foreach (TrashPickup trash in UnityEngine.Object.FindObjectsByType<TrashPickup>())
                UnityEngine.Object.DestroyImmediate(trash.gameObject);
            foreach (CleanableStain stain in UnityEngine.Object.FindObjectsByType<CleanableStain>())
                UnityEngine.Object.DestroyImmediate(stain.gameObject);
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.name == "Habitación de prueba")
                    UnityEngine.Object.DestroyImmediate(root);
            MissionWorldBuilder.CreateApartment();

            player.gameObject.SetActive(false);
            player.transform.SetPositionAndRotation(new Vector3(0f, 0.05f, -3.9f), Quaternion.identity);
            camera.transform.localRotation = Quaternion.Euler(6f, 0f, 0f);
            PlayerActivityState activity = player.gameObject.AddComponent<PlayerActivityState>();
            FurnitureCarryController carry = player.gameObject.AddComponent<FurnitureCarryController>();
            carry.Configure(camera);
            player.gameObject.SetActive(true);
            var inventorySettings = new SerializedObject(player.GetComponent<ToolInventory>());
            inventorySettings.FindProperty("cleaningSpeedMultiplier").floatValue = 2f;
            inventorySettings.ApplyModifiedPropertiesWithoutUndo();
            trashCounter.Configure(CreateTrash(trashCounter));
            stainCounter.Configure(CreateStains());
            var systems = new GameObject("Contrato 01 · La peda del viernes");
            systems.SetActive(false);
            FurnitureCounter furniture = systems.AddComponent<FurnitureCounter>();
            furniture.Configure(MissionFurnitureBuilder.Create(carry));
            MissionManager mission = systems.AddComponent<MissionManager>();
            mission.Configure(CreateDefinition(path), trashCounter, stainCounter, furniture, activity);
            MissionNotifications notifications = systems.AddComponent<MissionNotifications>();
            notifications.Configure(mission);
            MissionTutorial tutorial = systems.AddComponent<MissionTutorial>();
            tutorial.Configure(mission, trashCounter, stainCounter, carry, furniture,
                player.GetComponent<ToolInventory>(), player.GetComponent<PrototypeInput>());
            MissionSession session = systems.AddComponent<MissionSession>();
            session.Configure(carry);
            systems.SetActive(true);
            MissionFurnitureBuilder.CreateFeedback(furniture);
            MissionHudBuilder.Upgrade(UnityEngine.Object.FindAnyObjectByType<CleaningHud>(), mission, notifications,
                tutorial, session, carry, player.GetComponent<PrototypeInput>(), camera);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, path))
                throw new IOException("No se pudo guardar la misión.");
            AssetDatabase.SaveAssets();
            Debug.Log("Hito 3 generado con 16 residuos, 7 manchas y 2 muebles: " + path);
        }

        private static MissionDefinition CreateDefinition(string scenePath)
        {
            const string path = "Assets/_Project/ScriptableObjects/Missions/LaPedaDelViernes.asset";
            MissionDefinition data = AssetDatabase.LoadAssetAtPath<MissionDefinition>(path);
            if (data != null) return data;
            data = ScriptableObject.CreateInstance<MissionDefinition>();
            data.Configure("contrato-01", "La peda del viernes", "Beto",
                "El departamento quedó hecho un desastre después de una fiesta. Limpia antes de que vuelvan los padres de Beto.",
                scenePath, "Mi jefa vuelve hoy. Éramos cinco... luego aparecieron como treinta. Que no quede ni una pinche prueba.",
                "Encontré mis llaves: estaban adentro del congelador. La silla en la cocina sigue siendo información clasificada.",
                "Quedó de lujo. Si preguntan, aquí no pasó ni madres. ¡Te debo una!");
            AssetDatabase.CreateAsset(data, path);
            return data;
        }

        private static TrashPickup[] CreateTrash(TrashCounter counter)
        {
            Vector3[] positions =
            {
                new Vector3(0.6f, 0.01f, -2.6f), new Vector3(-2f, 0.01f, -1.4f),
                new Vector3(-5.2f, 0.47f, 2.8f), new Vector3(-2.65f, 0.70f, 3f),
                new Vector3(-5.3f, 1.01f, 5.9f), new Vector3(-4.4f, 0.01f, 0.6f),
                new Vector3(-1.1f, 0.01f, 6.3f), new Vector3(1f, 0.01f, -1.8f),
                new Vector3(3.3f, 0.93f, 2.8f), new Vector3(4.85f, 1.01f, 4.25f),
                new Vector3(5.3f, 1.01f, 6.4f), new Vector3(5.1f, 0.01f, 2f),
                new Vector3(1.2f, 0.01f, 4.4f), new Vector3(3.4f, 0.01f, 6.2f),
                new Vector3(0f, 0.01f, -1f), new Vector3(-4.2f, 1.01f, 6.1f)
            };
            string[] types = { "botella", "lata", "caja de comida", "botella", "lata", "vaso", "caja de comida", "lata",
                "botella", "vaso", "caja de comida", "lata", "vaso", "caja de comida", "botella", "lata" };
            var root = new GameObject("Residuos del contrato");
            var items = new TrashPickup[positions.Length];
            Material metal = MissionWorldBuilder.Material("Latas", new Color(0.7f, 0.72f, 0.77f));
            Material plastic = MissionWorldBuilder.Material("Vasos", new Color(0.85f, 0.13f, 0.2f));
            Material cardboard = MissionWorldBuilder.Material("CajasComida", new Color(0.66f, 0.43f, 0.2f));
            GameObject bottle = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/BotellaPrototipo.prefab");
            for (int index = 0; index < positions.Length; index++)
            {
                GameObject item;
                if (types[index] == "botella")
                {
                    item = (GameObject)PrefabUtility.InstantiatePrefab(bottle);
                    item.transform.localScale = Vector3.one * 0.55f;
                }
                else
                {
                    bool box = types[index] == "caja de comida";
                    item = new GameObject();
                    BoxCollider collider = item.AddComponent<BoxCollider>();
                    Vector3 size = box ? new Vector3(0.3f, 0.09f, 0.24f) : new Vector3(0.16f, 0.24f, 0.16f);
                    collider.size = size;
                    collider.center = Vector3.up * size.y * 0.5f;
                    GameObject model = GameObject.CreatePrimitive(box ? PrimitiveType.Cube : PrimitiveType.Cylinder);
                    model.transform.SetParent(item.transform, false);
                    model.transform.localPosition = collider.center;
                    model.transform.localScale = box ? size : new Vector3(size.x, size.y * 0.5f, size.z);
                    model.GetComponent<Renderer>().sharedMaterial = box ? cardboard : types[index] == "lata" ? metal : plastic;
                    UnityEngine.Object.DestroyImmediate(model.GetComponent<Collider>());
                    item.AddComponent<TrashPickup>();
                }
                item.name = "Residuo " + (index + 1).ToString("D2") + " · " + types[index];
                item.transform.SetParent(root.transform, true);
                item.transform.position = positions[index];
                items[index] = item.GetComponent<TrashPickup>();
                items[index].Configure(counter, types[index]);
                if (PrefabUtility.IsPartOfPrefabInstance(items[index]))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(items[index]);
            }
            return items;
        }

        private static CleanableStain[] CreateStains()
        {
            Vector3[] positions = { new Vector3(-3.2f, 0.70f, 3f), new Vector3(-4.7f, 1.01f, 6f),
                new Vector3(4.9f, 1.01f, 5.6f), new Vector3(2.1f, 0.93f, 2.5f),
                new Vector3(-2.9f, 0.012f, 0.1f), new Vector3(4.6f, 0.012f, 0f), new Vector3(-3.2f, 0.012f, 5.3f) };
            Vector2[] sizes = { new Vector2(1.2f, 0.75f), new Vector2(1.05f, 0.55f), new Vector2(1.1f, 1.3f),
                new Vector2(1.1f, 1.2f), new Vector2(1.6f, 1.4f), new Vector2(1.4f, 1.4f), new Vector2(1.5f, 1.3f) };
            var stains = new CleanableStain[positions.Length];
            for (int index = 0; index < stains.Length; index++)
            {
                bool floor = index >= 4;
                StainSurface surface = floor ? StainSurface.Floor : StainSurface.Furniture;
                ToolKind tool = floor ? ToolKind.Mop : ToolKind.Sponge;
                Material material = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/Cleaning/" +
                    (floor ? "ManchaSuelo" : "ManchaMesa") + ".mat");
                stains[index] = CleaningSceneGenerator.CreateStain("beto-mancha-" + (index + 1), surface, tool,
                    positions[index], sizes[index], material, index + 3);
                stains[index].Configure("beto-mancha-" + (index + 1), surface, tool, index == 0 ? 1.5f : 2.5f, index + 3);
                stains[index].name = "Mancha " + (index + 1) + (floor ? " · Suelo" : " · Superficie");
            }
            return stains;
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
