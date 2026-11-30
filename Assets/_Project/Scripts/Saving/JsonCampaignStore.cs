using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace AquiNoPasoNada.Saving
{
    public interface ICampaignStore
    {
        CampaignSave Load(out string notice, out bool existing, out bool futureVersion);
        bool TrySave(CampaignSave data, out string error);
    }

    public sealed class JsonCampaignStore : ICampaignStore
    {
        public string FilePath { get; }
        public JsonCampaignStore(string path) { FilePath = path; }
        public CampaignSave Load(out string notice, out bool existing, out bool futureVersion)
        {
            notice = string.Empty; existing = false; futureVersion = false;
            if (TryRead(FilePath, out CampaignSave primary))
            {
                existing = true;
                if (primary.version > CampaignSave.CurrentVersion)
                {
                    futureVersion = true; notice = "El guardado usa una versión posterior. No se sobrescribirá al continuar.";
                }
                return primary;
            }
            if (TryRead(FilePath + ".bak", out CampaignSave backup) && backup.version <= CampaignSave.CurrentVersion)
            {
                existing = true; notice = "Se recuperó la copia de seguridad del guardado."; return backup;
            }
            if (File.Exists(FilePath) || File.Exists(FilePath + ".bak"))
                notice = "No se pudo leer el guardado. Puedes iniciar una partida nueva; el archivo anterior se conserva como respaldo al guardar.";
            return new CampaignSave();
        }
        private static bool TryRead(string path, out CampaignSave data)
        {
            data = null;
            try
            {
                if (!File.Exists(path)) return false;
                string json = File.ReadAllText(path, Encoding.UTF8);
                if (!json.TrimStart().StartsWith("{", StringComparison.Ordinal) ||
                    (!json.Contains("\"version\"") && !json.Contains("\"balance\"") && !json.Contains("\"completedContracts\""))) return false;
                data = JsonUtility.FromJson<CampaignSave>(json);
                return data != null;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException || exception is ArgumentException)
            {
                return false;
            }
        }
        public bool TrySave(CampaignSave data, out string error)
        {
            error = string.Empty;
            try
            {
                string directory = Path.GetDirectoryName(Path.GetFullPath(FilePath));
                Directory.CreateDirectory(directory);
                string temporary = FilePath + ".tmp";
                using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    byte[] bytes = new UTF8Encoding(false).GetBytes(JsonUtility.ToJson(data, true));
                    stream.Write(bytes, 0, bytes.Length); stream.Flush(true);
                }
                if (File.Exists(FilePath))
                {
                    bool valid=TryRead(FilePath,out _);
                    if(!valid) File.Copy(FilePath,FilePath+".damaged",true);
                    File.Replace(temporary, FilePath, valid ? FilePath + ".bak" : null);
                }
                else File.Move(temporary, FilePath);
                return true;
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException || exception is ArgumentException || exception is NotSupportedException)
            {
                error = "No se pudo guardar. No se aplicó la operación. Revisa el acceso al archivo e inténtalo de nuevo.";
                return false;
            }
        }
    }
}
