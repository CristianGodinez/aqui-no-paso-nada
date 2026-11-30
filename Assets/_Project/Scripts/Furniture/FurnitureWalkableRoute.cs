using System.Collections.Generic;
using AquiNoPasoNada.Cleaning;
using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    public sealed class FurnitureWalkableRoute
    {
        private const float Cell = .55f;
        private const int Budget = 5000;
        private static readonly Vector2Int[] Steps = { new Vector2Int(1,0), new Vector2Int(-1,0), new Vector2Int(0,1), new Vector2Int(0,-1), new Vector2Int(1,1), new Vector2Int(1,-1), new Vector2Int(-1,1), new Vector2Int(-1,-1) };
        private readonly Collider[] overlaps = new Collider[64];
        private readonly RaycastHit[] hits = new RaycastHit[64];
        private readonly Dictionary<Vector2Int, Node> nodes = new Dictionary<Vector2Int, Node>();
        private readonly HashSet<Vector2Int> blocked = new HashSet<Vector2Int>();
        private readonly List<Node> open = new List<Node>();
        private readonly List<Vector3> candidates = new List<Vector3>();
        private Transform player, carried;
        private Vector3 origin;
        private int mask;
        private float radius, height;
        private float targetHeight;
        private CarryableFurniture targetItem;
        public int VisitedNodes { get; private set; }

        public bool Find(Vector3 start, Vector3 destination, Transform playerRoot, Transform carriedRoot, int layerMask, List<Vector3> result,float destinationHeight=1f)
        {
            result.Clear(); nodes.Clear(); blocked.Clear(); open.Clear(); candidates.Clear(); VisitedNodes=0;
            player=playerRoot; carried=carriedRoot; mask=layerMask;
            targetHeight=Mathf.Max(.3f,destinationHeight); targetItem=carriedRoot!=null?carriedRoot.GetComponent<CarryableFurniture>():null;
            CharacterController body=player!=null?player.GetComponent<CharacterController>():null;
            radius=body!=null?Mathf.Clamp(body.radius+.015f,.24f,.4f):.28f;
            height=body!=null?Mathf.Max(1.65f,body.height):1.75f;
            if(!Floor(start,start.y,out origin)) return false;
            for(int ring=0;ring<3;ring++)
            for(int angle=0;angle<16;angle++)
            {
                Vector3 probe=destination+Quaternion.Euler(0f,angle*22.5f,0f)*Vector3.forward*(.85f+ring*.5f);
                if(Floor(probe,origin.y,out Vector3 floor) && Clear(floor) && SeesDestination(floor,destination)) candidates.Add(floor);
            }
            if(candidates.Count==0) return false;
            candidates.Sort((a,b)=>(a-origin).sqrMagnitude.CompareTo((b-origin).sqrMagnitude));
            foreach(Vector3 candidate in candidates)
                if(Segment(origin,candidate)) { result.Add(origin); result.Add(candidate); return true; }
            Node first=new Node { key=Vector2Int.zero, position=origin, cost=0f, score=Heuristic(origin) };
            nodes.Add(first.key,first); open.Add(first);
            float limitX=Mathf.Abs(destination.x-origin.x)+20f,limitZ=Mathf.Abs(destination.z-origin.z)+20f;
            while(open.Count>0 && VisitedNodes<Budget)
            {
                int best=0;
                for(int index=1;index<open.Count;index++) if(open[index].score<open[best].score) best=index;
                Node current=open[best]; open.RemoveAt(best); current.closed=true; VisitedNodes++;
                foreach(Vector3 goal in candidates)
                {
                    if(Distance(current.position,goal)>=Cell*1.6f || !Segment(current.position,goal)) continue;
                    Node last=current;
                    while(last!=null) { result.Add(last.position); last=last.parent; }
                    result.Reverse(); result.Add(goal); Simplify(result); return true;
                }
                foreach(Vector2Int step in Steps)
                {
                    Vector2Int key=current.key+step;
                    if(Mathf.Abs(key.x*Cell)>limitX || Mathf.Abs(key.y*Cell)>limitZ) continue;
                    Node next=GetNode(key);
                    if(next==null || next.closed || Mathf.Abs(next.position.y-current.position.y)>.28f) continue;
                    if(step.x!=0 && step.y!=0 && (GetNode(current.key+new Vector2Int(step.x,0))==null || GetNode(current.key+new Vector2Int(0,step.y))==null)) continue;
                    if(!Sweep(current.position,next.position)) continue;
                    float cost=current.cost+Distance(current.position,next.position);
                    if(cost>=next.cost) continue;
                    next.cost=cost; next.score=cost+Heuristic(next.position); next.parent=current;
                    if(!next.open) { next.open=true; open.Add(next); }
                }
            }
            return false;
        }

        public bool IsSectionClear(Vector3 from,Vector3 to) => Segment(from,to);

        private float Heuristic(Vector3 point)
        {
            float distance=float.PositiveInfinity;
            foreach(Vector3 candidate in candidates) distance=Mathf.Min(distance,Distance(point,candidate));
            return distance;
        }

        private Node GetNode(Vector2Int key)
        {
            if(nodes.TryGetValue(key,out Node found)) return found;
            if(blocked.Contains(key)) return null;
            Vector3 probe=origin+new Vector3(key.x*Cell,0f,key.y*Cell);
            if(!Floor(probe,origin.y,out Vector3 floor) || !Clear(floor)) { blocked.Add(key); return null; }
            var node=new Node { key=key, position=floor, cost=float.PositiveInfinity };
            nodes.Add(key,node); return node;
        }

        private bool Floor(Vector3 probe,float reference,out Vector3 point)
        {
            point=default;
            int count=Physics.RaycastNonAlloc(new Vector3(probe.x,reference+.42f,probe.z),Vector3.down,hits,1f,mask,QueryTriggerInteraction.Ignore);
            if(count==hits.Length) return false;
            float highest=float.NegativeInfinity;
            for(int index=0;index<count;index++)
            {
                RaycastHit hit=hits[index];
                if(Ignored(hit.collider) || hit.normal.y<.8f || hit.collider.GetComponentInParent<CarryableFurniture>()!=null || hit.collider.GetComponentInParent<TrashPickup>()!=null) continue;
                highest=Mathf.Max(highest,hit.point.y);
            }
            if(float.IsNegativeInfinity(highest)) return false;
            point=new Vector3(probe.x,highest,probe.z); return true;
        }

        private bool Clear(Vector3 floor)
        {
            int count=Physics.OverlapCapsuleNonAlloc(floor+Vector3.up*(radius+.035f),floor+Vector3.up*(height-radius),radius,overlaps,mask,QueryTriggerInteraction.Ignore);
            if(count==overlaps.Length) return false;
            for(int index=0;index<count;index++) if(!Ignored(overlaps[index])) return false;
            return true;
        }

        private bool SeesDestination(Vector3 floor,Vector3 destination)
        {
            Vector3 eye=floor+Vector3.up*(height-.15f),center=destination+Vector3.up*(targetHeight*.5f);
            for(int sample=0;sample<3;sample++)
            {
                Vector3 point=destination+Vector3.up*(targetHeight*(.25f+sample*.35f)),delta=point-eye;
                int count=Physics.RaycastNonAlloc(eye,delta.normalized,hits,Mathf.Max(0f,delta.magnitude-.015f),mask,QueryTriggerInteraction.Ignore);
                bool blockedSight=count==hits.Length;
                for(int index=0;index<count;index++)
                {
                    Collider collider=hits[index].collider;
                    if(Ignored(collider) || targetItem!=null && FurniturePlacementClearance.Allows(targetItem,collider) || collider.bounds.Contains(center)) continue;
                    blockedSight=true;
                }
                if(!blockedSight) return true;
            }
            return false;
        }

        private bool Sweep(Vector3 from,Vector3 to)
        {
            Vector3 delta=to-from;
            if(delta.sqrMagnitude<.0001f) return true;
            int count=Physics.CapsuleCastNonAlloc(from+Vector3.up*(radius+.035f),from+Vector3.up*(height-radius),radius,delta.normalized,hits,delta.magnitude,mask,QueryTriggerInteraction.Ignore);
            if(count==hits.Length) return false;
            for(int index=0;index<count;index++) if(!Ignored(hits[index].collider)) return false;
            return true;
        }

        private bool Segment(Vector3 from,Vector3 to)
        {
            if(!Sweep(from,to)) return false;
            int samples=Mathf.CeilToInt(Distance(from,to)/.4f);
            for(int index=1;index<samples;index++)
            {
                Vector3 expected=Vector3.Lerp(from,to,index/(float)samples);
                if(!Floor(expected,expected.y,out Vector3 actual) || Mathf.Abs(actual.y-expected.y)>.18f) return false;
            }
            return true;
        }

        private void Simplify(List<Vector3> path)
        {
            int index=0;
            while(index<path.Count-2)
            {
                int last=path.Count-1;
                while(last>index+1 && !Segment(path[index],path[last])) last--;
                if(last>index+1) path.RemoveRange(index+1,last-index-1);
                index++;
            }
        }

        private bool Ignored(Collider collider) => player!=null && collider.transform.IsChildOf(player) || carried!=null && collider.transform.IsChildOf(carried);
        private static float Distance(Vector3 a,Vector3 b) => Vector2.Distance(new Vector2(a.x,a.z),new Vector2(b.x,b.z));
        private sealed class Node { public Vector2Int key; public Vector3 position; public float cost,score; public bool open,closed; public Node parent; }
    }
}
