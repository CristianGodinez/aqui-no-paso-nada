using UnityEngine;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Tools;

namespace AquiNoPasoNada.Furniture
{
    public sealed class FurniturePlacementFeedback : MonoBehaviour
    {
        [SerializeField] private FurnitureCounter counter;
        [SerializeField] private AudioSource source;
        [SerializeField] private AudioClip confirmation;
        [SerializeField] private ParticleSystem particles;
        private MissionManager mission;
        public int Confirmations { get; private set; }
        public AudioSource Source=>source;
        public AudioClip Confirmation=>confirmation;
        public void SetPolish(MissionManager manager,ToolResponseSettings settings)
        {
            mission=manager; confirmation=settings.furniturePlaced; mission.Activity.Changed+=ActivityChanged;
        }
        private void ActivityChanged()
        {
            if(mission.Activity.IsPaused || mission.IsRestoring)
            {
                if(source!=null) source.Stop(); if(particles!=null) particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        public void Configure(FurnitureCounter furnitureCounter, AudioSource audioSource, AudioClip clip, ParticleSystem effect)
        {
            counter = furnitureCounter;
            source = audioSource;
            confirmation = clip;
            particles = effect;
        }

        private void OnEnable()
        {
            if (counter != null)
                counter.FurniturePlaced += Play;
        }

        private void OnDisable()
        {
            if (counter != null)
                counter.FurniturePlaced -= Play;
            if(source!=null) source.Stop();
        }

        private void Play(CarryableFurniture furniture)
        {
            if(mission!=null && (mission.IsRestoring || mission.Activity.IsPaused)) return;
            Confirmations++;
            transform.position = furniture.Destination.position + Vector3.up * 0.45f;
            if (source != null && confirmation != null)
                source.PlayOneShot(confirmation);
            if (particles != null)
                particles.Emit(8);
        }
        private void OnDestroy() { if(mission!=null) mission.Activity.Changed-=ActivityChanged; }
    }
}
