using System;
using System.IO;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Furniture;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class LevelTwoChairCorrection
    {
        public static string OfficialScenePath => AssetDatabase.LoadAssetAtPath<ContractDefinition>("Assets/_Project/ScriptableObjects/Campaign/Contrato02.asset").ScenePath;

        [MenuItem("Aqui No Paso Nada/Hito 4B.5/Corregir todas las sillas del contrato 2 con Meshy")]
        public static void UpdateOfficialScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Scene scene = EditorSceneManager.OpenScene(OfficialScenePath);
            if (ApplyToLoadedScene())
            {
                EditorSceneManager.MarkSceneDirty(scene);
                if (!EditorSceneManager.SaveScene(scene)) throw new IOException("No se pudo guardar la corrección del contrato 2.");
            }
            AssetDatabase.SaveAssets();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(MeshyChairAssets.PrefabPath);
        }

        public static void UpdateForBatch()
        {
            try { UpdateOfficialScene(); EditorApplication.Exit(0); }
            catch (Exception exception) { Debug.LogException(exception); EditorApplication.Exit(1); }
        }

        public static bool ApplyToLoadedScene()
        {
            if (SceneManager.GetActiveScene().path != OfficialScenePath || OfficialScenePath != QuintaRevisionGenerator.ScenePath)
                throw new InvalidOperationException("Se requiere la quinta oficial del contrato 2; no se modifican escenas históricas.");
            CarryableFurniture[] chairs = Object.FindObjectsByType<CarryableFurniture>().OrderBy(item => item.Identifier).ToArray();
            if (chairs.Length < 4 || Enumerable.Range(1, 4).Any(id => !chairs.Any(item => item.Identifier == "carnita-silla-" + id)) ||
                chairs.Any(item => item.Destination == null || item.GetComponent<BoxCollider>() == null))
                throw new InvalidOperationException("Se requieren cuatro objetivos originales con collider y destino válidos.");
            GameObject prefab = MeshyChairAssets.EnsurePrefab();
            GameObject visual = AssetDatabase.LoadAssetAtPath<GameObject>(MeshyChairAssets.VisualPath);
            Material ghost = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/MissionH3/DestinoSillas.mat");
            if (visual == null || ghost == null) throw new InvalidOperationException("Falta la representación de silla o su silueta.");
            Transform world = SceneManager.GetActiveScene().GetRootGameObjects().Single(item => item.name == "Quinta mexicana · Revisión Hito 4B.5").transform;
            Transform[] obsolete = world.GetComponentsInChildren<Transform>(true).Where(item => item.name == "Silla apilada decorativa" ||
                item.name.StartsWith("Silla VIP en azotea", StringComparison.Ordinal) || item.name == "Huella de sillas apiladas").ToArray();
            foreach (Transform item in obsolete) Object.DestroyImmediate(item.gameObject);
            bool changed = obsolete.Length > 0;
            changed |= EnvironmentMeshBaker.RebuildMaterials(world, CarnitaGeometry.White, CarnitaGeometry.Red);
            foreach (CarryableFurniture chair in chairs)
            {
                bool chairChanged = ReplaceObjective(chair, prefab);
                changed |= ReplaceMarker(chair.MarkerTransform, visual, ghost, MeshyChairAssets.VisualUpdated);
                if (chairChanged)
                {
                    ChairFloorPlacement.Align(chair.transform);
                    if (chair.Stack == null) ChairFloorPlacement.Align(chair.Destination);
                }
                if (chairChanged) PrefabUtility.RecordPrefabInstancePropertyModifications(chair.transform);
                changed |= chairChanged;
            }
            Physics.SyncTransforms();
            return changed;
        }

        private static bool ReplaceObjective(CarryableFurniture chair, GameObject prefab)
        {
            if (PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(chair.gameObject) == MeshyChairAssets.PrefabPath) return false;
            var data = new SerializedObject(chair);
            var carrier = data.FindProperty("carrier").objectReferenceValue as FurnitureCarryController;
            GameObject marker = data.FindProperty("destinationMarker").objectReferenceValue as GameObject;
            string identifier = chair.Identifier; Transform destination = chair.Destination; GameObject root = chair.gameObject;
            if (carrier == null || marker == null) throw new InvalidOperationException("El objetivo perdió sus enlaces de transporte: " + identifier);
            root.SetActive(false);
            while (root.transform.childCount > 0) Object.DestroyImmediate(root.transform.GetChild(0).gameObject);
            var settings = new ConvertToPrefabInstanceSettings { objectMatchMode = ObjectMatchMode.ByHierarchy,
                recordPropertyOverridesOfMatches = true, componentsNotMatchedBecomesOverride = true, gameObjectsNotMatchedBecomesOverride = false,
                changeRootNameToAssetName = false };
            PrefabUtility.ConvertToPrefabInstance(root, prefab, settings, InteractionMode.AutomatedAction);
            if (root.GetComponent<CarryableFurniture>() != chair) throw new InvalidOperationException("La conversión debe conservar el componente original.");
            chair.Configure(identifier, carrier, destination, marker);
            BoxCollider body = root.GetComponent<BoxCollider>(); body.size = MeshyChairAssets.Size; body.center = Vector3.up * .41f;
            body.enabled = true; body.isTrigger = false;
            PrefabUtility.RecordPrefabInstancePropertyModifications(chair); PrefabUtility.RecordPrefabInstancePropertyModifications(body);
            root.SetActive(true); PrefabUtility.RecordPrefabInstancePropertyModifications(root);
            return true;
        }

        private static bool ReplaceMarker(Transform root, GameObject visual, Material ghost, bool force)
        {
            if (!force && root.childCount == 1 && PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(root.GetChild(0).gameObject) == MeshyChairAssets.VisualPath &&
                root.GetComponentsInChildren<MeshRenderer>(true).All(item => item.sharedMaterials.All(material => material == ghost))) return false;
            while (root.childCount > 0) Object.DestroyImmediate(root.GetChild(0).gameObject);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(visual, root);
            model.transform.localPosition = Vector3.zero; model.transform.localRotation = Quaternion.identity; model.transform.localScale = Vector3.one;
            foreach (Transform part in model.GetComponentsInChildren<Transform>(true))
            { part.gameObject.layer = 2; PrefabUtility.RecordPrefabInstancePropertyModifications(part.gameObject); }
            foreach (MeshRenderer renderer in model.GetComponentsInChildren<MeshRenderer>(true))
            {
                renderer.sharedMaterials = Enumerable.Repeat(ghost, renderer.sharedMaterials.Length).ToArray();
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; renderer.receiveShadows = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
            return true;
        }
    }
}
