using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    [DisallowMultipleComponent]
    public sealed class FurnitureImpactFeedback:MonoBehaviour
    {
        private PlayerActivityState activity;
        private ToolResponseSettings settings;
        private AudioSource source;
        private bool armed;
        private double nextImpact;
        public int Impacts { get; private set; }
        public AudioSource Source=>source;
        public void Initialize(PlayerActivityState player,ToolResponseSettings configuration) { activity=player; settings=configuration; activity.Changed+=StateChanged; }
        public void Arm() { armed=true; nextImpact=Time.timeAsDouble; }
        public void Disarm() { armed=false; if(source!=null) source.Stop(); }
        private void OnCollisionEnter(Collision collision)
        {
            if(!armed || settings==null || activity.IsPaused || Time.timeAsDouble<nextImpact || collision.relativeVelocity.magnitude<settings.impactMinimumSpeed) return;
            if(!TryGetComponent<Rigidbody>(out var body) || body.isKinematic) return;
            if(source==null)
            {
                var emitter=new GameObject("Golpe de plástico · efectos"); emitter.transform.SetParent(transform,false);
                source=emitter.AddComponent<AudioSource>(); source.playOnAwake=false; source.spatialBlend=.85f; source.maxDistance=14f; source.volume=settings.impactVolume;
                emitter.AddComponent<AudioVolumeChannel>().Apply(CampaignSession.Current?.Options.Current.effects??1f,1f);
            }
            nextImpact=Time.timeAsDouble+settings.impactCooldown; Impacts++;
            if(settings.furnitureImpact!=null) source.PlayOneShot(settings.furnitureImpact,Mathf.Clamp01(collision.relativeVelocity.magnitude/3f));
        }
        private void StateChanged() { if(activity.IsPaused && source!=null) source.Stop(); }
        private void OnDisable() { Disarm(); }
        private void OnDestroy() { if(activity!=null) activity.Changed-=StateChanged; }
    }
}
