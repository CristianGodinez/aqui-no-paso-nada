using System;
using System.IO;
using AquiNoPasoNada.UI;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class TitleSoundAssets
    {
        internal static void Ensure(TitlePresentationSettings settings)
        {
            const string folder="Assets/_Project/Audio/Title"; CampaignAssetsBuilder.EnsureFolder(folder);
            settings.ambience=Create(folder+"/PatioAlAtardecer.wav",40f,0);
            settings.hover=Create(folder+"/Navegar.wav",.065f,1); settings.select=Create(folder+"/Elegir.wav",.16f,2); settings.confirm=Create(folder+"/Confirmar.wav",.32f,3);
        }
        internal static void RefreshAmbience()=>Create("Assets/_Project/Audio/Title/PatioAlAtardecer.wav",40f,0,true);
        private static AudioClip Create(string path,float duration,int kind,bool replace=false)
        {
            AudioClip existing=AssetDatabase.LoadAssetAtPath<AudioClip>(path); if(existing!=null && !replace) return existing;
            const int rate=22050; int count=(int)(duration*rate),channels=kind==0?2:1; var random=new System.Random(72911+kind); float left=0f,right=0f;
            using(var writer=new BinaryWriter(File.Create(path)))
            {
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); writer.Write(36+count*2*channels); writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16); writer.Write((short)1); writer.Write((short)channels); writer.Write(rate); writer.Write(rate*2*channels); writer.Write((short)(2*channels)); writer.Write((short)16); writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(count*2*channels);
                for(int i=0;i<count;i++)
                {
                    float t=(float)i/rate,u=(float)i/count;
                    left=left*.987f+((float)random.NextDouble()*2f-1f)*.013f; right=right*.987f+((float)random.NextDouble()*2f-1f)*.013f;
                    float envelope=Mathf.Min(1f,t*24f)*Mathf.Min(1f,(duration-t)*18f);
                    if(kind==0)
                    {
                        float chirp=0f;
                        foreach(float start in new[]{4.3f,4.75f,13.8f,22.1f,22.55f,33.7f})
                        {
                            float age=t-start; if(age>=0f && age<.28f) chirp+=Mathf.Sin(age*(2700f-age*2800f)*Mathf.PI*2f)*Mathf.Sin(age/.28f*Mathf.PI)*.025f;
                        }
                        float fade=Mathf.Min(1f,t/1.5f)*Mathf.Min(1f,(duration-t)/1.5f);
                        Write(writer,chirp*fade); Write(writer,chirp*.7f*fade);
                    }
                    else
                    {
                        float frequency=kind==1?620f:kind==2?490f:660f;
                        float note=Mathf.Sin(t*frequency*Mathf.PI*2f)*Mathf.Exp(-u*6f)*.12f;
                        if(kind==3) note+=Mathf.Sin(t*880f*Mathf.PI*2f)*Mathf.Exp(-u*4f)*.07f;
                        Write(writer,(note+left*.025f)*envelope);
                    }
                }
            }
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(AudioImporter)AssetImporter.GetAtPath(path); AudioImporterSampleSettings format=importer.defaultSampleSettings; format.loadType=kind==0?AudioClipLoadType.CompressedInMemory:AudioClipLoadType.DecompressOnLoad; format.compressionFormat=kind==0?AudioCompressionFormat.Vorbis:AudioCompressionFormat.PCM; format.quality=.8f; importer.defaultSampleSettings=format; importer.forceToMono=kind!=0; importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
        private static void Write(BinaryWriter writer,float value)=>writer.Write((short)(Mathf.Clamp(value,-1f,1f)*short.MaxValue));
    }
}
