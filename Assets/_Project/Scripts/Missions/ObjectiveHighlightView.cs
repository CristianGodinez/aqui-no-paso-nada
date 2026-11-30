using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Missions
{
    public sealed class ObjectiveHighlightView
    {
        private readonly IHighlightObjective objective;
        private readonly MeshFilter[] parts;
        private readonly MeshRenderer[] renderers;
        private readonly MaterialPropertyBlock properties=new MaterialPropertyBlock();
        public IHighlightObjective Objective=>objective;
        public bool IsPending=>objective.HighlightRoot!=null && objective.HighlightPending;
        public ObjectiveHighlightView(IHighlightObjective target)
        {
            objective=target;
            parts=target.HighlightRoot.GetComponentsInChildren<MeshFilter>(true).Where(item=>item.GetComponent<MeshRenderer>()!=null).ToArray();
            renderers=parts.Select(item=>item.GetComponent<MeshRenderer>()).ToArray();
        }
        public void Draw(Camera camera,ObjectiveHighlightSettings settings,Mesh marker,float time,float maximumDistance=-1f)
        {
            float range=maximumDistance>0f?maximumDistance:settings.Distance;
            if(!IsPending) return;
            Vector3 position=objective is Cleaning.TrashPickup pickup?pickup.InteractionPosition:objective.HighlightRoot.position;
            if((position-camera.transform.position).sqrMagnitude>range*range) return;
            Color color=settings.ColorFor(objective.HighlightKind); color.a=.46f+.12f*Mathf.Sin(time*settings.PulseFrequency*Mathf.PI*2f);
            properties.SetColor("_BaseColor",color); properties.SetTexture("_BaseMap",objective.HighlightMask!=null?objective.HighlightMask:Texture2D.whiteTexture);
            Bounds bounds=default; bool visible=false;
            for(int index=0;index<parts.Length;index++)
            {
                MeshFilter part=parts[index]; MeshRenderer renderer=renderers[index];
                if(part==null || part.sharedMesh==null || !renderer.enabled || !renderer.gameObject.activeInHierarchy) continue;
                if(!visible) bounds=renderer.bounds; else bounds.Encapsulate(renderer.bounds);
                visible=true;
                var parameters=new RenderParams(settings.OverlayMaterial){camera=camera,worldBounds=renderer.bounds,matProps=properties,
                    shadowCastingMode=ShadowCastingMode.Off,receiveShadows=false,layer=2};
                for(int submesh=0;submesh<part.sharedMesh.subMeshCount;submesh++) Graphics.RenderMesh(parameters,part.sharedMesh,submesh,part.transform.localToWorldMatrix);
            }
            if(!visible) return;
            Vector3 point=bounds.center+Vector3.up*(bounds.extents.y+.17f);
            float scale=Mathf.Clamp(Vector3.Distance(point,camera.transform.position)*.012f,.1f,.48f);
            color.a=.95f; properties.SetColor("_BaseColor",color); properties.SetTexture("_BaseMap",Texture2D.whiteTexture);
            var iconParameters=new RenderParams(settings.OverlayMaterial){camera=camera,worldBounds=new Bounds(point,Vector3.one*scale*2f),matProps=properties,
                shadowCastingMode=ShadowCastingMode.Off,receiveShadows=false,layer=2};
            Graphics.RenderMesh(iconParameters,marker,0,Matrix4x4.TRS(point,camera.transform.rotation,Vector3.one*scale));
        }
        public static Mesh CreateMarker()
        {
            var mesh=new Mesh{name="Indicador temporal de objetivo"};
            mesh.vertices=new[]{new Vector3(0f,1f,0f),new Vector3(1f,0f,0f),new Vector3(0f,-1f,0f),new Vector3(-1f,0f,0f),new Vector3(0f,.6f,0f),new Vector3(.6f,0f,0f),new Vector3(0f,-.6f,0f),new Vector3(-.6f,0f,0f)};
            mesh.triangles=new[]{0,1,5,0,5,4,1,2,6,1,6,5,2,3,7,2,7,6,3,0,4,3,4,7};
            mesh.RecalculateBounds(); return mesh;
        }
    }
}
