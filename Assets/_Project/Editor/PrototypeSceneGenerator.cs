using System;
using System.IO;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Editor
{
    public static class PrototypeSceneGenerator
    {
        public const string ScenePath = "Assets/_Project/Scenes/Hito1_Prototipo.unity";
        private const string Root = "Assets/_Project";
        private const string BottlePath = Root + "/Prefabs/BotellaPrototipo.prefab";

        [MenuItem("Aqui No Paso Nada/Hito 1/Crear o abrir prototipo")]
        public static void CreateOrOpen()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Detén Play Mode antes de generar la escena.");

            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath);
                Debug.Log("Hito 1: se abrió la escena existente sin sobrescribirla.");
                return;
            }

            GenerateWhenReady(ScenePath, false);
        }

        [MenuItem("Aqui No Paso Nada/Hito 1/Crear una copia nueva")]
        public static void CreateNewCopy()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            GenerateWhenReady(AssetDatabase.GenerateUniqueAssetPath(ScenePath), false);
        }

        public static void GenerateForBatch()
        {
            if (File.Exists(ScenePath))
            {
                Debug.Log("Hito 1: la escena ya existe.");
                EditorApplication.Exit(0);
                return;
            }

            GenerateWhenReady(ScenePath, true);
        }

        private static void GenerateWhenReady(string path, bool exitWhenDone)
        {
            PrototypeTextResources.EnsureAvailable(() =>
            {
                try
                {
                    Generate(path);
                    if (exitWhenDone)
                        EditorApplication.Exit(0);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    if (exitWhenDone)
                        EditorApplication.Exit(1);
                }
            }, message =>
            {
                Debug.LogError(message);
                if (exitWhenDone)
                    EditorApplication.Exit(1);
            });
        }

        private static void Generate(string path)
        {
            EnsureFolders();
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                throw new InvalidOperationException("No se encontró URP/Lit; comprueba el paquete URP.");

            Material floor = GetMaterial("Suelo", new Color(0.55f, 0.31f, 0.18f), shader);
            Material wall = GetMaterial("Pared", new Color(0.94f, 0.77f, 0.49f), shader);
            Material wood = GetMaterial("Mesa", new Color(0.28f, 0.12f, 0.06f), shader);
            Material green = GetMaterial("Botella", new Color(0.08f, 0.42f, 0.22f), shader);
            Material label = GetMaterial("Etiqueta", new Color(1f, 0.85f, 0.37f), shader);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.65f, 0.64f, 0.6f);
            RenderSettings.ambientIntensity = 1f;
            var room = new GameObject("Habitación de prueba");
            CreateBox("Suelo", room.transform, new Vector3(0f, -0.15f, 1f), new Vector3(10f, 0.3f, 10f), floor);
            CreateBox("Pared izquierda", room.transform, new Vector3(-5f, 1.7f, 1f), new Vector3(0.25f, 3.4f, 10f), wall);
            CreateBox("Pared derecha", room.transform, new Vector3(5f, 1.7f, 1f), new Vector3(0.25f, 3.4f, 10f), wall);
            CreateBox("Pared fondo", room.transform, new Vector3(0f, 1.7f, 6f), new Vector3(10f, 3.4f, 0.25f), wall);
            CreateBox("Pared entrada", room.transform, new Vector3(0f, 1.7f, -4f), new Vector3(10f, 3.4f, 0.25f), wall);
            CreateBox("Mesa", room.transform, new Vector3(0f, 0.78f, 0.5f), new Vector3(2.4f, 0.18f, 1.1f), wood);
            foreach (float x in new[] { -0.95f, 0.95f })
            foreach (float z in new[] { 0.12f, 0.88f })
                CreateBox("Pata", room.transform, new Vector3(x, 0.35f, z), new Vector3(0.12f, 0.7f, 0.12f), wood);

            var sunlight = new GameObject("Luz principal");
            sunlight.transform.rotation = Quaternion.Euler(48f, -25f, 0f);
            Light light = sunlight.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.7f;
            light.color = new Color(1f, 0.94f, 0.82f);
            light.shadows = LightShadows.Soft;
            sunlight.AddComponent<UniversalAdditionalLightData>();
            RenderSettings.sun = light;

            var systems = new GameObject("Progreso del prototipo");
            TrashCounter counter = systems.AddComponent<TrashCounter>();
            GameObject bottlePrefab = GetBottlePrefab(green, label);
            var bottle = (GameObject)PrefabUtility.InstantiatePrefab(bottlePrefab, scene);
            bottle.transform.position = new Vector3(0f, 0.87f, 0.5f);
            TrashPickup pickup = bottle.GetComponent<TrashPickup>();
            pickup.Configure(counter);
            PrefabUtility.RecordPrefabInstancePropertyModifications(pickup);
            counter.Configure(new[] { pickup });

            var player = new GameObject("Jugador FPS");
            player.SetActive(false);
            player.transform.position = new Vector3(0f, 0.05f, -2.8f);
            CharacterController character = player.AddComponent<CharacterController>();
            character.height = 1.8f;
            character.radius = 0.3f;
            character.center = new Vector3(0f, 0.9f, 0f);
            character.stepOffset = 0.25f;
            character.slopeLimit = 45f;
            character.skinWidth = 0.03f;
            character.minMoveDistance = 0f;
            player.AddComponent<PrototypeInput>();
            CursorCapture cursor = player.AddComponent<CursorCapture>();
            var cameraObject = new GameObject("Cámara FPS");
            cameraObject.transform.SetParent(player.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 1.62f, 0f);
            cameraObject.transform.localRotation = Quaternion.Euler(8f, 0f, 0f);
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 100f;
            camera.fieldOfView = 75f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.4f, 0.57f, 0.68f);
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<UniversalAdditionalCameraData>();
            player.AddComponent<FirstPersonController>().Configure(cameraObject.transform);
            PlayerInteractor interactor = player.AddComponent<PlayerInteractor>();
            interactor.Configure(camera);
            player.SetActive(true);
            PrototypeHudBuilder.Create(counter, interactor, cursor);

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, path))
                throw new IOException($"No se pudo guardar {path}");

            AssetDatabase.SaveAssets();
            Debug.Log($"Hito 1 generado: {path}. Abre la escena y pulsa Play.");
        }

        private static void EnsureFolders()
        {
            foreach (string folder in new[]
            {
                "Art", "Audio", "Materials", "Materials/Prototype", "Prefabs", "Scenes", "Scripts/Core",
                "Scripts/Player", "Scripts/Interaction", "Scripts/Cleaning", "Scripts/Missions", "Scripts/Economy",
                "Scripts/UI", "Scripts/Saving", "ScriptableObjects", "Settings", "UI", "Editor", "Tests"
            })
            {
                string current = "Assets";
                foreach (string part in ("_Project/" + folder).Split('/'))
                {
                    string next = current + "/" + part;
                    if (!AssetDatabase.IsValidFolder(next))
                        AssetDatabase.CreateFolder(current, part);
                    current = next;
                }
            }
        }

        private static Material GetMaterial(string name, Color color, Shader shader)
        {
            string path = Root + "/Materials/Prototype/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
                return material;

            material = new Material(shader) { name = name, color = color };
            material.SetFloat("_Smoothness", 0.25f);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static GameObject GetBottlePrefab(Material green, Material label)
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(BottlePath);
            if (existing != null)
                return existing;

            var bottle = new GameObject("Botella recogible");
            BoxCollider collider = bottle.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.45f, 0f);
            collider.size = new Vector3(0.33f, 0.9f, 0.33f);
            bottle.AddComponent<TrashPickup>();
            CreateBottlePart("Cuerpo", bottle.transform, new Vector3(0f, 0.31f, 0f), new Vector3(0.3f, 0.31f, 0.3f), green);
            CreateBottlePart("Etiqueta", bottle.transform, new Vector3(0f, 0.31f, 0f), new Vector3(0.305f, 0.12f, 0.305f), label);
            CreateBottlePart("Cuello", bottle.transform, new Vector3(0f, 0.72f, 0f), new Vector3(0.13f, 0.14f, 0.13f), green);
            CreateBottlePart("Tapa", bottle.transform, new Vector3(0f, 0.88f, 0f), new Vector3(0.15f, 0.035f, 0.15f), label);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(bottle, BottlePath);
            UnityEngine.Object.DestroyImmediate(bottle);
            return prefab;
        }

        private static void CreateBottlePart(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = material;
            UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
        }

        private static void CreateBox(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = position;
            box.transform.localScale = scale;
            box.GetComponent<Renderer>().sharedMaterial = material;
        }
    }
}
