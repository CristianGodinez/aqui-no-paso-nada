using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using UnityEngine;

namespace AquiNoPasoNada.Saving
{
    public sealed class MissionCheckpointWorld
    {
        private readonly MissionManager mission;
        private readonly BonusObjectives bonuses;
        private readonly FirstPersonController player;
        private readonly FurnitureCarryController carry;
        private readonly ToolInventory inventory;
        private readonly Dictionary<string,TrashPickup> trash;
        private readonly Dictionary<string,CleanableStain> stains;
        private readonly Dictionary<string,CarryableFurniture> furniture;
        private readonly FurnitureStack[] stacks;
        public string Signature { get; }
        public MissionCheckpointWorld(MissionManager manager,BonusObjectives extras)
        {
            mission=manager; bonuses=extras; player=mission.Activity.GetComponent<FirstPersonController>();
            carry=player.GetComponent<FurnitureCarryController>(); inventory=player.GetComponent<ToolInventory>();
            trash=Register(mission.Trash.Items,item=>item.Identifier); stains=Register(mission.Stains.Items,item=>item.Identifier);
            furniture=Register(mission.Furniture.Items,item=>item.Identifier);
            stacks=furniture.Values.Where(item=>item.Stack!=null).Select(item=>item.Stack).Distinct().OrderBy(item=>item.Identifier).ToArray();
            var signature=new StringBuilder(mission.gameObject.scene.path);
            foreach(var entry in trash.OrderBy(item=>item.Key)) Append(signature,"trash",entry.Key,entry.Value.transform);
            foreach(var entry in stains.OrderBy(item=>item.Key))
            {
                Append(signature,"stain",entry.Key,entry.Value.transform);
                signature.Append(entry.Value.PatternSeed).Append(':').Append(entry.Value.MaskResolution).Append(':').Append((int)entry.Value.RequiredTool);
            }
            foreach(var entry in furniture.OrderBy(item=>item.Key))
            {
                Append(signature,"furniture",entry.Key,entry.Value.transform);
                Append(signature,"destination",entry.Key,entry.Value.Destination);
            }
            foreach(FurnitureStack stack in stacks) { Append(signature,"stack",stack.Identifier,stack.transform); signature.Append(stack.Capacity).Append(JsonUtility.ToJson(stack.SlotOffset)); }
            if(bonuses!=null) foreach(BonusPickup extra in bonuses.Items.OrderBy(item=>item.Identifier)) Append(signature,"extra",extra.Identifier,extra.transform);
            Signature=AtomicDataFile.Hash(signature.ToString());
        }
        private static Dictionary<string,T> Register<T>(IEnumerable<T> values,Func<T,string> id) where T:Component
        {
            var result=new Dictionary<string,T>(StringComparer.Ordinal);
            foreach(T item in values)
            {
                if(item==null || string.IsNullOrWhiteSpace(id(item)) || result.ContainsKey(id(item))) throw new InvalidOperationException("Los objetivos necesitan identificadores únicos y persistentes: "+typeof(T).Name+" · "+(item!=null?item.name+" · "+id(item):"referencia ausente"));
                result.Add(id(item),item);
            }
            return result;
        }
        [Serializable]
        private sealed class Pose { public Vector3 position,scale; public Quaternion rotation; }
        private static void Append(StringBuilder text,string kind,string id,Transform target)
        {
            text.Append('|').Append(kind).Append(':').Append(id).Append(':').Append(JsonUtility.ToJson(new Pose{position=target.position,rotation=target.rotation,scale=target.lossyScale}));
        }
        public MissionCheckpoint Capture(string contract)
        {
            return new MissionCheckpoint{contractId=contract,scenePath=mission.gameObject.scene.path,signature=Signature,completed=mission.IsCompleted,trashTotal=trash.Count,stainTotal=stains.Count,furnitureTotal=furniture.Count,
                player=player.CaptureCheckpoint((int)inventory.Selected.Kind,carry.Current!=null?carry.Current.Identifier:null),
                trash=trash.Values.Where(item=>item.IsCollected).Select(item=>item.Identifier).ToList(),
                extras=bonuses!=null?bonuses.CompletedIds.ToList():new List<string>(),
                stains=stains.Values.Select(item=>item.CaptureCheckpoint()).ToList(),furniture=furniture.Values.Select(item=>item.CaptureCheckpoint()).ToList()};
        }
        public bool Validate(MissionCheckpoint data,string contract,out string error)
        {
            error="El checkpoint no coincide con este escenario. Puedes recuperar un respaldo o reiniciar con confirmación.";
            if(data==null || data.reset || data.contractId!=contract || data.version!=MissionCheckpoint.CurrentVersion || data.scenePath!=mission.gameObject.scene.path || data.signature!=Signature) return false;
            try
            {
                if(data.player==null || !Finite(data.player.position) || !Rotation(data.player.rotation) || !Rotation(data.player.cameraRotation) || !Finite(data.player.pitch) ||
                    !Finite(data.player.height) || data.player.height<.5f || data.player.height>3f || !Enum.IsDefined(typeof(ToolKind),data.player.tool)) return false;
                if(data.trash==null || !UniqueKnown(data.trash,trash.Keys) || data.extras==null || !UniqueKnown(data.extras,bonuses!=null?bonuses.Items.Select(item=>item.Identifier):Array.Empty<string>())) return false;
                if(data.stains==null || data.stains.Count!=stains.Count || !UniqueKnown(data.stains.Select(item=>item.id),stains.Keys) || data.furniture==null || data.furniture.Count!=furniture.Count || !UniqueKnown(data.furniture.Select(item=>item.id),furniture.Keys)) return false;
                foreach(StainCheckpoint stain in data.stains)
                {
                    if(stain.density==null) stain.density=CheckpointMaskCodec.Decode(stain.mask,stain.resolution);
                    foreach(float value in stain.density) if(!Finite(value) || value<0f || value>1f) return false;
                    if(!Finite(stain.progress) || !stains[stain.id].ValidateCheckpoint(stain)) return false;
                }
                foreach(FurnitureCheckpoint item in data.furniture)
                {
                    if(item.state<0 || item.state>3 || !Finite(item.position) || !Finite(item.scale) || item.scale.x<=0f || item.scale.y<=0f || item.scale.z<=0f ||
                        !Rotation(item.rotation) || !Finite(item.pickupPosition) || !Rotation(item.pickupRotation) || !Finite(item.destinationPosition) || !Rotation(item.destinationRotation) ||
                        !Finite(item.velocity) || !Finite(item.angularVelocity) || !Finite(item.floor) || !Finite(item.recoveryPosition) || !Rotation(item.recoveryRotation)) return false;
                    if(item.state==2 && !item.hasBody) return false;
                }
                FurnitureCheckpoint[] held=data.furniture.Where(item=>item.state==1).ToArray();
                if(held.Length>1 || (held.Length==0?!string.IsNullOrEmpty(data.player.carriedId):held[0].id!=data.player.carriedId)) return false;
                bool completed=data.trash.Count==trash.Count && data.stains.All(item=>item.completed) && data.furniture.All(item=>item.state==3);
                if(data.completed!=completed) return false;
                error=string.Empty; return true;
            }
            catch(Exception exception) when(exception is ArgumentException || exception is FormatException || exception is System.IO.IOException || exception is NullReferenceException)
            { error="El checkpoint está incompleto o dañado. No se aplicó ningún cambio al escenario."; return false; }
        }
        private static bool UniqueKnown(IEnumerable<string> values,IEnumerable<string> known)
        {
            var allowed=new HashSet<string>(known,StringComparer.Ordinal); var seen=new HashSet<string>(StringComparer.Ordinal);
            foreach(string value in values) if(value==null || !allowed.Contains(value) || !seen.Add(value)) return false;
            return true;
        }
        private static bool Finite(float value)=>!float.IsNaN(value) && !float.IsInfinity(value) && Mathf.Abs(value)<1000000f;
        private static bool Finite(Vector3 value)=>Finite(value.x)&&Finite(value.y)&&Finite(value.z);
        private static bool Rotation(Quaternion value)=>Finite(value.x)&&Finite(value.y)&&Finite(value.z)&&Finite(value.w)&&(value.x*value.x+value.y*value.y+value.z*value.z+value.w*value.w)>.00001f;
        public bool Restore(MissionCheckpoint data,string contract,out string error)
        {
            if(!Validate(data,contract,out error)) return false;
            mission.BeginRestore(); carry.Cancel();
            foreach(var entry in trash) entry.Value.RestoreCollected(data.trash.Contains(entry.Key));
            foreach(StainCheckpoint stain in data.stains) stains[stain.id].RestoreCheckpoint(stain);
            foreach(FurnitureCheckpoint item in data.furniture) furniture[item.id].RestoreCheckpoint(item,carry.HandlingSettings);
            foreach(FurnitureStack stack in stacks) stack.Rebuild();
            bonuses?.Restore(data.extras.ToArray(),data.completed);
            mission.Trash.Rebuild(); mission.Stains.Rebuild(); mission.Furniture.Rebuild();
            player.RestoreCheckpoint(data.player); inventory.Select((ToolKind)data.player.tool);
            if(!string.IsNullOrEmpty(data.player.carriedId)) carry.RestoreCarried(furniture[data.player.carriedId]);
            Physics.SyncTransforms(); mission.EndRestore(); return true;
        }
    }
}
