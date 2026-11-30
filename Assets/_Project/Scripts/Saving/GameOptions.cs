using System;
using System.IO;
using AquiNoPasoNada.Player;
using UnityEngine;

namespace AquiNoPasoNada.Saving
{
    [Serializable]
    public sealed class GameOptions
    {
        public int version=1;
        public bool customSensitivity;
        public float sensitivity=.1f;
        public float master=1f,effects=1f,music=1f;
        public bool fullscreen;
    }

    public sealed class GameOptionsService
    {
        private readonly string path;
        private bool future;
        public GameOptions Current { get; private set; }
        public string Notice { get; private set; }=string.Empty;
        public GameOptionsService(string campaignFile)
        {
            path=Path.Combine(Path.GetDirectoryName(Path.GetFullPath(campaignFile)),"options.json");
            if(!AtomicDataFile.TryRead(path,out GameOptions data,out future))
            {
                if(!future && AtomicDataFile.TryRead(path+".bak",out GameOptions backup,out _)) { data=backup; Notice="Opciones recuperadas del respaldo."; }
            }
            if(data!=null && data.version>1) future=true;
            Current=Valid(data)?data:new GameOptions{fullscreen=Screen.fullScreen};
            if(future) Notice="Opciones de una versión posterior: se conservarán sin sobrescribir.";
        }
        private static bool Valid(GameOptions data)=>data!=null && data.version==1 && Unit(data.master)&&Unit(data.effects)&&Unit(data.music)&&!float.IsNaN(data.sensitivity)&&data.sensitivity>=.01f&&data.sensitivity<=2f;
        private static bool Unit(float value)=>!float.IsNaN(value)&&!float.IsInfinity(value)&&value>=0f&&value<=1f;
        public bool TrySave(GameOptions data,FirstPersonController player,out string error)
        {
            if(future) { error=Notice; return false; }
            if(!Valid(data)) { error="Revisa los valores de las opciones."; return false; }
            if(!AtomicDataFile.TryWrite(path,data,out error)) return false;
            Current=data; Apply(player); return true;
        }
        public void Apply(FirstPersonController player=null)
        {
            AudioListener.volume=Current.master;
            if(player!=null && Current.customSensitivity) player.Sensitivity=Current.sensitivity;
            foreach(AudioSource source in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {
                if(!source.TryGetComponent<AudioVolumeChannel>(out var channel)) channel=source.gameObject.AddComponent<AudioVolumeChannel>();
                channel.Apply(Current.effects,Current.music);
            }
#if !UNITY_EDITOR
            Screen.fullScreenMode=Current.fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed;
#endif
        }
    }
}
