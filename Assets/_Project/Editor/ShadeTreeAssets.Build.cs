using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Editor
{
    public static partial class ShadeTreeAssets
    {
        public static GameObject Ensure()
        {
            GameObject existing=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath); if(existing!=null) return existing;
            CampaignAssetsBuilder.EnsureFolder(Folder); CampaignAssetsBuilder.EnsureFolder("Assets/_Project/Prefabs/Colonia");
            var root=new GameObject("ArbolSombra_Meshy");
            try
            {
                var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath)); model.transform.SetParent(root.transform,false); model.name="Malla original Meshy";
                Material material=TreeMaterial(); foreach(var renderer in model.GetComponentsInChildren<Renderer>()) renderer.sharedMaterials=Enumerable.Repeat(material,renderer.sharedMaterials.Length).ToArray();
                Bounds bounds=RecipientesCampanaRevision.VisualBounds(root); model.transform.localScale*=5f/bounds.size.y; bounds=RecipientesCampanaRevision.VisualBounds(root);
                model.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
                var collider=root.AddComponent<CapsuleCollider>(); collider.center=Vector3.up*.85f; collider.height=1.7f; collider.radius=.18f;
                return PrefabUtility.SaveAsPrefabAsset(root,PrefabPath);
            }
            finally { UnityEngine.Object.DestroyImmediate(root); }
        }
        private static Material TreeMaterial()
        {
            string path=Folder+"/Arbol_URP.mat"; Material existing=AssetDatabase.LoadAssetAtPath<Material>(path); if(existing!=null) return existing;
            string stem=ModelPath.Substring(0,ModelPath.Length-4); var material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="Árbol Meshy · PBR original",color=Color.white};
            Configure(stem+".png",false,true); Texture2D albedo=AssetDatabase.LoadAssetAtPath<Texture2D>(stem+".png"); bool cutout=albedo.GetPixels32().Any(color=>color.a<128); Configure(stem+".png",false,false);
            material.SetTexture("_BaseMap",albedo); material.SetTexture("_MainTex",albedo); material.SetFloat("_Cull",(float)CullMode.Off); material.doubleSidedGI=true;
            if(cutout) { material.SetFloat("_AlphaClip",1f); material.SetFloat("_Cutoff",.38f); material.EnableKeyword("_ALPHATEST_ON"); }
            Configure(stem+"_normal.png",true,false); material.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(stem+"_normal.png")); material.SetFloat("_BumpScale",.65f); material.EnableKeyword("_NORMALMAP");
            Configure(stem+"_metallic.png",false,true); Configure(stem+"_roughness.png",false,true);
            Texture2D metal=AssetDatabase.LoadAssetAtPath<Texture2D>(stem+"_metallic.png"),rough=AssetDatabase.LoadAssetAtPath<Texture2D>(stem+"_roughness.png");
            Color32[] colors=metal.GetPixels32(),roughness=rough.GetPixels32(); for(int index=0;index<colors.Length;index++) colors[index]=new Color32(colors[index].r,0,0,(byte)(255-roughness[index].r));
            var packed=new Texture2D(metal.width,metal.height,TextureFormat.RGBA32,false,true); packed.SetPixels32(colors); packed.Apply(); string packedPath=Folder+"/MetallicSmoothness.png"; File.WriteAllBytes(packedPath,packed.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(packed); AssetDatabase.ImportAsset(packedPath);
            var importer=(TextureImporter)AssetImporter.GetAtPath(packedPath); importer.sRGBTexture=false; importer.SaveAndReimport();
            Configure(stem+"_metallic.png",false,false); Configure(stem+"_roughness.png",false,false);
            material.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(packedPath)); material.SetFloat("_Smoothness",.5f); material.EnableKeyword("_METALLICSPECGLOSSMAP"); AssetDatabase.CreateAsset(material,path); return material;
        }
        private static void Configure(string path,bool normal,bool readable)
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath(path); importer.textureType=normal?TextureImporterType.NormalMap:TextureImporterType.Default;
            importer.sRGBTexture=!normal&&!path.Contains("_roughness")&&!path.Contains("_metallic"); importer.isReadable=readable; importer.mipmapEnabled=true; importer.anisoLevel=4; importer.maxTextureSize=2048; importer.SaveAndReimport();
        }
    }
}
