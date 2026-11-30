using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    [DisallowMultipleComponent]
    public sealed partial class FurnitureDropBody : MonoBehaviour
    {
        private Rigidbody body;
        private FurnitureHandlingSettings settings;
        private Vector3 recoveryPosition;
        private Quaternion recoveryRotation;
        private float floorHeight;
        public Rigidbody Body=>body;
        public void Release(FurnitureHandlingSettings configuration,Vector3 forward,float floor)
        {
            settings=configuration; recoveryPosition=transform.position; recoveryRotation=transform.rotation; floorHeight=floor;
            if(body==null && !TryGetComponent(out body)) body=gameObject.AddComponent<Rigidbody>();
            body.mass=settings.Mass; body.isKinematic=false; body.useGravity=true;
            body.interpolation=RigidbodyInterpolation.Interpolate; body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
            body.linearDamping=settings.LinearDamping; body.angularDamping=settings.AngularDamping; body.maxDepenetrationVelocity=2.5f;
            body.linearVelocity=forward*settings.ForwardSpeed; body.angularVelocity=(Vector3.Cross(Vector3.up,forward)+forward*.35f)*settings.AngularSpeed;
            enabled=true; body.WakeUp();
            if(TryGetComponent<FurnitureImpactFeedback>(out var feedback)) feedback.Arm();
        }
        public void Freeze()
        {
            if(TryGetComponent<FurnitureImpactFeedback>(out var feedback)) feedback.Disarm();
            if(body==null) body=GetComponent<Rigidbody>();
            if(body!=null)
            {
                if(!body.isKinematic) { body.linearVelocity=Vector3.zero; body.angularVelocity=Vector3.zero; }
                body.collisionDetectionMode=CollisionDetectionMode.Discrete; body.isKinematic=true; body.useGravity=false;
                body.interpolation=RigidbodyInterpolation.None;
            }
            enabled=false;
        }
        private void FixedUpdate()
        {
            if(body==null || body.isKinematic || settings==null || body.position.y>=floorHeight-settings.RecoveryDepth) return;
            body.position=recoveryPosition; body.rotation=recoveryRotation; body.linearVelocity=Vector3.zero; body.angularVelocity=Vector3.zero;
        }
    }
}
