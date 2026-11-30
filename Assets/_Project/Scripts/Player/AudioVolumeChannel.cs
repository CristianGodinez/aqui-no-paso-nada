using UnityEngine;

namespace AquiNoPasoNada.Player
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class AudioVolumeChannel:MonoBehaviour
    {
        [SerializeField] private bool music;
        private AudioSource[] sources;
        private float[] originals;
        public void Configure(bool isMusic) { music=isMusic; }
        public void Apply(float effects,float musicLevel)
        {
            if(sources==null)
            {
                sources=GetComponents<AudioSource>(); originals=new float[sources.Length];
                for(int index=0;index<sources.Length;index++) originals[index]=sources[index].volume;
            }
            for(int index=0;index<sources.Length;index++) if(sources[index]!=null) sources[index].volume=originals[index]*(music?musicLevel:effects);
        }
    }
}
