using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Furniture
{
    public sealed class FurnitureGuidanceTrail
    {
        private readonly FurnitureWalkableRoute planner=new FurnitureWalkableRoute();
        private readonly List<Vector3> route=new List<Vector3>();
        private readonly List<Vector3> visible=new List<Vector3>();
        private readonly List<Vector3> vertices=new List<Vector3>();
        private readonly List<int> triangles=new List<int>();
        private GameObject root;
        private LineRenderer line;
        private Mesh arrows;
        private Material fallback;
        private CarryableFurniture current;
        private Vector3 lastStart,lastGoal;
        private float nextSearch;
        public bool IsVisible=>root!=null && root.activeSelf && route.Count>1;
        public IReadOnlyList<Vector3> Points=>route;
        public int SearchNodes=>planner.VisitedNodes;

        public void Tick(CarryableFurniture item,Transform player,bool active,int mask,FurnitureHandlingSettings settings,float targetHeight)
        {
            if(item==null || !active) { Hide(); return; }
            if(item!=current) { current=item; nextSearch=0f; route.Clear(); }
            CharacterController body=player.GetComponent<CharacterController>();
            Vector3 start=player.position;
            if(body!=null) start.y=body.bounds.min.y;
            Vector3 goal=item.Destination.position;
            bool offRoute=DistanceFromRoute(start,out int nearest)>.85f;
            bool needsRoute=route.Count<2 || (goal-lastGoal).sqrMagnitude>.05f || offRoute;
            if(!needsRoute && Time.unscaledTime>=nextSearch)
            {
                needsRoute=!planner.IsSectionClear(start,route[Mathf.Min(nearest+1,route.Count-1)]);
                nextSearch=Time.unscaledTime+.9f;
            }
            if(needsRoute && (Time.unscaledTime>=nextSearch || route.Count>1 && Time.unscaledTime>=nextSearch-.55f))
            {
                Physics.SyncTransforms(); planner.Find(start,goal,player,item.transform,mask,route,targetHeight);
                lastStart=start; lastGoal=goal; nextSearch=Time.unscaledTime+.9f;
            }
            if(route.Count<2) { if(root!=null) root.SetActive(false); return; }
            Ensure(settings); root.SetActive(true); Trim(start);
            line.positionCount=visible.Count;
            for(int index=0;index<visible.Count;index++) line.SetPosition(index,visible[index]);
            DrawArrows();
        }

        private float DistanceFromRoute(Vector3 point,out int nearest)
        {
            nearest=0; float best=float.PositiveInfinity;
            for(int index=0;index<route.Count-1;index++)
            {
                Vector3 a=route[index],delta=route[index+1]-a;
                float t=delta.sqrMagnitude>.001f?Mathf.Clamp01(Vector3.Dot(point-a,delta)/delta.sqrMagnitude):0f;
                float distance=(point-a-delta*t).sqrMagnitude;
                if(distance<best) { best=distance; nearest=index; }
            }
            return Mathf.Sqrt(best);
        }

        private void Ensure(FurnitureHandlingSettings settings)
        {
            if(root!=null) return;
            root=new GameObject("Rastro azul hacia el destino"); root.layer=2;
            Material material=settings.GuidanceMaterial;
            if(material==null)
            {
                fallback=new Material(Shader.Find("Universal Render Pipeline/Unlit")); fallback.SetColor("_BaseColor",settings.GuidanceColor); material=fallback;
            }
            line=root.AddComponent<LineRenderer>(); line.sharedMaterial=material; line.useWorldSpace=true;
            line.widthMultiplier=settings.GuidanceWidth; line.startColor=Color.white; line.endColor=Color.white;
            line.shadowCastingMode=ShadowCastingMode.Off; line.receiveShadows=false; line.numCapVertices=3; line.numCornerVertices=3;
            var child=new GameObject("Flechas de recorrido"); child.layer=2; child.transform.SetParent(root.transform,false);
            arrows=new Mesh { name="Flechas del rastro" }; arrows.MarkDynamic(); child.AddComponent<MeshFilter>().sharedMesh=arrows;
            var renderer=child.AddComponent<MeshRenderer>(); renderer.sharedMaterial=material; renderer.shadowCastingMode=ShadowCastingMode.Off; renderer.receiveShadows=false;
        }

        private void Trim(Vector3 start)
        {
            visible.Clear(); int nearest=0; float best=float.PositiveInfinity; Vector3 point=route[0];
            for(int index=0;index<route.Count-1;index++)
            {
                Vector3 a=route[index],delta=route[index+1]-a;
                float t=delta.sqrMagnitude>.001f?Mathf.Clamp01(Vector3.Dot(start-a,delta)/delta.sqrMagnitude):0f;
                Vector3 candidate=a+delta*t; float distance=(candidate-start).sqrMagnitude;
                if(distance<best) { best=distance; nearest=index; point=candidate; }
            }
            visible.Add(point+Vector3.up*.055f);
            for(int index=nearest+1;index<route.Count;index++) visible.Add(route[index]+Vector3.up*.055f);
        }

        private void DrawArrows()
        {
            vertices.Clear(); triangles.Clear(); float distance=.35f+Mathf.Repeat(Time.time*.55f,.85f);
            for(int segment=0;segment<visible.Count-1;segment++)
            {
                Vector3 delta=visible[segment+1]-visible[segment]; float length=delta.magnitude;
                if(length<.001f) continue;
                Vector3 direction=delta/length,right=Vector3.Cross(Vector3.up,direction).normalized;
                while(distance<length)
                {
                    Vector3 point=visible[segment]+direction*distance+Vector3.up*.008f;
                    int offset=vertices.Count;
                    vertices.Add(point+direction*.19f); vertices.Add(point-direction*.12f-right*.15f);
                    vertices.Add(point-direction*.04f); vertices.Add(point-direction*.12f+right*.15f);
                    triangles.Add(offset); triangles.Add(offset+2); triangles.Add(offset+1);
                    triangles.Add(offset); triangles.Add(offset+3); triangles.Add(offset+2);
                    distance+=.85f;
                }
                distance-=length;
            }
            arrows.Clear(); arrows.SetVertices(vertices); arrows.SetTriangles(triangles,0); arrows.RecalculateBounds();
        }

        public void Hide() { if(root!=null) root.SetActive(false); current=null; route.Clear(); }
        public void Dispose() { Destroy(root); Destroy(arrows); Destroy(fallback); root=null; arrows=null; fallback=null; }
        private static void Destroy(Object item) { if(item==null) return; if(Application.isPlaying) Object.Destroy(item); else Object.DestroyImmediate(item); }
    }
}
