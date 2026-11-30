using System.IO;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class ColoniaSurfaceAssets
    {
        private const string Folder=ColoniaAssetPipeline.Generated+"/Superficies";
        internal static Material Paint(string name,Color color,float smooth=.08f,bool porous=false,bool tile=false)
        {
            CampaignAssetsBuilder.EnsureFolder(Folder); string path=Folder+"/"+name+".mat"; Material material=AssetDatabase.LoadAssetAtPath<Material>(path); if(material!=null) return material;
            material=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name,color=color}; material.SetFloat("_Smoothness",smooth);
            if(porous||tile)
            {
                material.SetTexture("_BaseMap",Texture(tile));
                if(porous) { material.SetTexture("_BumpMap",Normal()); material.SetFloat("_BumpScale",.48f); material.EnableKeyword("_NORMALMAP"); }
            }
            AssetDatabase.CreateAsset(material,path); return material;
        }
        private static Texture2D Texture(bool tile)
        {
            string path=Folder+(tile?"/VitropisoRepetible.png":"/PorosidadRepetible.png"); Texture2D existing=AssetDatabase.LoadAssetAtPath<Texture2D>(path); if(existing!=null) return existing;
            const int size=256; var image=new Texture2D(size,size,TextureFormat.RGB24,false); var colors=new Color[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                float fine=Hash(x,y),cloud=Mathf.PerlinNoise(x*.035f,y*.035f); float value=tile?.95f+(cloud-.5f)*.07f:.88f+(cloud-.5f)*.16f+(fine-.5f)*.12f;
                if(!tile && fine<.035f) value-=.24f;
                if(tile && (x<2||y<2||x>253||y>253)) value=.55f;
                colors[y*size+x]=new Color(value,value,value);
            }
            image.SetPixels(colors); image.Apply(); File.WriteAllBytes(path,image.EncodeToPNG()); Object.DestroyImmediate(image); AssetDatabase.ImportAsset(path);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path); importer.wrapMode=TextureWrapMode.Repeat; importer.anisoLevel=8; importer.mipmapEnabled=true; importer.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        private static Texture2D Normal()
        {
            string path=Folder+"/PorosidadNormal.png"; Texture2D existing=AssetDatabase.LoadAssetAtPath<Texture2D>(path); if(existing!=null) return existing;
            const int size=256; var image=new Texture2D(size,size,TextureFormat.RGB24,false,true); var pixels=new Color[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                Vector3 normal=new Vector3((Hash((x+255)%size,y)-Hash((x+1)%size,y))*.25f,(Hash(x,(y+255)%size)-Hash(x,(y+1)%size))*.25f,1f).normalized;
                pixels[y*size+x]=new Color(normal.x*.5f+.5f,normal.y*.5f+.5f,normal.z*.5f+.5f);
            }
            image.SetPixels(pixels); image.Apply(); File.WriteAllBytes(path,image.EncodeToPNG()); Object.DestroyImmediate(image); AssetDatabase.ImportAsset(path);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path); importer.textureType=TextureImporterType.NormalMap; importer.wrapMode=TextureWrapMode.Repeat; importer.sRGBTexture=false; importer.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        private static float Hash(int x,int y)=>Mathf.Repeat(Mathf.Sin(x*127.1f+y*311.7f)*43758.5453f,1f);
    }
}
