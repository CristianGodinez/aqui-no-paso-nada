using System.IO;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    public static partial class ColoniaAssetPipeline
    {
        private static Material ModelMaterial(string kind)
        {
            string target=Generated+"/"+kind+"/OriginalURP.mat"; Material existing=AssetDatabase.LoadAssetAtPath<Material>(target); if(existing!=null) return existing;
            string stem=ModelPath(kind).Replace(".fbx",string.Empty); ConfigureTexture(stem+".png",false,false);
            var material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=kind+" · diseño original",color=Color.white};
            material.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(stem+".png")); material.SetFloat("_Smoothness",kind=="Lavadero"||kind=="Block"?.06f:kind=="Vocho"?.48f:.25f);
            if(File.Exists(stem+"_normal.png")) { ConfigureTexture(stem+"_normal.png",true,false); material.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(stem+"_normal.png")); material.SetFloat("_BumpScale",.45f); material.EnableKeyword("_NORMALMAP"); }
            if(File.Exists(stem+"_roughness.png"))
            {
                string packedPath=Generated+"/"+kind+"/MetallicSmoothness.png"; Texture2D packed=AssetDatabase.LoadAssetAtPath<Texture2D>(packedPath);
                if(packed==null)
                {
                    ConfigureTexture(stem+"_metallic.png",false,true); ConfigureTexture(stem+"_roughness.png",false,true);
                    Texture2D metallic=AssetDatabase.LoadAssetAtPath<Texture2D>(stem+"_metallic.png"),roughness=AssetDatabase.LoadAssetAtPath<Texture2D>(stem+"_roughness.png");
                    var image=new Texture2D(metallic.width,metallic.height,TextureFormat.RGBA32,false,true);
                    try
                    {
                        Color32[] colors=metallic.GetPixels32(),rough=roughness.GetPixels32();
                        for(int index=0;index<colors.Length;index++) colors[index]=new Color32(colors[index].r,0,0,(byte)(255-rough[index].r));
                        image.SetPixels32(colors); image.Apply(); File.WriteAllBytes(packedPath,image.EncodeToPNG()); AssetDatabase.ImportAsset(packedPath);
                    }
                    finally { UnityEngine.Object.DestroyImmediate(image); ConfigureTexture(stem+"_metallic.png",false,false); ConfigureTexture(stem+"_roughness.png",false,false); }
                    var importer=(TextureImporter)AssetImporter.GetAtPath(packedPath); importer.sRGBTexture=false; importer.alphaSource=TextureImporterAlphaSource.FromInput; importer.SaveAndReimport(); packed=AssetDatabase.LoadAssetAtPath<Texture2D>(packedPath);
                }
                material.SetTexture("_MetallicGlossMap",packed); material.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            AssetDatabase.CreateAsset(material,target); return material;
        }
        private static void ConfigureTexture(string path,bool normal,bool readable)
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath(path); importer.textureType=normal?TextureImporterType.NormalMap:TextureImporterType.Default;
            importer.sRGBTexture=!normal && !path.Contains("_roughness") && !path.Contains("_metallic"); importer.isReadable=readable; importer.mipmapEnabled=true; importer.anisoLevel=4;
            importer.maxTextureSize=path.Contains("VW_Beetle")?4096:2048; importer.SaveAndReimport();
        }
        private static Material GlassMaterial()
        {
            string path=Generated+"/CajaRefrescos/VidrioRetornable.mat"; Material material=AssetDatabase.LoadAssetAtPath<Material>(path); if(material!=null) return material;
            material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="Vidrio retornable · gris verdoso",color=new Color(.58f,.64f,.60f)};
            material.SetFloat("_Smoothness",.65f); material.SetFloat("_Metallic",.03f); AssetDatabase.CreateAsset(material,path); return material;
        }
    }
}
