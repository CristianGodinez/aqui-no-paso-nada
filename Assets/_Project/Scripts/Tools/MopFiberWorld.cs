using AquiNoPasoNada.Cleaning;
using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    public sealed class MopFiberWorld
    {
        private readonly Collider[] colliders=new Collider[48];
        private readonly RaycastHit[] hits=new RaycastHit[24];
        private readonly Transform owner;
        private int count;
        public MopFiberWorld(Transform excludedOwner) { owner=excludedOwner; }
        private bool Excluded(Collider collider)=>collider==null || (owner!=null && collider.transform.IsChildOf(owner)) || collider.GetComponentInParent<CleanableStain>()!=null || collider.GetComponentInParent<TrashPickup>()!=null;
        public bool Refresh(Vector3 head,float reach)
        {
            int found=Physics.OverlapSphereNonAlloc(head,reach+.15f,colliders,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore); count=0;
            for(int index=0;index<found;index++) if(!Excluded(colliders[index])) colliders[count++]=colliders[index];
            int rays=Physics.RaycastNonAlloc(head+Vector3.up*.16f,Vector3.down,hits,reach+.16f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            for(int index=0;index<rays;index++) if(!Excluded(hits[index].collider) && hits[index].normal.y>.6f)
            {
                bool cached=false; for(int item=0;item<count;item++) if(colliders[item]==hits[index].collider) cached=true;
                if(!cached) { int slot=count<colliders.Length?count++:colliders.Length-1; colliders[slot]=hits[index].collider; }
                return true;
            }
            return false;
        }
        public bool Resolve(ref Vector3 point,Vector3 previous,float radius,out Vector3 normal)
        {
            bool contact=Sweep(ref point,previous,radius,out normal);
            for(int index=0;index<count;index++)
            {
                Collider collider=colliders[index]; if(collider==null || !collider.enabled || !collider.gameObject.activeInHierarchy) continue;
                Bounds bounds=collider.bounds; if(bounds.SqrDistance(point)>radius*radius) continue;
                Vector3 nearest=collider.ClosestPoint(point),delta=point-nearest; float squared=delta.sqrMagnitude;
                Vector3 axis;
                if(squared>radius*radius) continue;
                if(squared>.00000001f) { axis=delta/Mathf.Sqrt(squared); point=nearest+axis*radius; }
                else if(collider is BoxCollider box)
                {
                    Vector3 local=box.transform.InverseTransformPoint(point)-box.center,half=box.size*.5f,scale=box.transform.lossyScale;
                    Vector3 distances=Vector3.Scale(half-new Vector3(Mathf.Abs(local.x),Mathf.Abs(local.y),Mathf.Abs(local.z)),new Vector3(Mathf.Abs(scale.x),Mathf.Abs(scale.y),Mathf.Abs(scale.z)));
                    int side=distances.x<distances.y?(distances.x<distances.z?0:2):(distances.y<distances.z?1:2);
                    Vector3 localNormal=Vector3.zero; localNormal[side]=local[side]<0f?-1f:1f; local[side]=half[side]*localNormal[side];
                    axis=box.transform.TransformDirection(localNormal).normalized; point=box.transform.TransformPoint(local+box.center)+axis*radius;
                }
                else
                {
                    Vector3 movement=point-previous;
                    if(movement.sqrMagnitude>.00000001f && collider.Raycast(new Ray(previous,movement.normalized),out RaycastHit hit,movement.magnitude+radius)) { axis=hit.normal; point=hit.point+axis*radius; }
                    else
                    {
                        Vector3 outward=point-bounds.center; if(outward.sqrMagnitude<.000001f) outward=Vector3.up;
                        Vector3 outside=point+outward.normalized*(bounds.size.magnitude+radius),surface=collider.ClosestPoint(outside);
                        axis=(outside-surface).normalized; point=surface+axis*radius;
                    }
                }
                normal+=axis; contact=true;
            }
            if(contact) normal.Normalize(); return contact;
        }
        public bool Sweep(ref Vector3 point,Vector3 origin,float radius,out Vector3 normal)
        {
            normal=Vector3.zero; Vector3 delta=point-origin; float length=delta.magnitude; if(length<.00001f) return false;
            var ray=new Ray(origin,delta/length); float nearest=length+radius; bool contact=false;
            for(int index=0;index<count;index++)
            {
                Collider collider=colliders[index]; if(collider==null || !collider.enabled) continue;
                Bounds bounds=collider.bounds; bounds.Expand(radius*2f);
                if(!bounds.IntersectRay(ray,out float distance) || distance>nearest) continue;
                if(!collider.Raycast(ray,out RaycastHit hit,nearest) || Vector3.Dot(hit.normal,delta)>=0f) continue;
                nearest=hit.distance; normal=hit.normal; point=hit.point+normal*radius; contact=true;
            }
            return contact;
        }
    }
}
