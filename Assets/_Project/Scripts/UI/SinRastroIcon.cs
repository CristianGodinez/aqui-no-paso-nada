using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class SinRastroIcon:MaskableGraphic
    {
        [SerializeField] private int kind;
        public int Kind { get=>kind; set { kind=value; SetVerticesDirty(); } }
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if(Kind<5) { SinRastroUpgradeGlyphs.Draw(mesh,rectTransform.rect,color,Kind); return; }
            switch(Kind)
            {
                case 5: Path(new[]{new Vector2(-.4f,.02f),new Vector2(0f,.4f),new Vector2(.4f,.02f),new Vector2(.32f,.02f),new Vector2(.32f,-.4f),new Vector2(.1f,-.4f),new Vector2(.1f,-.12f),new Vector2(-.1f,-.12f),new Vector2(-.1f,-.4f),new Vector2(-.32f,-.4f),new Vector2(-.32f,.02f)}); break;
                case 6: Path(new[]{new Vector2(0f,.45f),new Vector2(.3f,.13f),new Vector2(.33f,-.15f),new Vector2(.18f,-.37f),new Vector2(-.12f,-.41f),new Vector2(-.34f,-.2f),new Vector2(-.3f,.06f),new Vector2(-.12f,-.06f),new Vector2(-.02f,.12f),new Vector2(0f,.45f)}); break;
                default: Path(new[]{new Vector2(-.4f,-.4f),new Vector2(-.15f,.25f),new Vector2(.25f,-.14f),new Vector2(-.4f,-.4f)}); Line(new Vector2(.1f,.3f),new Vector2(.25f,.43f)); Line(new Vector2(.3f,.08f),new Vector2(.45f,.15f)); Line(new Vector2(.05f,.1f),new Vector2(.12f,.17f)); break;
            }
            void Path(Vector2[] points) { for(int index=1;index<points.Length;index++) Line(points[index-1],points[index]); }
            void Line(Vector2 a,Vector2 b)
            {
                Rect rect=rectTransform.rect; float scale=Mathf.Min(rect.width,rect.height); a=rect.center+a*scale; b=rect.center+b*scale;
                Vector2 normal=new Vector2(-(b-a).y,(b-a).x).normalized*scale*.027f; int start=mesh.currentVertCount;
                mesh.AddVert(a-normal,color,Vector2.zero); mesh.AddVert(a+normal,color,Vector2.zero); mesh.AddVert(b+normal,color,Vector2.zero); mesh.AddVert(b-normal,color,Vector2.zero);
                mesh.AddTriangle(start,start+1,start+2); mesh.AddTriangle(start,start+2,start+3);
            }
        }
    }
}
