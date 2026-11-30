using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    internal static class EnvironmentMeshBaker
    {
        internal static bool RebuildMaterials(Transform root, params Material[] materials)
        {
            bool changed = false;
            foreach (Material material in materials)
            {
                MeshRenderer[] sources = root.GetComponentsInChildren<MeshRenderer>(true).Where(item => item.sharedMaterial == material &&
                    !item.name.StartsWith("Geometría agrupada") && !item.name.StartsWith("Huella") && item.GetComponent<TMP_Text>() == null &&
                    item.GetComponent<MeshFilter>() != null && item.sharedMaterials.Length == 1 && item.shadowCastingMode != ShadowCastingMode.Off).ToArray();
                MeshRenderer batch = root.GetComponentsInChildren<MeshRenderer>(true).Single(item => item.name == "Geometría agrupada · " + material.name);
                var inputs = sources.Select(item => new CombineInstance { mesh = item.GetComponent<MeshFilter>().sharedMesh,
                    transform = root.worldToLocalMatrix * item.transform.localToWorldMatrix }).ToArray();
                Mesh replacement = new Mesh { name = "Entorno · " + material.name, indexFormat = IndexFormat.UInt32 };
                replacement.CombineMeshes(inputs, true, true); replacement.RecalculateBounds();
                Mesh existing = batch.GetComponent<MeshFilter>().sharedMesh;
                if (!existing.vertices.SequenceEqual(replacement.vertices) || !existing.triangles.SequenceEqual(replacement.triangles) ||
                    !existing.normals.SequenceEqual(replacement.normals) || !existing.uv.SequenceEqual(replacement.uv))
                {
                    EditorUtility.CopySerialized(replacement, existing); EditorUtility.SetDirty(existing); changed = true;
                }
                Object.DestroyImmediate(replacement);
                foreach (MeshRenderer source in sources) if (source.enabled) source.enabled = false;
            }
            return changed;
        }

        internal static void Bake(Transform root,string folder)
        {
            CampaignAssetsBuilder.EnsureFolder(folder);
            MeshRenderer[] sources=root.GetComponentsInChildren<MeshRenderer>().Where(item=>item.enabled && item.GetComponent<TMP_Text>()==null &&
                item.GetComponent<MeshFilter>()!=null && item.sharedMaterials.Length==1 && item.shadowCastingMode!=ShadowCastingMode.Off).ToArray();
            foreach(var group in sources.GroupBy(item=>item.sharedMaterial))
            {
                if(group.Key==null) continue;
                var inputs=group.Select(item=>new CombineInstance { mesh=item.GetComponent<MeshFilter>().sharedMesh,
                    transform=root.worldToLocalMatrix*item.transform.localToWorldMatrix }).ToArray();
                string path=folder+"/"+group.Key.name.Replace(" ","_")+".asset";
                Mesh mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                bool created=mesh==null;
                if(created) mesh=new Mesh {name="Entorno · "+group.Key.name}; else mesh.Clear();
                mesh.indexFormat=IndexFormat.UInt32; mesh.CombineMeshes(inputs,true,true); mesh.RecalculateBounds();
                if(created) AssetDatabase.CreateAsset(mesh,path); else EditorUtility.SetDirty(mesh);
                var batch=new GameObject("Geometría agrupada · "+group.Key.name); batch.transform.SetParent(root,false);
                batch.AddComponent<MeshFilter>().sharedMesh=mesh; batch.AddComponent<MeshRenderer>().sharedMaterial=group.Key;
                foreach(MeshRenderer renderer in group) renderer.enabled=false;
            }
        }
    }
}
