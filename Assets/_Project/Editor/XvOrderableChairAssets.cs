using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class XvOrderableChairAssets
    {
        internal const string PrefabPath="Assets/_Project/Prefabs/Furniture/SillaBanqueteXV_Acomodable.prefab";
        internal static GameObject Get()
        {
            GameObject existing=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath); if(existing!=null) return existing;
            const string folder="Assets/_Project/Art/LosXV/SillaAcomodable";
            CampaignAssetsBuilder.EnsureFolder(folder);
            GameObject source=PrefabUtility.LoadPrefabContents(XvFurnitureAssets.ChairPath);
            var result=new GameObject("SillaBanqueteXV_Acomodable");
            try
            {
                foreach(var group in source.GetComponentsInChildren<MeshRenderer>().GroupBy(item=>item.sharedMaterial))
                {
                    MeshRenderer[] parts=group.ToArray(); Mesh mesh;
                    if(parts.Length==1) mesh=parts[0].GetComponent<MeshFilter>().sharedMesh;
                    else
                    {
                        mesh=new Mesh{name="Silla de banquete · "+group.Key.name};
                        mesh.CombineMeshes(parts.Select(item=>new CombineInstance{mesh=item.GetComponent<MeshFilter>().sharedMesh,
                            transform=source.transform.worldToLocalMatrix*item.transform.localToWorldMatrix}).ToArray());
                        AssetDatabase.CreateAsset(mesh,folder+"/"+group.Key.name+".asset");
                    }
                    var part=new GameObject(group.Key.name); part.transform.SetParent(result.transform,false);
                    part.AddComponent<MeshFilter>().sharedMesh=mesh; part.AddComponent<MeshRenderer>().sharedMaterial=group.Key;
                }
                BoxCollider original=source.GetComponent<BoxCollider>(); BoxCollider collider=result.AddComponent<BoxCollider>(); collider.center=original.center; collider.size=original.size;
                return PrefabUtility.SaveAsPrefabAsset(result,PrefabPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(source); Object.DestroyImmediate(result); }
        }
    }
}
