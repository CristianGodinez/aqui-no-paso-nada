using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class TitleScrim:MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vertices)
        {
            vertices.Clear(); Rect area=rectTransform.rect;
            float[] columns={0f,.3f,.52f,.78f,1f},opacity={.92f,.84f,.44f,.05f,0f};
            for(int index=0;index<columns.Length;index++)
            {
                float x=Mathf.Lerp(area.xMin,area.xMax,columns[index]);
                vertices.AddVert(new Vector3(x,area.yMin),new Color(.016f,.031f,.027f,Mathf.Max(opacity[index],.42f)),Vector2.zero);
                vertices.AddVert(new Vector3(x,area.yMax),new Color(.018f,.033f,.028f,opacity[index]),Vector2.zero);
                if(index==0) continue;
                int start=(index-1)*2; vertices.AddTriangle(start,start+1,start+3); vertices.AddTriangle(start,start+3,start+2);
            }
        }
    }
}
