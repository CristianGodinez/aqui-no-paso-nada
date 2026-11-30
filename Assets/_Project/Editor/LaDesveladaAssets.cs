using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class LaDesveladaAssets
    {
        internal const string Source="Assets/_Project/Art/Models/Botellas/LaDesvelada";
        internal const string Folder="Assets/_Project/Art/LaDesvelada";
        internal const string PrefabPath="Assets/_Project/Prefabs/Party/LaDesvelada_Visual.prefab";
        internal const float Height=.65f;
        internal static GameObject Ensure()
        {
            GameObject existing=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath); if(existing!=null) return existing;
            string path=AssetDatabase.FindAssets("t:Model",new[]{Source}).Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(item=>item.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase));
            if(path==null) throw new FileNotFoundException("Falta el FBX aportado para La Desvelada en "+Source);
            CampaignAssetsBuilder.EnsureFolder(Folder); CampaignAssetsBuilder.EnsureFolder("Assets/_Project/Prefabs/Party");
            string stem=path.Substring(0,path.Length-4); Material material=Material(stem);
            var root=new GameObject("LaDesvelada_Visual");
            try
            {
                GameObject model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path)); model.transform.SetParent(root.transform,false);
                model.name="Malla Meshy original";
                foreach(Renderer renderer in model.GetComponentsInChildren<Renderer>()) renderer.sharedMaterials=Enumerable.Repeat(material,renderer.sharedMaterials.Length).ToArray();
                Vector3 facing=LaDesveladaSurfaceFinish.Apply(model,material);
                if(facing.sqrMagnitude>.1f) model.transform.Rotate(0f,Vector3.SignedAngle(facing,Vector3.forward,Vector3.up),0f,Space.World);
                Bounds original=Bounds(root); if(original.size.y<original.size.x || original.size.y<original.size.z) throw new InvalidOperationException("Revisar el eje vertical de la botella importada.");
                model.transform.localScale*=Height/original.size.y;
                Bounds normalized=Bounds(root); model.transform.position+=new Vector3(-normalized.center.x,-normalized.min.y,-normalized.center.z);
                Bounds final=Bounds(root); BoxCollider hit=root.AddComponent<BoxCollider>(); hit.center=final.center; hit.size=final.size;
                return PrefabUtility.SaveAsPrefabAsset(root,PrefabPath);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }
        private static Material Material(string stem)
        {
            string path=Folder+"/LaDesvelada_AmbarURP.mat"; Material existing=AssetDatabase.LoadAssetAtPath<Material>(path); if(existing!=null) return existing;
            Texture2D color=AssetDatabase.LoadAssetAtPath<Texture2D>(stem+".png"); if(color==null) throw new FileNotFoundException("Falta la textura original de color: "+stem+".png");
            var colorSettings=(TextureImporter)AssetImporter.GetAtPath(stem+".png"); colorSettings.sRGBTexture=true; colorSettings.anisoLevel=4; colorSettings.mipmapEnabled=true; colorSettings.SaveAndReimport();
            Texture2D normal=AssetDatabase.LoadAssetAtPath<Texture2D>(stem+"_normal.png");
            if(normal!=null)
            {
                var normalSettings=(TextureImporter)AssetImporter.GetAtPath(stem+"_normal.png"); normalSettings.textureType=TextureImporterType.NormalMap; normalSettings.sRGBTexture=false; normalSettings.SaveAndReimport();
            }
            var result=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="La Desvelada · ámbar y etiqueta originales"};
            result.SetColor("_BaseColor",Color.white); result.SetTexture("_BaseMap",color); result.SetFloat("_Smoothness",.85f); result.SetFloat("_Metallic",0f);
            if(normal!=null) { result.SetTexture("_BumpMap",normal); result.SetFloat("_BumpScale",.35f); result.EnableKeyword("_NORMALMAP"); }
            Texture2D packed=Pack(stem); if(packed!=null) { result.SetTexture("_MetallicGlossMap",packed); result.EnableKeyword("_METALLICSPECGLOSSMAP"); }
            AssetDatabase.CreateAsset(result,path); return result;
        }
        private static Texture2D Pack(string stem)
        {
            string path=Folder+"/LaDesvelada_MetallicSmoothness.png";
            Texture2D existing=AssetDatabase.LoadAssetAtPath<Texture2D>(path); if(existing!=null) return existing;
            string roughPath=stem+"_roughness.png",metalPath=stem+"_metallic.png";
            if(AssetDatabase.LoadAssetAtPath<Texture2D>(roughPath)==null) return null;
            var roughImporter=(TextureImporter)AssetImporter.GetAtPath(roughPath); roughImporter.sRGBTexture=false; roughImporter.isReadable=true; roughImporter.SaveAndReimport();
            var metalImporter=AssetImporter.GetAtPath(metalPath) as TextureImporter;
            if(metalImporter!=null) { metalImporter.sRGBTexture=false; metalImporter.isReadable=true; metalImporter.SaveAndReimport(); }
            Texture2D rough=AssetDatabase.LoadAssetAtPath<Texture2D>(roughPath),metal=AssetDatabase.LoadAssetAtPath<Texture2D>(metalPath);
            var packed=new Texture2D(rough.width,rough.height,TextureFormat.RGBA32,false,true);
            try
            {
                Color32[] roughPixels=rough.GetPixels32(),metalPixels=metal!=null?metal.GetPixels32():null; var pixels=new Color32[roughPixels.Length];
                for(int index=0;index<pixels.Length;index++) pixels[index]=new Color32((byte)(metalPixels!=null?metalPixels[index].r*.08f:0f),0,0,(byte)Mathf.Clamp(255-roughPixels[index].r,40,240));
                packed.SetPixels32(pixels); packed.Apply(); File.WriteAllBytes(path,packed.EncodeToPNG()); AssetDatabase.ImportAsset(path);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(packed); roughImporter.isReadable=false; roughImporter.SaveAndReimport();
                if(metalImporter!=null) { metalImporter.isReadable=false; metalImporter.SaveAndReimport(); }
            }
            var importer=(TextureImporter)AssetImporter.GetAtPath(path); importer.sRGBTexture=false; importer.alphaSource=TextureImporterAlphaSource.FromInput; importer.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        internal static Bounds Bounds(GameObject root)
        {
            Renderer[] renderers=root.GetComponentsInChildren<Renderer>(true); if(renderers.Length==0) throw new InvalidOperationException("La botella no contiene renderers.");
            Bounds result=renderers[0].bounds; foreach(Renderer renderer in renderers.Skip(1)) result.Encapsulate(renderer.bounds); return result;
        }
    }
}
