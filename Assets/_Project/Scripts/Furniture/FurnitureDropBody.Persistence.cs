using AquiNoPasoNada.Saving;
using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    public sealed partial class FurnitureDropBody
    {
        public void CaptureCheckpoint(FurnitureCheckpoint data)
        {
            if(body==null) TryGetComponent(out body);
            data.hasBody=body!=null; if(body==null) return;
            data.velocity=body.linearVelocity; data.angularVelocity=body.angularVelocity; data.sleeping=body.IsSleeping();
            data.recoveryPosition=recoveryPosition; data.recoveryRotation=recoveryRotation; data.floor=floorHeight;
        }
        public void RestoreCheckpoint(FurnitureCheckpoint data,FurnitureHandlingSettings configuration)
        {
            if(body==null && !TryGetComponent(out body)) body=gameObject.AddComponent<Rigidbody>();
            settings=configuration; recoveryPosition=data.recoveryPosition; recoveryRotation=data.recoveryRotation; floorHeight=data.floor;
            Freeze(); body.position=data.position; body.rotation=data.rotation;
            if(data.state!=2) return;
            body.mass=settings.Mass; body.isKinematic=false; body.useGravity=true;
            body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic; body.interpolation=RigidbodyInterpolation.Interpolate;
            body.linearDamping=settings.LinearDamping; body.angularDamping=settings.AngularDamping; body.maxDepenetrationVelocity=2.5f;
            body.linearVelocity=data.velocity; body.angularVelocity=data.angularVelocity; enabled=true;
            if(data.sleeping) body.Sleep(); else body.WakeUp();
        }
    }
}
