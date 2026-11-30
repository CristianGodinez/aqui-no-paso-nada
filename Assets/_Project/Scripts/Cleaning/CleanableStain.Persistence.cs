using System;
using AquiNoPasoNada.Saving;

namespace AquiNoPasoNada.Cleaning
{
    public sealed partial class CleanableStain
    {
        private Func<bool> gameplayGate;
        public int MaskResolution=>maskResolution;
        public int PatternSeed=>patternSeed;
        public void SetGameplayGate(Func<bool> gate) { gameplayGate=gate; }
        public bool ValidateCheckpoint(StainCheckpoint data)
        {
            if(mask==null) InitializeMask();
            if(data.resolution!=mask.Resolution || data.density==null || data.density.Length!=mask.Resolution*mask.Resolution) return false;
            float value=mask.ProgressFor(data.density);
            return Math.Abs(value-data.progress)<.00001f && (data.completed?value>.999999f:value<completionThreshold);
        }
        public StainCheckpoint CaptureCheckpoint()
        {
            if(mask==null) InitializeMask();
            return new StainCheckpoint{id=identifier,resolution=mask.Resolution,completed=completed,progress=progress,density=mask.ExportDensity()};
        }
        public void RestoreCheckpoint(StainCheckpoint data)
        {
            if(mask==null) InitializeMask();
            mask.RestoreDensity(data.density); completed=data.completed; progress=completed?1f:mask.Progress;
            texture.SetPixels32(mask.Pixels); texture.Apply(false,false); textureDirty=false;
            stainRenderer.enabled=!completed; stainCollider.enabled=!completed;
        }
    }
}
