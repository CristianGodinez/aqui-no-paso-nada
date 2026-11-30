using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    public sealed class FurnitureDropPlacement
    {
        private readonly Collider[] overlaps=new Collider[64];
        private readonly RaycastHit[] hits=new RaycastHit[64];
        private static readonly float[] Angles={0f,35f,-35f,70f,-70f,110f,-110f,180f};
        public bool TryFind(CarryableFurniture item,Transform player,Camera camera,FurnitureHandlingSettings settings,int mask,out Vector3 position,out Quaternion rotation,out float floor)
        {
            position=default; floor=0f; rotation=Quaternion.Euler(0f,player.eulerAngles.y+180f,0f);
            Vector3 forward=Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up).normalized; if(forward.sqrMagnitude<.01f) forward=player.forward;
            CharacterController character=player.GetComponent<CharacterController>();
            Vector3 half=item.PlacementSize*.5f+Vector3.one*settings.Clearance;
            float distance=Mathf.Max(settings.DropDistance,(character!=null?character.radius:.3f)+Mathf.Max(half.x,half.z)+.15f);
            float height=Mathf.Min(settings.DropHeight,Mathf.Max(.3f,(camera.transform.position.y-player.position.y)*.5f));
            foreach(float angle in Angles) for(int lift=0;lift<2;lift++)
            {
                Vector3 direction=Quaternion.Euler(0f,angle,0f)*forward;
                Vector3 candidate=player.position+direction*distance+Vector3.up*(height+lift*settings.DropLift);
                Vector3 offset=rotation*Vector3.up*(item.PlacementSize.y*.5f);
                int count=Physics.OverlapBoxNonAlloc(candidate+offset,half,overlaps,rotation,mask,QueryTriggerInteraction.Ignore);
                bool blocked=count==overlaps.Length;
                for(int index=0;index<count;index++) blocked|=!Ignored(overlaps[index],item,player);
                if(blocked) continue;
                Vector3 start=player.position+Vector3.up*(height+lift*settings.DropLift)+offset;
                count=Physics.BoxCastNonAlloc(start,half,direction,hits,rotation,distance,mask,QueryTriggerInteraction.Ignore);
                blocked=count==hits.Length;
                for(int index=0;index<count;index++) blocked|=!Ignored(hits[index].collider,item,player);
                if(blocked) continue;
                count=Physics.RaycastNonAlloc(candidate+Vector3.up*.05f,Vector3.down,hits,6f,mask,QueryTriggerInteraction.Ignore);
                float highest=float.NegativeInfinity;
                if(count==hits.Length) continue;
                for(int index=0;index<count;index++) if(!Ignored(hits[index].collider,item,player) && hits[index].normal.y>.5f) highest=Mathf.Max(highest,hits[index].point.y);
                if(float.IsNegativeInfinity(highest)) continue;
                position=candidate; floor=highest; return true;
            }
            return false;
        }
        private static bool Ignored(Collider collider,CarryableFurniture item,Transform player)=>collider.transform.IsChildOf(player) || collider.transform.IsChildOf(item.transform);
    }
}
