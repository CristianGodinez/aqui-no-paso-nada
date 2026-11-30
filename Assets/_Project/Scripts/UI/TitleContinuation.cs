using System;
using System.Collections.Generic;
using System.Linq;
using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.Tools;
using UnityEngine;

namespace AquiNoPasoNada.UI
{
    public sealed class TitleContinuation
    {
        public string[] Candidates { get; private set; }=Array.Empty<string>();
        public string Caption { get; private set; }="Sin misión pendiente";
        public void Refresh(CampaignSession session,TitlePresentationSettings settings)
        {
            var candidates=new List<string>();
            if((session.Progress.HasSave || string.IsNullOrEmpty(session.Progress.LoadNotice)) && session.Progress.CanWrite)
            foreach(ContractDefinition contract in session.Catalog.Contracts)
            {
                if(!session.Progress.CanPlay(contract.Identifier)) continue;
                TitleWorldManifest schema=settings.worlds.FirstOrDefault(item=>item.contract==contract.Identifier);
                CheckpointLoad saved=session.Checkpoints.Load(contract.Identifier);
                if(saved.CanContinue && saved.HasProgress && !saved.Data.completed && Valid(saved.Data,schema)) candidates.Add(contract.Identifier);
            }
            Candidates=candidates.ToArray();
            Caption=Candidates.Length==0?"Sin misión pendiente":Candidates.Length>1?Candidates.Length+" misiones pendientes · elegir en SinRastro":session.Catalog.Contract(Candidates[0]).Title;
        }
        public static bool Valid(MissionCheckpoint data,TitleWorldManifest schema)
        {
            if(schema==null || data==null || data.reset || data.completed || data.version!=MissionCheckpoint.CurrentVersion || data.contractId!=schema.contract || data.scenePath!=schema.scene || data.signature!=schema.signature) return false;
            try
            {
                if(data.player==null || !Finite(data.player.position) || !Rotation(data.player.rotation) || !Rotation(data.player.cameraRotation) || !Finite(data.player.pitch) || !Finite(data.player.height) || data.player.height<.5f || data.player.height>3f || !Enum.IsDefined(typeof(ToolKind),data.player.tool)) return false;
                if(data.trashTotal!=schema.trash.Length || data.stainTotal!=schema.stains.Length || data.furnitureTotal!=schema.furniture.Length || !Known(data.trash,schema.trash) || !Known(data.extras,schema.extras)) return false;
                if(data.stains==null || data.furniture==null || data.stains.Count!=schema.stains.Length || data.furniture.Count!=schema.furniture.Length || !Known(data.stains.Select(item=>item.id),schema.stains.Select(item=>item.id)) || !Known(data.furniture.Select(item=>item.id),schema.furniture)) return false;
                foreach(StainCheckpoint stain in data.stains)
                {
                    TitleStainManifest expected=schema.stains.First(item=>item.id==stain.id);
                    if(stain.resolution!=expected.resolution || !Finite(stain.progress)) return false;
                    float[] density=stain.density??CheckpointMaskCodec.Decode(stain.mask,stain.resolution);
                    if(density.Length!=expected.resolution*expected.resolution || density.Any(value=>!Finite(value)||value<0f||value>1f)) return false;
                    float progress=new DirtMask(expected.resolution,expected.seed).ProgressFor(density);
                    if(Mathf.Abs(progress-stain.progress)>=.00001f || (stain.completed?progress<=.999999f:progress>=expected.threshold)) return false;
                }
                foreach(FurnitureCheckpoint item in data.furniture)
                    if(item.state<0 || item.state>3 || !Finite(item.position) || !Finite(item.scale) || item.scale.x<=0f || item.scale.y<=0f || item.scale.z<=0f || !Rotation(item.rotation) || !Finite(item.pickupPosition) || !Rotation(item.pickupRotation) || !Finite(item.destinationPosition) || !Rotation(item.destinationRotation) || !Finite(item.velocity) || !Finite(item.angularVelocity) || !Finite(item.floor) || !Finite(item.recoveryPosition) || !Rotation(item.recoveryRotation) || item.state==2&&!item.hasBody) return false;
                var held=data.furniture.Where(item=>item.state==1).ToArray();
                if(held.Length>1 || (held.Length==0?!string.IsNullOrEmpty(data.player.carriedId):held[0].id!=data.player.carriedId)) return false;
                return !(data.trash.Count==schema.trash.Length && data.stains.All(item=>item.completed) && data.furniture.All(item=>item.state==3));
            }
            catch(Exception error) when(error is ArgumentException || error is FormatException || error is System.IO.IOException || error is NullReferenceException || error is InvalidOperationException) { return false; }
        }
        private static bool Known(IEnumerable<string> values,IEnumerable<string> known)
        {
            if(values==null) return false;
            var allowed=new HashSet<string>(known,StringComparer.Ordinal); var seen=new HashSet<string>(StringComparer.Ordinal);
            foreach(string value in values) if(value==null || !allowed.Contains(value) || !seen.Add(value)) return false;
            return true;
        }
        private static bool Finite(float value)=>!float.IsNaN(value)&&!float.IsInfinity(value)&&Mathf.Abs(value)<1000000f;
        private static bool Finite(Vector3 value)=>Finite(value.x)&&Finite(value.y)&&Finite(value.z);
        private static bool Rotation(Quaternion value)=>Finite(value.x)&&Finite(value.y)&&Finite(value.z)&&Finite(value.w)&&value.x*value.x+value.y*value.y+value.z*value.z+value.w*value.w>.00001f;
    }
}
