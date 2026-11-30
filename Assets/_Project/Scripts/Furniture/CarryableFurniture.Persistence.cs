using AquiNoPasoNada.Saving;
using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    public sealed partial class CarryableFurniture
    {
        public bool IsCarried=>carried;
        public void SetDestinationPresentation(bool visible) { if(carried) SetMarker(visible); }
        public FurnitureCheckpoint CaptureCheckpoint()
        {
            TryGetComponent<Rigidbody>(out var body);
            bool dropped=body!=null && !body.isKinematic;
            var data=new FurnitureCheckpoint{id=identifier,state=placed?3:carried?1:dropped?2:0,
                position=carried?originalPosition:dropped?body.position:transform.position,
                rotation=carried?originalRotation:dropped?body.rotation:transform.rotation,
                scale=originalScale,pickupPosition=originalPosition,pickupRotation=originalRotation,
                destinationPosition=destination.position,destinationRotation=destination.rotation};
            if(TryGetComponent<FurnitureDropBody>(out var physics)) physics.CaptureCheckpoint(data);
            return data;
        }
        public void RestoreCheckpoint(FurnitureCheckpoint data,FurnitureHandlingSettings settings)
        {
            originalScale=data.scale; transform.SetParent(originalParent,false);
            transform.SetPositionAndRotation(data.position,data.rotation); RestorePhysicalState(); originalWorldScale=transform.lossyScale;
            originalPosition=data.pickupPosition; originalRotation=data.pickupRotation; placed=data.state==3;
            ApplyGroundPresentation(placed);
            destination.SetPositionAndRotation(data.destinationPosition,data.destinationRotation);
            if(data.hasBody)
            {
                if(!TryGetComponent<FurnitureDropBody>(out var physics)) physics=gameObject.AddComponent<FurnitureDropBody>();
                physics.RestoreCheckpoint(data,settings);
            }
        }
    }
}
