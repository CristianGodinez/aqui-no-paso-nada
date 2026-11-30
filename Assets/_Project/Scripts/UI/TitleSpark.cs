using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TitleSpark:MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear(); Rect r=rectTransform.rect; Vector2 c=r.center; var vertex=UIVertex.simpleVert; vertex.color=color;
            vertex.position=c; mesh.AddVert(vertex);
            for(int i=0;i<8;i++) { float angle=i*Mathf.PI/4f; float radius=i%2==0?.5f:.12f; vertex.position=c+new Vector2(Mathf.Sin(angle)*r.width,Mathf.Cos(angle)*r.height)*radius; mesh.AddVert(vertex); }
            for(int i=0;i<8;i++) mesh.AddTriangle(0,i+1,(i+1)%8+1);
        }
    }
}
