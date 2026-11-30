using System;
using System.IO;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace AquiNoPasoNada.Editor
{
    public static class CleaningSceneGenerator
    {
        public const string ScenePath = "Assets/_Project/Scenes/Hito2_Limpieza.unity";
        private const string Root = "Assets/_Project";

        [MenuItem("Aqui No Paso Nada/Hito 2/Crear o abrir limpieza")]
        public static void CreateOrOpen()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            if (File.Exists(ScenePath))
                EditorSceneManager.OpenScene(ScenePath);
            else
                Generate(ScenePath);
        }

        [MenuItem("Aqui No Paso Nada/Hito 2/Crear una copia nueva")]
        public static void CreateCopy()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                Generate(AssetDatabase.GenerateUniqueAssetPath(ScenePath));
        }

        public static void GenerateForBatch()
        {
            try
            {
                if (!File.Exists(ScenePath))
                    Generate(ScenePath);
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }

        private static void Generate(string destination)
        {
            if (!File.Exists(PrototypeSceneGenerator.ScenePath))
                throw new FileNotFoundException("Falta la escena aprobada del Hito 1.");
            foreach (string folder in new[] { "Materials/Cleaning", "Audio/Prototype", "ScriptableObjects/Tools" })
                EnsureFolder(Root + "/" + folder);

            Scene scene = EditorSceneManager.OpenScene(PrototypeSceneGenerator.ScenePath);
            if (!EditorSceneManager.SaveScene(scene, destination))
                throw new IOException("No se pudo crear la copia del Hito 1.");
            FirstPersonController player = UnityEngine.Object.FindAnyObjectByType<FirstPersonController>();
            Camera camera = player.GetComponentInChildren<Camera>();
            player.gameObject.SetActive(false);
            ToolDefinition[] definitions = CreateToolDefinitions();
            GameObject[] views = CreateToolViews(camera.transform);
            ToolInventory tools = player.gameObject.AddComponent<ToolInventory>();
            tools.Configure(definitions, views);
            player.gameObject.AddComponent<TrashBagInteractionGate>();
            ToolCleaningController cleaning = player.gameObject.AddComponent<ToolCleaningController>();
            cleaning.Configure(camera);
            player.gameObject.SetActive(true);

            Texture2D preview = CreatePreview();
            Material tableDirt = GetMaterial("ManchaMesa", "Universal Render Pipeline/Unlit", new Color(0.23f, 0.055f, 0.015f), true);
            Material floorDirt = GetMaterial("ManchaSuelo", "Universal Render Pipeline/Unlit", new Color(0.09f, 0.13f, 0.035f), true);
            tableDirt.SetTexture("_BaseMap", preview);
            floorDirt.SetTexture("_BaseMap", preview);
            EditorUtility.SetDirty(tableDirt);
            EditorUtility.SetDirty(floorDirt);
            CleanableStain table = CreateStain("mesa-beto-01", StainSurface.Furniture, ToolKind.Sponge,
                new Vector3(-0.6f, 0.88f, 0.5f), new Vector2(1.05f, 0.8f), tableDirt, 1);
            CleanableStain floor = CreateStain("suelo-beto-01", StainSurface.Floor, ToolKind.Mop,
                new Vector3(1.7f, 0.012f, 1.4f), new Vector2(1.5f, 1.5f), floorDirt, 2);
            var progress = new GameObject("Progreso de manchas");
            StainCounter counter = progress.AddComponent<StainCounter>();
            counter.Configure(new[] { table, floor });
            CleaningHudBuilder.Upgrade(UnityEngine.Object.FindAnyObjectByType<PrototypeHud>(), counter, tools, cleaning);
            CreateFeedback(cleaning, counter);

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, destination))
                throw new IOException("No se pudo guardar la escena de limpieza.");
            AssetDatabase.SaveAssets();
            Debug.Log("Hito 2 generado: " + destination);
        }

        private static ToolDefinition[] CreateToolDefinitions()
        {
            AudioClip sponge = AssetDatabase.LoadAssetAtPath<AudioClip>(UsabilityAudioAssets.SpongePath) ?? PrototypeCleaningAudio.Create(Root + "/Audio/Prototype/FrotarEsponja.wav", false, 3f);
            AudioClip mop = AssetDatabase.LoadAssetAtPath<AudioClip>(UsabilityAudioAssets.MopPath) ?? PrototypeCleaningAudio.Create(Root + "/Audio/Prototype/FrotarTrapeador.wav", false, 1.5f);
            AudioClip complete = PrototypeCleaningAudio.Create(Root + "/Audio/Prototype/ManchaLimpia.wav", true, 1f);
            ToolDefinition Create(ToolKind kind, string label, float speed, float radius, AudioClip loop)
            {
                string path = Root + "/ScriptableObjects/Tools/" + kind + ".asset";
                ToolDefinition definition = AssetDatabase.LoadAssetAtPath<ToolDefinition>(path);
                if (definition != null)
                    return definition;
                definition = ScriptableObject.CreateInstance<ToolDefinition>();
                definition.Configure(kind, label, speed, radius, loop, complete);
                AssetDatabase.CreateAsset(definition, path);
                return definition;
            }
            return new[]
            {
                Create(ToolKind.TrashBag, "Bolsa de basura", 1f, 0.1f, null),
                Create(ToolKind.Sponge, "Esponja", 1f, 0.2f, sponge),
                Create(ToolKind.Mop, "Trapeador", 1.15f, 0.29f, mop)
            };
        }

        internal static CleanableStain CreateStain(string id, StainSurface surface, ToolKind tool,
            Vector3 position, Vector2 size, Material material, int seed)
        {
            GameObject stain = GameObject.CreatePrimitive(PrimitiveType.Quad);
            stain.name = tool == ToolKind.Mop ? "Mancha de suelo · Trapeador" : "Mancha de mesa · Esponja";
            stain.SetActive(false);
            stain.transform.position = position;
            stain.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            stain.transform.localScale = new Vector3(size.x, size.y, 1f);
            stain.GetComponent<Renderer>().sharedMaterial = material;
            CleanableStain component = stain.AddComponent<CleanableStain>();
            component.Configure(id, surface, tool, 1.1f, seed);
            stain.SetActive(true);
            return component;
        }

        private static GameObject[] CreateToolViews(Transform camera)
        {
            Material black = GetMaterial("Bolsa", "Universal Render Pipeline/Lit", new Color(0.04f, 0.06f, 0.07f));
            Material yellow = GetMaterial("Esponja", "Universal Render Pipeline/Lit", new Color(1f, 0.75f, 0.12f));
            Material wood = GetMaterial("Mango", "Universal Render Pipeline/Lit", new Color(0.48f, 0.25f, 0.12f));
            Material cloth = GetMaterial("Trapeador", "Universal Render Pipeline/Lit", new Color(0.8f, 0.9f, 0.78f));
            var views = new GameObject[3];
            for (int index = 0; index < views.Length; index++)
            {
                views[index] = new GameObject("Herramienta " + (ToolKind)index);
                views[index].layer = 2;
                views[index].transform.SetParent(camera, false);
                views[index].transform.localPosition = new Vector3(0.36f, -0.32f, 0.65f);
            }
            AddViewPart(views[0].transform, PrimitiveType.Sphere, Vector3.zero, new Vector3(0.25f, 0.32f, 0.22f), black);
            AddViewPart(views[0].transform, PrimitiveType.Cylinder, new Vector3(0f, 0.18f, 0f), new Vector3(0.05f, 0.04f, 0.05f), black);
            AddViewPart(views[1].transform, PrimitiveType.Cube, Vector3.zero, new Vector3(0.25f, 0.07f, 0.16f), yellow);
            AddViewPart(views[2].transform, PrimitiveType.Cylinder, new Vector3(0.03f, 0.04f, 0.08f), new Vector3(0.025f, 0.27f, 0.025f), wood);
            AddViewPart(views[2].transform, PrimitiveType.Cube, new Vector3(0.03f, -0.25f, 0.08f), new Vector3(0.27f, 0.07f, 0.16f), cloth);
            return views;
        }

        private static void AddViewPart(Transform parent, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.layer = 2;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = material;
            UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
        }

        private static void CreateFeedback(ToolCleaningController cleaning, StainCounter counter)
        {
            var emitter = new GameObject("Contacto de limpieza");
            emitter.SetActive(false);
            AudioSource loop = emitter.AddComponent<AudioSource>();
            loop.loop = true;
            loop.playOnAwake = false;
            loop.volume = 0.3f;
            AudioSource confirmation = emitter.AddComponent<AudioSource>();
            confirmation.playOnAwake = false;
            confirmation.volume = 0.35f;
            ParticleSystem particles = emitter.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.playOnAwake = false;
            main.startLifetime = 0.2f;
            main.startSize = 0.018f;
            main.startSpeed = 0.07f;
            main.startColor = new Color(0.9f, 1f, 0.87f, 0.7f);
            main.maxParticles = 32;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 16f;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.radius = 0.035f;
            particles.GetComponent<ParticleSystemRenderer>().sharedMaterial =
                GetMaterial("Contacto", "Universal Render Pipeline/Particles/Unlit", new Color(0.85f, 1f, 0.9f, 0.65f), true);
            emitter.AddComponent<CleaningFeedback>().Configure(cleaning, counter, loop, confirmation, particles);
            emitter.SetActive(true);
        }

        private static Texture2D CreatePreview()
        {
            string path = Root + "/Materials/Cleaning/ManchaPreview.png";
            Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing != null)
                return existing;
            var mask = new DirtMask(128, 1);
            var texture = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            texture.SetPixels32(mask.Pixels);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material GetMaterial(string name, string shaderName, Color color, bool transparent = false)
        {
            string path = Root + "/Materials/Cleaning/" + name + ".mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
                return existing;
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
                throw new InvalidOperationException("Falta el shader " + shaderName);
            var material = new Material(shader) { name = name, color = color };
            if (transparent)
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                material.SetFloat("_ZWrite", 0f);
                material.SetFloat("_Cull", (float)CullMode.Off);
                material.SetOverrideTag("RenderType", "Transparent");
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = (int)RenderQueue.Transparent;
            }
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void EnsureFolder(string path)
        {
            string current = "Assets";
            foreach (string part in path.Substring(7).Split('/'))
            {
                string next = current + "/" + part;
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, part);
                current = next;
            }
        }
    }
}
