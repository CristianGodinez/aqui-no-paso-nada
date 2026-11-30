using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    internal static class SinRastroUpgradeGlyphs
    {
        internal static void Draw(VertexHelper mesh,Rect rect,Color primary,int kind)
        {
            var pen=new Painter(mesh,rect); Color fill=SinRastroStyle.Selected,ink=SinRastroStyle.Green;
            switch(kind)
            {
                case 0:
                    pen.Box(new Vector2(0f,-.02f),new Vector2(.86f,.61f),.13f,primary);
                    pen.Box(new Vector2(0f,.02f),new Vector2(.77f,.45f),.1f,fill);
                    pen.Box(new Vector2(0f,-.23f),new Vector2(.86f,.18f),.07f,primary);
                    foreach(Vector2 pore in new[]{new Vector2(-.22f,.1f),new Vector2(.03f,.13f),new Vector2(.25f,.07f),new Vector2(-.09f,-.06f),new Vector2(.18f,-.08f)}) pen.Disc(pore,.035f,ink);
                    break;
                case 1:
                    pen.Line(new Vector2(-.04f,.02f),new Vector2(.34f,.43f),.08f,primary);
                    pen.Line(new Vector2(.23f,.31f),new Vector2(.34f,.43f),.1f,primary);
                    pen.Polygon(new[]{new Vector2(-.4f,-.38f),new Vector2(-.2f,.02f),new Vector2(.02f,.04f),new Vector2(.4f,-.32f)},primary);
                    pen.Polygon(new[]{new Vector2(-.31f,-.32f),new Vector2(-.15f,-.02f),new Vector2(-.02f,0f),new Vector2(.3f,-.28f)},fill);
                    for(int strand=0;strand<5;strand++) pen.Line(new Vector2(-.15f+strand*.04f,-.02f),new Vector2(-.28f+strand*.14f,-.31f),.035f,ink);
                    pen.Line(new Vector2(-.2f,.015f),new Vector2(.025f,.04f),.085f,primary);
                    break;
                case 2:
                    pen.Ellipse(new Vector2(0f,-.08f),new Vector2(.36f,.34f),primary);
                    pen.Polygon(new[]{new Vector2(-.04f,.21f),new Vector2(-.28f,.44f),new Vector2(-.2f,.18f)},primary);
                    pen.Polygon(new[]{new Vector2(.02f,.21f),new Vector2(.25f,.43f),new Vector2(.22f,.15f)},primary);
                    Color crease=Color.Lerp(primary,fill,.8f);
                    pen.Line(new Vector2(-.08f,.12f),new Vector2(-.18f,-.24f),.035f,crease);
                    pen.Line(new Vector2(.08f,.1f),new Vector2(.2f,-.18f),.035f,crease);
                    pen.Line(new Vector2(-.15f,-.29f),new Vector2(.12f,-.31f),.035f,crease);
                    pen.Box(new Vector2(0f,.21f),new Vector2(.23f,.075f),.03f,fill);
                    break;
                case 3:
                    float[] fingers={.31f,.42f,.38f,.28f};
                    for(int index=0;index<4;index++)
                    {
                        float x=-.13f+index*.125f,y=.13f+fingers[index]*.5f;
                        pen.Box(new Vector2(x,y),new Vector2(.12f,fingers[index]),.055f,primary);
                        pen.Box(new Vector2(x,y),new Vector2(.068f,fingers[index]-.06f),.03f,fill);
                    }
                    pen.Line(new Vector2(-.15f,-.05f),new Vector2(-.33f,.14f),.17f,primary); pen.Line(new Vector2(-.15f,-.05f),new Vector2(-.33f,.14f),.11f,fill);
                    pen.Box(new Vector2(.04f,-.07f),new Vector2(.5f,.48f),.13f,primary); pen.Box(new Vector2(.04f,-.06f),new Vector2(.43f,.42f),.1f,fill);
                    pen.Box(new Vector2(.04f,-.35f),new Vector2(.48f,.18f),.035f,primary);
                    pen.Line(new Vector2(-.13f,-.34f),new Vector2(.2f,-.34f),.03f,fill);
                    break;
                default:
                    pen.Line(new Vector2(.19f,.32f),new Vector2(.33f,.48f),.065f,primary);
                    pen.Box(new Vector2(0f,-.04f),new Vector2(.61f,.8f),.1f,primary);
                    pen.Box(new Vector2(0f,-.025f),new Vector2(.52f,.69f),.07f,fill);
                    pen.Box(new Vector2(0f,.12f),new Vector2(.4f,.34f),.035f,ink);
                    pen.Line(new Vector2(-.11f,.12f),new Vector2(.11f,.12f),.025f,fill); pen.Line(new Vector2(0f,.01f),new Vector2(0f,.23f),.025f,fill);
                    pen.Disc(new Vector2(.08f,.18f),.038f,fill);
                    pen.Disc(new Vector2(0f,-.24f),.07f,ink); pen.Disc(new Vector2(-.15f,-.13f),.025f,ink); pen.Disc(new Vector2(.15f,-.13f),.025f,ink);
                    break;
            }
        }
        private sealed class Painter
        {
            private readonly VertexHelper mesh;
            private readonly Rect rect;
            private readonly float scale;
            internal Painter(VertexHelper vertices,Rect bounds) { mesh=vertices; rect=bounds; scale=Mathf.Min(bounds.width,bounds.height); }
            private Vector2 Point(Vector2 normalized)=>rect.center+normalized*scale;
            internal void Polygon(Vector2[] points,Color color)
            {
                int start=mesh.currentVertCount;
                foreach(Vector2 point in points) mesh.AddVert(Point(point),color,Vector2.zero);
                for(int index=1;index<points.Length-1;index++) mesh.AddTriangle(start,start+index,start+index+1);
            }
            internal void Disc(Vector2 center,float radius,Color color)=>Ellipse(center,new Vector2(radius,radius),color);
            internal void Ellipse(Vector2 center,Vector2 radius,Color color)
            {
                var points=new Vector2[32];
                for(int index=0;index<points.Length;index++) { float angle=index*Mathf.PI*2f/points.Length; points[index]=center+Vector2.Scale(new Vector2(Mathf.Cos(angle),Mathf.Sin(angle)),radius); }
                Polygon(points,color);
            }
            internal void Box(Vector2 center,Vector2 size,float radius,Color color)
            {
                var points=new Vector2[28]; float r=Mathf.Min(radius,Mathf.Min(size.x,size.y)*.5f);
                Vector2[] corners={new Vector2(size.x*.5f-r,size.y*.5f-r),new Vector2(-size.x*.5f+r,size.y*.5f-r),new Vector2(-size.x*.5f+r,-size.y*.5f+r),new Vector2(size.x*.5f-r,-size.y*.5f+r)};
                for(int corner=0;corner<4;corner++) for(int step=0;step<7;step++) { float angle=(corner*90f+step*15f)*Mathf.Deg2Rad; points[corner*7+step]=center+corners[corner]+new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*r; }
                Polygon(points,color);
            }
            internal void Line(Vector2 start,Vector2 end,float width,Color color)
            {
                Vector2 normal=new Vector2(-(end-start).y,(end-start).x).normalized*width*.5f;
                Polygon(new[]{start-normal,start+normal,end+normal,end-normal},color); Disc(start,width*.5f,color); Disc(end,width*.5f,color);
            }
        }
    }
}
