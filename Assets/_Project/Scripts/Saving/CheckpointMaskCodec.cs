using System;
using System.IO;
using System.IO.Compression;

namespace AquiNoPasoNada.Saving
{
    public static class CheckpointMaskCodec
    {
        public static string Encode(float[] density)
        {
            byte[] bytes=new byte[density.Length*sizeof(float)]; Buffer.BlockCopy(density,0,bytes,0,bytes.Length);
            using(var output=new MemoryStream())
            {
                using(var compressor=new DeflateStream(output,CompressionLevel.Optimal,true)) compressor.Write(bytes,0,bytes.Length);
                return Convert.ToBase64String(output.ToArray());
            }
        }
        public static float[] Decode(string encoded,int resolution)
        {
            if(resolution<16 || resolution>256 || string.IsNullOrEmpty(encoded)) throw new InvalidDataException("Máscara no válida.");
            byte[] bytes=new byte[resolution*resolution*sizeof(float)];
            using(var input=new MemoryStream(Convert.FromBase64String(encoded)))
            using(var decoder=new DeflateStream(input,CompressionMode.Decompress))
            {
                int offset=0;
                while(offset<bytes.Length) { int count=decoder.Read(bytes,offset,bytes.Length-offset); if(count==0) throw new InvalidDataException("Máscara incompleta."); offset+=count; }
                if(decoder.ReadByte()!=-1) throw new InvalidDataException("Máscara demasiado grande.");
            }
            float[] result=new float[resolution*resolution]; Buffer.BlockCopy(bytes,0,result,0,bytes.Length);
            foreach(float value in result) if(float.IsNaN(value) || float.IsInfinity(value) || value<0f || value>1f) throw new InvalidDataException("Densidad no válida.");
            return result;
        }
    }
}
