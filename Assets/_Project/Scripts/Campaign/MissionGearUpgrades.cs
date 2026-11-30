using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using UnityEngine;

namespace AquiNoPasoNada.Campaign
{
    public sealed class MissionGearUpgrades:MonoBehaviour
    {
        private CampaignProgress progress;
        private MissionManager mission;
        private PlayerInteractor interactor;
        private FurnitureCarryController carrier;
        private ObjectiveHighlighter detector;
        private TrashChainPickup chain;
        public void Initialize(CampaignProgress company,MissionManager manager) { progress=company; mission=manager; }
        private void Start()
        {
            PlayerActivityState activity=mission.Activity;
            interactor=activity.GetComponent<PlayerInteractor>(); carrier=activity.GetComponent<FurnitureCarryController>(); detector=mission.GetComponent<ObjectiveHighlighter>();
            chain=activity.gameObject.AddComponent<TrashChainPickup>(); chain.Initialize(interactor,activity,activity.GetComponent<ToolInventory>(),mission.Trash.Items);
            if(mission.TryGetComponent<MissionPolish>(out var polish)) polish.SetPickupChain(chain);
            progress.Changed+=Apply; mission.Trash.Changed+=TrashChanged; mission.Stains.Changed+=StainsChanged; mission.Furniture.Changed+=FurnitureChanged;
            Apply();
        }
        private void Apply()
        {
            UpgradeDefinition bag=progress.CurrentUpgrade(UpgradeBranch.Bag),gloves=progress.CurrentUpgrade(UpgradeBranch.Gloves),eye=progress.CurrentUpgrade(UpgradeBranch.Detector);
            interactor.TrashRange=bag?.PickupRange??0f; chain.SetUpgrade(bag?.PickupCount??1,bag?.ChainRadius??0f);
            carrier.SetUpgrade(gloves?.PlacementRange??0f,gloves?.AimScreenMargin??0f); mission.Activity.SetCarrySpeed(gloves?.CarrySpeed??1f);
            if(detector!=null) detector.SetUpgrade(eye?.HighlightDuration??0f,eye?.HighlightCooldown??0f,eye?.HighlightDistance??0f);
        }
        private void TrashChanged(int done,int total) { if(done==total && total>0 && !mission.IsRestoring) MissionFeedback.Show("¡BASURA FUERA! · Todos los grupos recogidos"); }
        private void StainsChanged(int done,int total) { if(done==total && total>0 && !mission.IsRestoring) MissionFeedback.Show("¡NI UNA MANCHA! · Superficies listas"); }
        private void FurnitureChanged(int done,int total) { if(done==total && total>0 && !mission.IsRestoring) MissionFeedback.Show("¡TODO EN SU LUGAR! · Muebles completos"); }
        private void OnDestroy()
        {
            if(progress!=null) progress.Changed-=Apply;
            if(mission!=null) { mission.Trash.Changed-=TrashChanged; mission.Stains.Changed-=StainsChanged; mission.Furniture.Changed-=FurnitureChanged; }
        }
    }
}
