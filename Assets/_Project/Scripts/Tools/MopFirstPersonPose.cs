using AquiNoPasoNada.Cleaning;
using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    public sealed class MopFirstPersonPose
    {
        private readonly Camera camera;
        private readonly Transform player;
        private readonly ToolResponseSettings settings;
        private readonly RaycastHit[] hits=new RaycastHit[16];
        public Vector3 NearEnd { get; private set; }
        public float StrokeScale { get; private set; }=1f;
        public Vector3 ContactHead { get; private set; }
        public MopFirstPersonPose(Camera view,Transform owner,ToolResponseSettings configuration) { camera=view; player=owner; settings=configuration; }
        public void Pose(MopGripModel model,ToolViewMotion motion)
        {
            Vector3 normal=Vector3.Slerp(Vector3.up,motion.SurfaceNormal,motion.ContactWeight).normalized;
            Vector3 forward=Vector3.ProjectOnPlane(camera.transform.forward,normal).normalized;
            if(forward.sqrMagnitude<.01f) forward=player.forward;
            Vector3 right=Vector3.Cross(normal,forward);
            Vector3 contact=SurfacePoint(motion.ContactPoint,normal);
            float floorDistance=Vector3.ProjectOnPlane(contact-player.position,Vector3.up).magnitude;
            StrokeScale=Mathf.Lerp(.20f,1f,Mathf.InverseLerp(.20f,.90f,floorDistance));
            float clearance=WallClearance(contact,normal,forward,right);
            StrokeScale*=Mathf.Clamp01(clearance/.24f);
            Vector3 sweep=(right*Mathf.Sin(motion.Phase)*settings.mopStroke.x+forward*Mathf.Cos(motion.Phase)*settings.mopStroke.z)*StrokeScale;
            ContactHead=contact+normal*.004f+sweep;
            Vector3 ready=camera.ViewportToWorldPoint(settings.mopIdleViewport);
            ready=ClipReady(ready);
            Vector3 floor=SurfacePoint(ready,Vector3.up);
            Vector3 screen=camera.WorldToViewportPoint(floor);
            if(floor.y<ready.y && screen.z>.1f && screen.y>.14f && screen.y<.30f) ready=floor+Vector3.up*.004f;
            Vector3 head=Vector3.Lerp(ready,ContactHead,motion.ContactWeight)-camera.transform.up*(motion.EquipWeight*.08f);
            float restScale=.70f*Mathf.Clamp(camera.WorldToViewportPoint(ready).z/settings.mopIdleViewport.z,.18f,1f);
            model.SetHeadScale(Mathf.Lerp(restScale,Mathf.Lerp(.65f,1f,Mathf.Clamp01(clearance/.18f)),motion.ContactWeight));
            Vector3 start=head+normal*model.ShaftBaseHeight;
            NearEnd=LowerAnchor(start);
            model.Pose(head,normal,forward,NearEnd,settings.mopFirstPersonHandleLength);
        }
        private Vector3 LowerAnchor(Vector3 start)
        {
            Vector3 origin=camera.transform.position;
            Vector3 target=camera.ViewportToWorldPoint(settings.mopOutsideViewport),ray=(target-origin).normalized,offset=start-origin;
            float along=Vector3.Dot(offset,ray),perpendicular=offset.sqrMagnitude-along*along;
            float squared=settings.mopFirstPersonHandleLength*settings.mopFirstPersonHandleLength;
            float near=along-Mathf.Sqrt(Mathf.Max(0f,squared-perpendicular));
            float depth=Mathf.Lerp(Vector3.Distance(origin,target),Mathf.Max(.15f,near),Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.15f,.4f,near)));
            return origin+ray*depth;
        }
        public Vector3 SurfacePoint(Vector3 point,Vector3 normal)
        {
            int count=Physics.RaycastNonAlloc(point+normal*.05f,-normal,hits,.18f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            float nearest=float.MaxValue; Vector3 surface=point;
            for(int index=0;index<count;index++)
            {
                RaycastHit hit=hits[index];
                if(Excluded(hit.collider) || Vector3.Dot(hit.normal,normal)<.8f || hit.distance>=nearest) continue;
                nearest=hit.distance; surface=hit.point;
            }
            return surface;
        }
        private float WallClearance(Vector3 point,Vector3 normal,Vector3 forward,Vector3 right)
        {
            float nearest=.24f;
            for(int direction=0;direction<4;direction++)
            {
                Vector3 axis=direction<2?forward:right; if(direction%2==1) axis=-axis;
                int count=Physics.RaycastNonAlloc(point+normal*.12f,axis,hits,.24f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
                for(int index=0;index<count;index++)
                    if(!Excluded(hits[index].collider) && Mathf.Abs(Vector3.Dot(hits[index].normal,normal))<.65f) nearest=Mathf.Min(nearest,hits[index].distance);
            }
            return nearest;
        }
        private bool Excluded(Collider collider)=>collider.transform.IsChildOf(player)||collider.GetComponentInParent<CleanableStain>()!=null||collider.GetComponentInParent<TrashPickup>()!=null;
        private Vector3 ClipReady(Vector3 point)
        {
            Vector3 delta=point-camera.transform.position; float distance=delta.magnitude;
            Vector3 origin=camera.transform.position;
            int count=Physics.CapsuleCastNonAlloc(origin+Vector3.up*.04f,origin-Vector3.up*.16f,settings.mopIdleClearance,delta.normalized,hits,distance,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            float clear=distance;
            for(int index=0;index<count;index++) if(!Excluded(hits[index].collider)) clear=Mathf.Min(clear,Mathf.Max(.12f,hits[index].distance-settings.mopIdleSurfaceMargin));
            return camera.transform.position+delta.normalized*clear;
        }
    }
}
