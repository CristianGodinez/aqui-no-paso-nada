using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    public sealed class SinRastroSurface:Image
    {
        [SerializeField] private Color stroke=new Color32(217,207,183,255);
        [SerializeField] private float radius=12f;
        [SerializeField] private float thickness=1.5f;
        public Color Stroke { get=>stroke; set { stroke=value; SetVerticesDirty(); } }
        public float Radius { get=>radius; set { radius=value; SetVerticesDirty(); } }
        public float Thickness { get=>thickness; set { thickness=value; SetVerticesDirty(); } }
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear(); Rect rect=GetPixelAdjustedRect();
            float round=Mathf.Min(radius,Mathf.Min(rect.width,rect.height)*.5f);
            Vector2[] outer=Contour(rect,round);
            Rect inset=new Rect(rect.x+thickness,rect.y+thickness,rect.width-thickness*2f,rect.height-thickness*2f);
            Vector2[] inner=Contour(inset,Mathf.Max(0f,round-thickness)); int count=outer.Length;
            for(int index=0;index<count;index++) mesh.AddVert(outer[index],stroke,Vector2.zero);
            for(int index=0;index<count;index++) mesh.AddVert(inner[index],stroke,Vector2.zero);
            for(int index=0;index<count;index++)
            {
                int next=(index+1)%count;
                mesh.AddTriangle(index,next,count+index); mesh.AddTriangle(next,count+next,count+index);
            }
            for(int index=0;index<count;index++) mesh.AddVert(inner[index],color,Vector2.zero);
            mesh.AddVert(rect.center,color,Vector2.zero);
            for(int index=0;index<count;index++) mesh.AddTriangle(count*3,count*2+index,count*2+(index+1)%count);
        }
        private static Vector2[] Contour(Rect rect,float round)
        {
            var result=new Vector2[28];
            Vector2[] centers={new Vector2(rect.xMax-round,rect.yMax-round),new Vector2(rect.xMin+round,rect.yMax-round),new Vector2(rect.xMin+round,rect.yMin+round),new Vector2(rect.xMax-round,rect.yMin+round)};
            for(int corner=0;corner<4;corner++) for(int segment=0;segment<7;segment++)
            {
                float angle=(corner*90f+segment*15f)*Mathf.Deg2Rad;
                result[corner*7+segment]=centers[corner]+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*round;
            }
            return result;
        }
    }
}
