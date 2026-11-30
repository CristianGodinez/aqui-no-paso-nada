using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class QuintaChairPartyLayout
    {
        public const string SettingsPath = "Assets/_Project/ScriptableObjects/Missions/QuintaSillasFiesta.asset";
        private const string RootName = "Organización de sillas · Fiesta";

        [MenuItem("Aqui No Paso Nada/Hito 4B.5/Ampliar sillas y configurar pilas de la quinta")]
        public static void UpdateScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(LevelTwoChairCorrection.OfficialScenePath);
            LevelTwoChairCorrection.ApplyToLoadedScene(); ApplyToLoadedScene();
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar la ampliación de sillas.");
            AssetDatabase.SaveAssets(); Selection.activeObject = AssetDatabase.LoadAssetAtPath<QuintaChairLayoutSettings>(SettingsPath);
        }

        public static void UpdateForBatch()
        {
            try { UpdateScene(); EditorApplication.Exit(0); }
            catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }

        public static void ApplyToLoadedScene()
        {
            if (SceneManager.GetActiveScene().path != LevelTwoChairCorrection.OfficialScenePath) throw new InvalidOperationException("Se requiere la quinta oficial.");
            CarryableFurniture[] existing = Object.FindObjectsByType<CarryableFurniture>();
            foreach (int id in Enumerable.Range(1, 4)) if (!existing.Any(item => item.Identifier == "carnita-silla-" + id)) throw new InvalidOperationException("Falta un objetivo original.");
            QuintaChairLayoutSettings settings = Settings(existing.Single(item => item.Identifier == "carnita-silla-1").transform.localScale);
            if (settings.chairsPerStack < 1 || settings.stackPositions.Length < 1 || settings.chairScale.x <= 0f || settings.chairScale.y <= 0f || settings.chairScale.z <= 0f)
                throw new InvalidOperationException("La configuración de sillas requiere escala, capacidad y zonas válidas.");
            if (existing.Length > settings.TotalChairs) throw new InvalidOperationException("No se eliminan objetivos existentes al reducir la configuración.");
            EditorUtility.SetDirty(settings);
            GameObject rootObject = SceneManager.GetActiveScene().GetRootGameObjects().SingleOrDefault(item => item.name == RootName);
            if (rootObject == null) rootObject = new GameObject(RootName);
            Transform root = rootObject.transform;
            var stacks = new FurnitureStack[settings.stackPositions.Length];
            for (int i = 0; i < stacks.Length; i++) stacks[i] = CreateStack(root, settings, i);
            GameObject prefab = MeshyChairAssets.EnsurePrefab();
            GameObject visual = AssetDatabase.LoadAssetAtPath<GameObject>(MeshyChairAssets.VisualPath);
            Material ghost = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/MissionH3/DestinoSillas.mat");
            FurnitureCarryController carrier = Object.FindAnyObjectByType<FurnitureCarryController>();
            var items = new CarryableFurniture[settings.TotalChairs];
            for (int i = 0; i < items.Length; i++)
            {
                string id = "carnita-silla-" + (i + 1);
                CarryableFurniture chair = existing.SingleOrDefault(item => item.Identifier == id);
                if (chair == null)
                {
                    Vector3 start = FindStart(settings, Quaternion.Euler(0f, i * 47f - 21f, 0f));
                    var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root); model.SetActive(false);
                    model.name = "Silla Meshy " + (i + 1).ToString("00"); model.transform.SetPositionAndRotation(start, Quaternion.Euler(0f, i * 47f - 21f, 0f));
                    var marker = new GameObject("Silueta silla " + (i + 1)); marker.transform.SetParent(root, false); marker.layer = 2; marker.SetActive(false);
                    GameObject outline = (GameObject)PrefabUtility.InstantiatePrefab(visual, marker.transform);
                    foreach (Transform part in outline.GetComponentsInChildren<Transform>(true)) { part.gameObject.layer = 2; PrefabUtility.RecordPrefabInstancePropertyModifications(part.gameObject); }
                    foreach (MeshRenderer renderer in outline.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        renderer.sharedMaterials = Enumerable.Repeat(ghost, renderer.sharedMaterials.Length).ToArray();
                        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; renderer.receiveShadows = false;
                        PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                    }
                    chair = model.GetComponent<CarryableFurniture>(); chair.Configure(id, carrier, marker.transform, marker);
                    model.SetActive(true);
                }
                chair.transform.localScale = settings.chairScale; chair.MarkerTransform.localScale = settings.chairScale;
                var dimensions = new SerializedObject(chair); dimensions.FindProperty("placementSize").vector3Value = MeshyChairAssets.Size + settings.placementPadding;
                dimensions.ApplyModifiedPropertiesWithoutUndo();
                FurnitureStack stack = i < 4 ? null : stacks[(i - 4) / settings.chairsPerStack]; chair.ConfigureStack(stack);
                if (stack != null) chair.MarkerTransform.SetPositionAndRotation(stack.transform.position, stack.transform.rotation);
                ChairFloorPlacement.Align(chair.transform); items[i] = chair;
                PrefabUtility.RecordPrefabInstancePropertyModifications(chair); PrefabUtility.RecordPrefabInstancePropertyModifications(chair.transform);
                Physics.SyncTransforms();
            }
            for (int i = 0; i < stacks.Length; i++)
            {
                var members = items.Skip(4 + i * settings.chairsPerStack).Take(settings.chairsPerStack).ToArray();
                stacks[i].Configure("quinta-pila-" + (i + 1), "Pila " + (char)('A' + i), members,
                    Vector3.Scale(settings.stackStep, settings.chairScale), stacks[i].GetComponentInChildren<TMP_Text>());
            }
            Object.FindAnyObjectByType<FurnitureCounter>().Configure(items);
            var presentation = new SerializedObject(carrier);
            presentation.FindProperty("carryVisualScale").floatValue = settings.heldScale;
            presentation.FindProperty("carryOffset").vector3Value = settings.heldPosition;
            presentation.FindProperty("carryEulerAngles").vector3Value = settings.heldRotation;
            presentation.ApplyModifiedPropertiesWithoutUndo();
            ContractDefinition contract = AssetDatabase.LoadAssetAtPath<ContractDefinition>("Assets/_Project/ScriptableObjects/Campaign/Contrato02.asset");
            contract.Configure(contract.Identifier, contract.Title, contract.Client,
                "Una quinta familiar después de cuarenta invitados. 28 residuos, 12 manchas y " + items.Length + " sillas: cuatro junto a mesas y el resto en pilas.",
                contract.BaseReward, contract.ScenePath, contract.InitiallyUnlocked, contract.Prerequisite, contract.MaximumBonuses, contract.BonusIdentifiers);
            EditorUtility.SetDirty(contract); Physics.SyncTransforms();
        }

        private static QuintaChairLayoutSettings Settings(Vector3 originalScale)
        {
            var settings = AssetDatabase.LoadAssetAtPath<QuintaChairLayoutSettings>(SettingsPath);
            if (settings != null) return settings;
            settings = ScriptableObject.CreateInstance<QuintaChairLayoutSettings>();
            if (Vector3.Distance(originalScale, Vector3.one) > .01f) settings.chairScale = originalScale;
            AssetDatabase.CreateAsset(settings, SettingsPath); return settings;
        }

        private static FurnitureStack CreateStack(Transform root, QuintaChairLayoutSettings settings, int index)
        {
            string name = "Pila " + (char)('A' + index);
            Transform existing = root.Find(name);
            Transform stackRoot = existing != null ? existing : RevisionGeometry.Group(name, root);
            stackRoot.SetPositionAndRotation(settings.stackPositions[index], Quaternion.Euler(0f, settings.stackYaw, 0f));
            ChairFloorPlacement.Align(stackRoot, settings.chairScale);
            if (existing != null) return existing.GetComponent<FurnitureStack>();
            Material color = CarnitaGeometry.Yellow;
            foreach (float side in new[] { -1f, 1f })
            {
                RevisionGeometry.Box("Línea de apilado", stackRoot, new Vector3(side * .51f, .004f, 0f), new Vector3(.025f, .008f, 1.02f), color, false).layer = 2;
                RevisionGeometry.Box("Línea de apilado", stackRoot, new Vector3(0f, .004f, side * .51f), new Vector3(1.02f, .008f, .025f), color, false).layer = 2;
            }
            RevisionGeometry.Label("Etiqueta de " + name, stackRoot, name, new Vector3(0f, 2f, -.3f), new Vector2(1.1f, .5f), 3f, new Color(.1f, .16f, .15f), new Vector3(0f, 180f, 0f));
            return stackRoot.gameObject.AddComponent<FurnitureStack>();
        }

        private static Vector3 FindStart(QuintaChairLayoutSettings settings, Quaternion rotation)
        {
            Vector2[] authored = { new Vector2(-7.7f,-2.3f),new Vector2(-6.3f,-2.6f),new Vector2(-4.5f,-2.9f),new Vector2(-2.8f,-2.7f),
                new Vector2(-1.4f,-.1f),new Vector2(-1.8f,2.8f),new Vector2(-3f,3.6f),new Vector2(-5.8f,3.6f),new Vector2(-8f,3.5f),
                new Vector2(-9.6f,-.1f),new Vector2(-8.1f,-4.8f),new Vector2(-5.6f,-5.1f),new Vector2(-2f,-4.8f),new Vector2(1.8f,-4.5f),
                new Vector2(3.2f,-2.2f),new Vector2(4.5f,-.8f),new Vector2(5.8f,-4f),new Vector2(8.9f,-6.6f),new Vector2(5f,-7.8f),new Vector2(3.8f,-8.7f),
                new Vector2(-4.8f,5.5f),new Vector2(-3.2f,6.9f),new Vector2(1f,7.5f),new Vector2(3f,8.4f),new Vector2(7.4f,5.7f),
                new Vector2(8.4f,1.2f),new Vector2(6.5f,1.2f),new Vector2(7.1f,-1.4f),new Vector2(4.1f,4.6f),new Vector2(1.2f,4f),new Vector2(-1f,.7f) };
            var candidates = authored.Concat(from z in Enumerable.Range(0, 14) from x in Enumerable.Range(0, 16) select new Vector2(-9.8f + x * 1.3f, -8.8f + z * 1.3f));
            Component[] goals = Object.FindObjectsByType<TrashPickup>().Cast<Component>().Concat(Object.FindObjectsByType<CleanableStain>()).Concat(Object.FindObjectsByType<BonusPickup>()).ToArray();
            CarryableFurniture[] chairs = Object.FindObjectsByType<CarryableFurniture>();
            Vector3 half = Vector3.Scale(MeshyChairAssets.Size, settings.chairScale) * .5f + new Vector3(.18f, 0f, .18f);
            foreach (Vector2 candidate in candidates)
            {
                Vector3 foot = new Vector3(candidate.x, .035f, candidate.y);
                if (candidate.y > 8.5f || Mathf.Abs(candidate.x) > 10.4f || settings.stackPositions.Any(point => Vector2.Distance(candidate, new Vector2(point.x, point.z)) < 1.25f)) continue;
                if (candidate.x > 5.9f && candidate.x < 7.2f && candidate.y < 5.4f) continue;
                if (goals.Any(item => Vector2.Distance(candidate, new Vector2(item.transform.position.x, item.transform.position.z)) < .85f)) continue;
                if (chairs.Any(item => Vector2.Distance(candidate, new Vector2(item.Destination.position.x, item.Destination.position.z)) < 1.1f)) continue;
                if (Physics.CheckBox(foot + Vector3.up * (half.y + .015f), half, Quaternion.identity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) continue;
                float lowest = float.MaxValue, highest = float.MinValue;
                foreach (float x in new[] { -.24f, .24f })
                foreach (float z in new[] { -.23f, .23f })
                {
                    float height = ChairFloorPlacement.HeightAt(foot + rotation * Vector3.Scale(new Vector3(x, 0f, z), settings.chairScale));
                    lowest = Mathf.Min(lowest, height); highest = Mathf.Max(highest, height);
                }
                if (highest - lowest > .012f) continue;
                return foot;
            }
            throw new InvalidOperationException("No hay suficientes posiciones libres para las sillas adicionales.");
        }
    }
}
