using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Tools;
using UnityEngine;

namespace AquiNoPasoNada.Missions
{
    [DefaultExecutionOrder(700)]
    [DisallowMultipleComponent]
    public sealed class MissionPolish:MonoBehaviour
    {
        private MissionManager mission;
        private TrashChainPickup pickupChain;
        public ToolViewMotion Motion { get; private set; }
        public PickupFeedback Pickup { get; private set; }
        public void Initialize(MissionManager manager) { mission=manager; }
        public void SetPickupChain(TrashChainPickup chain) { pickupChain=chain; if(Pickup!=null) Pickup.BindChain(chain); }
        private void Start()
        {
            ToolResponseSettings settings=Resources.Load<ToolResponseSettings>("Tools/RespuestaHerramientas");
            if(settings==null || mission==null) { Debug.LogError("Falta la configuración de respuesta del Hito 5C.",this); enabled=false; return; }
            var player=mission.Activity;
            var cleaning=player.GetComponent<ToolCleaningController>();
            Motion=player.gameObject.AddComponent<ToolViewMotion>(); Motion.Initialize(player.GetComponent<ToolInventory>(),cleaning,player,settings);
            player.gameObject.AddComponent<ToolGripPresentation>().Initialize(player.GetComponent<ToolInventory>(),Motion,cleaning,player,settings);
            Pickup=gameObject.AddComponent<PickupFeedback>(); Pickup.Initialize(pickupChain!=null?pickupChain:player.GetComponent<TrashChainPickup>(),player,Motion,settings);
            foreach(CleaningFeedback feedback in FindObjectsByType<CleaningFeedback>())
                if(feedback.gameObject.scene==gameObject.scene) feedback.SetPolish(mission,settings);
            foreach(FurniturePlacementFeedback feedback in FindObjectsByType<FurniturePlacementFeedback>())
                if(feedback.gameObject.scene==gameObject.scene) feedback.SetPolish(mission,settings);
            foreach(CarryableFurniture chair in mission.Furniture.Items)
            {
                if(!chair.TryGetComponent<FurnitureImpactFeedback>(out var impact)) impact=chair.gameObject.AddComponent<FurnitureImpactFeedback>();
                impact.Initialize(player,settings);
            }
        }
    }
}
