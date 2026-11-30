using System;
using System.IO;
using System.Text.RegularExpressions;

namespace AquiNoPasoNada.Saving
{
    public sealed class CheckpointRepository
    {
        private readonly string root;
        private readonly object gate=new object();
        public CheckpointRepository(string campaignFile,string profileId)
        {
            if(!Safe(profileId)) throw new ArgumentException("Perfil no válido.");
            root=Path.Combine(Path.GetDirectoryName(Path.GetFullPath(campaignFile)),Path.GetFileNameWithoutExtension(campaignFile)+"-missions",profileId);
        }
        public string PathFor(string contract)
        {
            if(!Safe(contract)) throw new ArgumentException("Contrato no válido.");
            return Path.Combine(root,contract+".json");
        }
        private static bool Safe(string id)=>!string.IsNullOrEmpty(id) && Regex.IsMatch(id,"^[A-Za-z0-9_-]{1,100}$");
        public CheckpointLoad Load(string contract,bool backupOnly=false)
        {
            lock(gate)
            {
                string path=PathFor(contract);
                if(!backupOnly && AtomicDataFile.TryRead(path,out MissionCheckpoint data,out bool future)) return Inspect(data,contract,false);
                if(!backupOnly && AtomicDataFile.TryRead<MissionCheckpoint>(path,out _,out bool later)==false && later)
                    return new CheckpointLoad(CheckpointStatus.Future,null,"Checkpoint de una versión posterior. No se sobrescribirá.");
                if(AtomicDataFile.TryRead(path+".bak",out MissionCheckpoint backup,out _)) return Inspect(backup,contract,true);
                bool exists=File.Exists(path) || File.Exists(path+".bak");
                return new CheckpointLoad(exists?CheckpointStatus.Invalid:CheckpointStatus.None,null,exists?"No se pudo leer el checkpoint. Puedes recuperar un respaldo o reiniciar con confirmación.":string.Empty);
            }
        }
        private static CheckpointLoad Inspect(MissionCheckpoint data,string contract,bool recovered)
        {
            if(data.version>MissionCheckpoint.CurrentVersion) return new CheckpointLoad(CheckpointStatus.Future,null,"Checkpoint de una versión posterior.");
            if(data.version!=MissionCheckpoint.CurrentVersion || data.contractId!=contract)
                return new CheckpointLoad(CheckpointStatus.Invalid,null,"El checkpoint no corresponde a este contrato.");
            return new CheckpointLoad(data.reset?CheckpointStatus.None:recovered?CheckpointStatus.Recovered:CheckpointStatus.Ready,data,recovered?"Se recuperó el respaldo de la misión.":string.Empty);
        }
        public bool TrySave(MissionCheckpoint checkpoint,out string error,bool explicitReset=false)
        {
            lock(gate)
            {
                error=string.Empty;
                CheckpointLoad existing=Load(checkpoint.contractId);
                if(!explicitReset && !existing.CanContinue) { error=existing.Message; return false; }
                try
                {
                    foreach(StainCheckpoint stain in checkpoint.stains) if(stain.density!=null) stain.mask=CheckpointMaskCodec.Encode(stain.density);
                    checkpoint.savedUtc=DateTime.UtcNow.ToString("O");
                    return AtomicDataFile.TryWrite(PathFor(checkpoint.contractId),checkpoint,out error,explicitReset);
                }
                catch(Exception exception) when(exception is IOException || exception is ArgumentException || exception is FormatException)
                { error="No se pudo preparar el checkpoint. El progreso anterior se conserva."; return false; }
            }
        }
        public bool TryReset(string contract,out string error)=>TrySave(new MissionCheckpoint{contractId=contract,reset=true},out error,true);
    }
}
