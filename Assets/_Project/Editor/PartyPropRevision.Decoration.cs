using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEditor;

namespace AquiNoPasoNada.Editor
{
    public static partial class PartyPropRevision
    {
        private static void RetireDecorations()
        {
            Transform[] all=UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
            foreach(Transform root in all.Where(item=>item.name=="Árbol de patio"||item.name=="Inflable sin alberca"||item.name=="Arreglo floral"))
            {
                foreach(MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>(true)) Hide(renderer);
                foreach(Collider collider in root.GetComponentsInChildren<Collider>(true)) { collider.enabled=false; if(PrefabUtility.IsPartOfPrefabInstance(collider)) PrefabUtility.RecordPrefabInstancePropertyModifications(collider); }
                root.gameObject.SetActive(false); if(PrefabUtility.IsPartOfPrefabInstance(root)) PrefabUtility.RecordPrefabInstancePropertyModifications(root.gameObject);
            }
            foreach(MeshRenderer renderer in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include).Where(item=>item.name.Contains("Papel picado")||item.name.Contains("papel picado")||item.name=="Calado de papel"||item.name=="Cable de verbena"||item.name=="Vegetación de distintas edades")) Hide(renderer);
            foreach(GameObject root in SceneManager.GetActiveScene().GetRootGameObjects()) Rebuild(root.transform);
        }
        private static void Hide(MeshRenderer renderer) { renderer.enabled=false; renderer.shadowCastingMode=ShadowCastingMode.Off; if(PrefabUtility.IsPartOfPrefabInstance(renderer)) PrefabUtility.RecordPrefabInstancePropertyModifications(renderer); }
        private static void Rebuild(Transform root)
        {
            var batches=root.GetComponentsInChildren<MeshRenderer>(true).Where(item=>item.name.StartsWith("Geometría agrupada · ")).ToArray();
            foreach(var batch in batches)
            {
                Material material=batch.sharedMaterial; Transform parent=batch.transform.parent;
                var sources=parent.GetComponentsInChildren<MeshRenderer>(true).Where(item=>!item.name.StartsWith("Geometría agrupada")&&!item.name.StartsWith("Huella")&&item.sharedMaterial==material&&item.GetComponent<TMPro.TMP_Text>()==null&&item.GetComponent<MeshFilter>()!=null&&item.sharedMaterials.Length==1&&item.shadowCastingMode!=ShadowCastingMode.Off).ToArray();
                if(sources.Length==0) { batch.enabled=false; batch.shadowCastingMode=ShadowCastingMode.Off; }
                else EnvironmentMeshBaker.RebuildMaterials(parent,material);
            }
        }
    }
}
