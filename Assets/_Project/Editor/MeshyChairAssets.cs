using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using AquiNoPasoNada.Furniture;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace AquiNoPasoNada.Editor
{
    public static class MeshyChairAssets
    {
        public const string ModelPath = "Assets/_Project/Art/Models/Sillas/Meshy/Meshy_AI_White_Plastic_Patio_Chair_20261026_generate.fbx";
        public const string PrefabPath = "Assets/_Project/Prefabs/Furniture/SillaPlasticoMexicana_Transportable.prefab";
        public const string VisualPath = "Assets/_Project/Prefabs/Furniture/SillaPlasticoMexicana_Modelo.prefab";
        public const string MaterialPath = "Assets/_Project/Materials/Furniture/PlasticoMarfilMeshy.mat";
        public static readonly Vector3 Size = new Vector3(.56f, .82f, .55f);
        public static bool VisualUpdated { get; private set; }

        public static GameObject EnsurePrefab()
        {
            VisualUpdated = false;
            ConfigureImporter();
            CampaignAssetsBuilder.EnsureFolder("Assets/_Project/Prefabs/Furniture");
            CampaignAssetsBuilder.EnsureFolder("Assets/_Project/Materials/Furniture");
            GameObject visual = EnsureVisual();
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (existing != null) return existing;
            var root = new GameObject("SillaPlasticoMexicana_Transportable");
            root.SetActive(false);
            try
            {
                var child = (GameObject)PrefabUtility.InstantiatePrefab(visual, root.transform);
                child.transform.localPosition = Vector3.zero; child.transform.localRotation = Quaternion.identity; child.transform.localScale = Vector3.one;
                BoxCollider collider = root.AddComponent<BoxCollider>(); collider.size = Size; collider.center = Vector3.up * (Size.y * .5f);
                root.AddComponent<CarryableFurniture>(); root.SetActive(true);
                return PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally { Object.DestroyImmediate(root); }
        }

        private static void ConfigureImporter()
        {
            if (!(AssetImporter.GetAtPath(ModelPath) is ModelImporter importer))
                throw new InvalidOperationException("Falta el FBX de Meshy en " + ModelPath);
            if (importer.indexFormat == ModelImporterIndexFormat.UInt32 && !importer.addCollider && !importer.importAnimation &&
                importer.materialImportMode == ModelImporterMaterialImportMode.None) return;
            importer.indexFormat = ModelImporterIndexFormat.UInt32;
            importer.addCollider = false; importer.importAnimation = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.SaveAndReimport();
        }

        private static GameObject EnsureVisual()
        {
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(VisualPath);
            string fingerprint;
            using (SHA256 hash = SHA256.Create()) fingerprint = "MeshyChair:" + BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(ModelPath))).Replace("-", "");
            AssetImporter visualImporter = AssetImporter.GetAtPath(VisualPath);
            if (existing != null && visualImporter.userData == fingerprint && Vector3.Distance(VisualBounds(existing).size, Size) < .0001f) return existing;
            var root = new GameObject("Modelo Meshy");
            try
            {
                var normalization = new GameObject("Normalización de unidades"); normalization.transform.SetParent(root.transform, false);
                GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
                var imported = (GameObject)PrefabUtility.InstantiatePrefab(model, normalization.transform);
                imported.transform.localPosition = Vector3.zero;
                Bounds bounds = VisualBounds(root);
                if (bounds.size.x <= 0f || bounds.size.y <= 0f || bounds.size.z <= 0f) throw new InvalidOperationException("La silla FBX no contiene un volumen válido.");
                Vector3 scale = new Vector3(Size.x / bounds.size.x, Size.y / bounds.size.y, Size.z / bounds.size.z);
                normalization.transform.localScale = scale;
                normalization.transform.localPosition = -Vector3.Scale(new Vector3(bounds.center.x, bounds.min.y, bounds.center.z), scale);
                Material material = EnsureMaterial();
                foreach (MeshRenderer renderer in imported.GetComponentsInChildren<MeshRenderer>(true))
                {
                    renderer.sharedMaterials = Enumerable.Repeat(material, renderer.sharedMaterials.Length).ToArray();
                    renderer.shadowCastingMode = ShadowCastingMode.On; renderer.receiveShadows = true;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
                }
                foreach (Collider collider in imported.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(collider);
                GameObject result = PrefabUtility.SaveAsPrefabAsset(root, VisualPath);
                visualImporter = AssetImporter.GetAtPath(VisualPath); visualImporter.userData = fingerprint; visualImporter.SaveAndReimport();
                VisualUpdated = true;
                return result;
            }
            finally { Object.DestroyImmediate(root); }
        }

        private static Material EnsureMaterial()
        {
            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (material != null) return material;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("Se requiere URP/Lit.");
            material = new Material(shader) { name = "Plástico marfil Meshy", color = new Color(.94f, .93f, .89f), enableInstancing = true };
            material.SetFloat("_Metallic", 0f); material.SetFloat("_Smoothness", .32f);
            AssetDatabase.CreateAsset(material, MaterialPath);
            return material;
        }

        public static Bounds VisualBounds(GameObject root)
        {
            Bounds bounds = default; bool first = true;
            foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh == null) continue;
                Bounds local = filter.sharedMesh.bounds;
                Matrix4x4 matrix = root.transform.worldToLocalMatrix * filter.transform.localToWorldMatrix;
                foreach (float x in new[] { -1f, 1f })
                foreach (float y in new[] { -1f, 1f })
                foreach (float z in new[] { -1f, 1f })
                {
                    Vector3 point = matrix.MultiplyPoint3x4(local.center + Vector3.Scale(local.extents, new Vector3(x, y, z)));
                    if (first) { bounds = new Bounds(point, Vector3.zero); first = false; } else bounds.Encapsulate(point);
                }
            }
            return bounds;
        }
    }
}
