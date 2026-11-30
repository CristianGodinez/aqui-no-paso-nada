using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace AquiNoPasoNada.Saving
{
    public static class AtomicDataFile
    {
        [Serializable]
        private sealed class Envelope { public int version=1; public string payload; public string hash; }
        public static string Hash(string value)
        {
            using(var algorithm=SHA256.Create()) return BitConverter.ToString(algorithm.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-","").ToLowerInvariant();
        }
        public static bool TryRead<T>(string path,out T value,out bool future) where T:class
        {
            value=null; future=false;
            try
            {
                if(!File.Exists(path) || new FileInfo(path).Length>64L*1024*1024) return false;
                string json=File.ReadAllText(path,Encoding.UTF8);
                if(!json.TrimStart().StartsWith("{",StringComparison.Ordinal)) return false;
                Envelope envelope=JsonUtility.FromJson<Envelope>(json);
                if(envelope==null || envelope.version<1) return false;
                if(envelope.version>1) { future=true; return false; }
                if(string.IsNullOrEmpty(envelope.payload) || envelope.hash!=Hash(envelope.payload)) return false;
                value=JsonUtility.FromJson<T>(envelope.payload); return value!=null;
            }
            catch(Exception exception) when(exception is IOException || exception is UnauthorizedAccessException || exception is ArgumentException || exception is FormatException) { return false; }
        }
        public static bool TryWrite<T>(string path,T value,out string error,bool replaceFuture=false) where T:class
        {
            error=string.Empty;
            try
            {
                bool valid=TryRead<T>(path,out _,out bool future);
                if(future && !replaceFuture) { error="Este archivo pertenece a una versión posterior. Se conserva sin cambios."; return false; }
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
                if(File.Exists(path) && !valid && !File.Exists(path+".damaged")) File.Copy(path,path+".damaged");
                string payload=JsonUtility.ToJson(value);
                var envelope=new Envelope{payload=payload,hash=Hash(payload)};
                byte[] bytes=new UTF8Encoding(false).GetBytes(JsonUtility.ToJson(envelope));
                string temporary=path+".tmp";
                using(var stream=new FileStream(temporary,FileMode.Create,FileAccess.Write,FileShare.None)) { stream.Write(bytes,0,bytes.Length); stream.Flush(true); }
                if(File.Exists(path)) File.Replace(temporary,path,valid?path+".bak":null); else File.Move(temporary,path);
                return true;
            }
            catch(Exception exception) when(exception is IOException || exception is UnauthorizedAccessException || exception is ArgumentException || exception is NotSupportedException)
            { error="No se pudo guardar. El progreso anterior se conserva. Revisa el acceso al archivo y reintenta."; return false; }
        }
    }
}
