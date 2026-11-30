using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    public static class UsabilityAudioAssets
    {
        public const string SpongePath="Assets/_Project/Audio/Hito5C/FrotarEsponjaOrganico.wav";
        public const string MopPath="Assets/_Project/Audio/Hito5C/TrapearAlgodonOrganico.wav";
        public static void Ensure()
        {
            Make(SpongePath,13.7f,79191,false); Make(MopPath,15.3f,79193,true);
        }
        private static void Make(string path,float duration,int seed,bool wet)
        {
            if(File.Exists(path)) return;
            const int rate=44100;
            int count=Mathf.RoundToInt(duration*rate),blend=rate/3;
            var samples=new float[count+blend]; var random=new System.Random(seed);
            float low=0f,mid=0f,slow=.6f,target=.6f; int next=0;
            for(int index=0;index<samples.Length;index++)
            {
                if(index>=next) { target=.42f+(float)random.NextDouble()*.58f; next=index+Mathf.RoundToInt(rate*(.38f+(float)random.NextDouble()*.95f)); }
                slow=Mathf.Lerp(slow,target,1f/(rate*.18f));
                float noise=(float)random.NextDouble()*2f-1f;
                low=Mathf.Lerp(low,noise,wet?.013f:.03f); mid=Mathf.Lerp(mid,noise,wet?.09f:.24f);
                float grain=wet?low*.83f+(mid-low)*.19f:(mid-low)*.26f+low*.25f;
                samples[index]=Mathf.Clamp(grain*slow*(wet?1.25f:1f),-.75f,.75f);
            }
            for(int index=0;index<blend;index++) samples[index]=Mathf.Lerp(samples[count+index],samples[index],Mathf.SmoothStep(0f,1f,index/(float)(blend-1)));
            using(var writer=new BinaryWriter(File.Create(path)))
            {
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); writer.Write(36+count*2); writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16); writer.Write((short)1); writer.Write((short)1); writer.Write(rate); writer.Write(rate*2); writer.Write((short)2); writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(count*2);
                for(int index=0;index<count;index++) writer.Write((short)(samples[index]*short.MaxValue));
            }
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        }
    }
}
