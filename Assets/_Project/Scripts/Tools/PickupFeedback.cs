using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.UI;
using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    [DisallowMultipleComponent]
    public sealed class PickupFeedback:MonoBehaviour
    {
        private TrashChainPickup chain;
        private PlayerInteractor interactor;
        private PlayerActivityState activity;
        private ToolViewMotion motion;
        private AudioSource source;
        private ToolResponseSettings settings;
        private bool listeningSingle;
        public int Confirmations { get; private set; }
        public int LastCount { get; private set; }
        public AudioSource Source=>source;
        public void Initialize(TrashChainPickup pickupChain,PlayerActivityState state,ToolViewMotion view,ToolResponseSettings configuration)
        {
            activity=state; motion=view; settings=configuration;
            var emitter=new GameObject("Recogida · efectos"); emitter.transform.SetParent(transform,false);
            source=emitter.AddComponent<AudioSource>(); source.playOnAwake=false; source.volume=settings.pickupVolume;
            emitter.AddComponent<AudioVolumeChannel>().Apply(CampaignSession.Current?.Options.Current.effects??1f,1f);
            interactor=state.GetComponent<PlayerInteractor>(); BindChain(pickupChain);
            activity.Changed+=StateChanged;
        }
        public void BindChain(TrashChainPickup pickupChain)
        {
            if(chain!=null) chain.Collected-=Confirm;
            if(listeningSingle) interactor.Interacted-=Single;
            chain=pickupChain; listeningSingle=chain==null;
            if(chain!=null) chain.Collected+=Confirm;
            else interactor.Interacted+=Single;
        }
        private void Single(IInteractable target) { if(target is TrashPickup) Confirm(1); }
        private void Confirm(int count)
        {
            if(activity.IsPaused || count<1) return;
            LastCount=count; Confirmations++; motion.ReactToPickup(count);
            source.Stop(); if(settings.pickup!=null) source.PlayOneShot(settings.pickup);
            MissionFeedback.Show(count>1?$"¡LIMPIEZA EN CADENA!  +{count} grupos recogidos":"+1 grupo recogido");
        }
        private void StateChanged() { if(activity.IsPaused || activity.GameplayBlocked) source.Stop(); }
        private void OnDisable() { if(source!=null) source.Stop(); }
        private void OnDestroy()
        {
            if(chain!=null) chain.Collected-=Confirm;
            if(listeningSingle && interactor!=null) interactor.Interacted-=Single;
            if(activity!=null) activity.Changed-=StateChanged;
        }
    }
}
