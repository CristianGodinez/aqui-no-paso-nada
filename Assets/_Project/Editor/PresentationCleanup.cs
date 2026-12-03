using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class PresentationCleanup
    {
        public const string Work = "C:/Proyectos/AquiNoPasoNada/Logs/PresentationCleanup/";
        public const string CompletionAudio = "Assets/_Project/Audio/Hito5C/TareaCompletada_Usuario.mp3";
        private static readonly HashSet<string> RemovedPieces = new HashSet<string>
        {
            "Maceta de barro", "Borde de maceta", "Tierra", "Hoja de planta", "Tallo de planta", "Hoja estilizada",
            "Letrero de la reunión", "Marco de foto", "Pizarrón del refri", "Corcho de pendientes",
            "Cartel de bienvenida", "Caballete de bienvenida", "Cartel de recepción", "Caballete de recepción"
        };

        public static bool IsDecorativeText(TextMeshPro text) => text.name != "Pizza para la peda" &&
            text.GetComponentInParent<FurnitureStack>() == null && text.name != "Identidad del extra" && text.name != "Distintivo de objeto personal";

        public static bool IsRemovedPiece(string name) => RemovedPieces.Contains(name);

        public static void ApplyForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                var changed = new HashSet<string>();
                foreach (string name in ColoniaAssetPipeline.Scenes)
                {
                    string path = "Assets/_Project/Scenes/" + name + ".unity";
                    Scene scene = EditorSceneManager.OpenScene(path);
                    string before = JsonUtility.ToJson(new Objectives { items = InspectLoaded(scene).objectives });
                    foreach (string asset in ApplyToLoadedScene()) changed.Add(asset);
                    string after = JsonUtility.ToJson(new Objectives { items = InspectLoaded(scene).objectives });
                    if (before != after) throw new InvalidOperationException("Se modificaron objetivos en " + name);
                    EditorSceneManager.MarkSceneDirty(scene);
                    if (!EditorSceneManager.SaveScene(scene)) throw new IOException(path);
                    changed.Add(path);
                }
                AssetDatabase.SaveAssets();
                File.WriteAllText(Work + "Changed.json", JsonUtility.ToJson(new ChangedAssets { paths = changed.OrderBy(item => item).ToArray() }, true));
                File.WriteAllText(Work + "After.json", JsonUtility.ToJson(new Inspection { scenes = ColoniaAssetPipeline.Scenes.Select(Inspect).ToArray() }, true));
                EditorApplication.Exit(0);
            }
            catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }

        public static string[] ApplyToLoadedScene()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!ColoniaAssetPipeline.Scenes.Contains(scene.name)) return Array.Empty<string>();
            Transform[] all = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Transform>(true)).ToArray();
            var affected = new Dictionary<Transform, HashSet<Material>>();
            void Hide(GameObject obj)
            {
                foreach (MeshRenderer renderer in obj.GetComponentsInChildren<MeshRenderer>(true))
                {
                    Transform root = renderer.transform.root;
                    if (!affected.TryGetValue(root, out var materials)) affected.Add(root, materials = new HashSet<Material>());
                    if (renderer.sharedMaterial != null && renderer.shadowCastingMode != ShadowCastingMode.Off) materials.Add(renderer.sharedMaterial);
                    renderer.enabled = false;
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                    if (PrefabUtility.IsPartOfPrefabInstance(renderer)) PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                }
                foreach (Collider collider in obj.GetComponentsInChildren<Collider>(true))
                {
                    collider.enabled = false;
                    if (PrefabUtility.IsPartOfPrefabInstance(collider)) PrefabUtility.RecordPrefabInstancePropertyModifications(collider);
                }
                obj.SetActive(false);
                if (PrefabUtility.IsPartOfPrefabInstance(obj)) PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
            }
            foreach (Transform item in all)
            {
                TextMeshPro text = item.GetComponent<TextMeshPro>();
                if (text != null && IsDecorativeText(text) || RemovedPieces.Contains(item.name)) Hide(item.gameObject);
            }
            foreach (Transform car in all.Where(item => item.name == "Automóvil de invitados" || item.name == "Automóvil de vecino"))
            {
                foreach (Transform child in car.Cast<Transform>().Where(item => item.name != "Vocho_Visual").ToArray()) Hide(child.gameObject);
                foreach (Collider collider in car.GetComponents<Collider>())
                {
                    collider.enabled = false;
                    if (PrefabUtility.IsPartOfPrefabInstance(collider)) PrefabUtility.RecordPrefabInstancePropertyModifications(collider);
                }
                if (car.Find("Vocho_Visual") != null) continue;
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ColoniaAssetPipeline.Prefabs + "/Vocho.prefab");
                if (prefab == null) throw new InvalidOperationException("Falta el prefab compartido del vocho.");
                var visual = (GameObject)PrefabUtility.InstantiatePrefab(prefab, car);
                visual.name = "Vocho_Visual";
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localRotation = Quaternion.Euler(0f, car.name == "Automóvil de invitados" ? 180f : 0f, 0f);
                PrefabUtility.RecordPrefabInstancePropertyModifications(visual);
                PrefabUtility.RecordPrefabInstancePropertyModifications(visual.transform);
            }
            RemoveApartmentBackdropColliders();
            PlaytestArtAssets.RestoreCollectiblePosters();
            var changed = new HashSet<string>();
            foreach (var pair in affected)
            foreach (Material material in pair.Value)
            {
                MeshRenderer batch = pair.Key.GetComponentsInChildren<MeshRenderer>(true).SingleOrDefault(item => item.name == "Geometría agrupada · " + material.name);
                if (batch == null) continue;
                if (EnvironmentMeshBaker.RebuildMaterials(pair.Key, material)) changed.Add(AssetDatabase.GetAssetPath(batch.GetComponent<MeshFilter>().sharedMesh));
            }
            Physics.SyncTransforms();
            return changed.ToArray();
        }

        internal static bool RemoveApartmentBackdropColliders()
        {
            if (SceneManager.GetActiveScene().path != MissionRevisionGenerator.ScenePath) return false;
            Transform exterior = Object.FindObjectsByType<Transform>().Single(item => item.name == "Colonia del departamento · Hito 5A");
            Collider[] colliders = exterior.GetComponentsInChildren<Collider>(true);
            foreach (Collider collider in colliders)
            {
                if (collider.transform.GetComponentsInParent<Transform>().All(item => item.name != "Vocho_Visual"))
                    throw new InvalidOperationException("Collider inesperado en la colonia de fondo: " + collider.name);
                Object.DestroyImmediate(collider);
            }
            return colliders.Length > 0;
        }

        public static void InspectForBatch()
        {
            ColoniaAssetPipeline.RequireCopy();
            try
            {
                Directory.CreateDirectory(Work);
                var report = new Inspection { scenes = ColoniaAssetPipeline.Scenes.Select(Inspect).ToArray() };
                File.WriteAllText(Work + "Before.json", JsonUtility.ToJson(report, true));
                EditorApplication.Exit(0);
            }
            catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }

        private static SceneInspection Inspect(string name)
        {
            Scene scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + name + ".unity");
            return InspectLoaded(scene);
        }

        private static SceneInspection InspectLoaded(Scene scene)
        {
            Transform[] all = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Transform>(true)).ToArray();
            return new SceneInspection
            {
                name = scene.name,
                texts = all.Select(item => item.GetComponent<TextMeshPro>()).Where(item => item != null)
                    .Select(item => new TextInfo { path = Hierarchy(item.transform), text = item.text, active = item.gameObject.activeInHierarchy }).ToArray(),
                plants = all.Where(item => item.name.Contains("planta") || item.name.Contains("Maceta") || item.name.Contains("maceta"))
                    .Select(item => Hierarchy(item)).ToArray(),
                cars = all.Where(item => item.name.Contains("Automóvil") || item.name.Contains("Vocho"))
                    .Select(item => Hierarchy(item)).ToArray(),
                objectives = all.SelectMany(item => item.GetComponents<MonoBehaviour>()).Where(item => item is TrashPickup || item is CleanableStain || item is CarryableFurniture)
                    .Select(item => new ObjectiveInfo { id = item is TrashPickup trash ? trash.Identifier : item is CleanableStain stain ? stain.Identifier : ((CarryableFurniture)item).Identifier,
                        type = item.GetType().Name, position = item.transform.position, rotation = item.transform.rotation, scale = item.transform.localScale }).OrderBy(item => item.type).ThenBy(item => item.id).ToArray()
            };
        }

        private static string Hierarchy(Transform value) => value.parent != null ? Hierarchy(value.parent) + "/" + value.name : value.name;
        [Serializable] private sealed class Inspection { public SceneInspection[] scenes; }
        [Serializable] private sealed class SceneInspection { public string name; public TextInfo[] texts; public string[] plants, cars; public ObjectiveInfo[] objectives; }
        [Serializable] private sealed class TextInfo { public string path, text; public bool active; }
        [Serializable] private sealed class Objectives { public ObjectiveInfo[] items; }
        [Serializable] private sealed class ChangedAssets { public string[] paths; }
        [Serializable] private sealed class ObjectiveInfo { public string id, type; public Vector3 position, scale; public Quaternion rotation; }
    }
}
