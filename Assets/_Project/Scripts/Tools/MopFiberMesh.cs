using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    public sealed class MopFiberMesh
    {
        private const int Plies=3,Sides=5;
        private readonly int strands,nodes,rows;
        private readonly float radius;
        private readonly Vector3[] centers,vertices,normals;
        public Mesh Mesh { get; }
        public MopFiberMesh(MopFiberSolver solver,MopFiberSettings settings)
        {
            strands=solver.Strands; nodes=solver.Nodes; rows=(nodes-1)*2+1; radius=settings.radius;
            centers=new Vector3[strands*nodes]; vertices=new Vector3[strands*rows*Plies*Sides]; normals=new Vector3[vertices.Length];
            var uvs=new Vector2[vertices.Length]; var triangles=new int[strands*(rows-1)*Plies*Sides*6]; int index=0;
            for(int strand=0;strand<strands;strand++) for(int ply=0;ply<Plies;ply++) for(int row=0;row<rows;row++) for(int side=0;side<Sides;side++)
            {
                int current=((strand*Plies+ply)*rows+row)*Sides+side;
                uvs[current]=new Vector2(side/(float)Sides,row/(float)(rows-1));
                if(row==rows-1) continue;
                int a=current,b=current+Sides,c=current-side+(side+1)%Sides,d=c+Sides;
                triangles[index++]=a; triangles[index++]=c; triangles[index++]=b; triangles[index++]=c; triangles[index++]=d; triangles[index++]=b;
            }
            Mesh=new Mesh{name="Algodón trenzado flexible · instancia"}; Mesh.MarkDynamic(); Mesh.vertices=vertices; Mesh.normals=normals; Mesh.uv=uvs; Mesh.triangles=triangles;
        }
        public void Update(MopFiberSolver solver,Matrix4x4 inverse)
        {
            for(int strand=0;strand<strands;strand++) for(int node=0;node<nodes;node++) centers[strand*nodes+node]=inverse.MultiplyPoint3x4(solver[strand,node]);
            for(int strand=0;strand<strands;strand++) for(int row=0;row<rows;row++)
            {
                float value=row*.5f,t=row/(float)(rows-1); Vector3 point=Sample(strand,value);
                Vector3 tangent=(Sample(strand,Mathf.Min(nodes-1,value+.2f))-Sample(strand,Mathf.Max(0f,value-.2f))).normalized;
                if(tangent.sqrMagnitude<.1f) tangent=Vector3.down;
                Vector3 right=Vector3.Cross(tangent,Mathf.Abs(tangent.y)>.95f?Vector3.forward:Vector3.up).normalized,up=Vector3.Cross(tangent,right);
                float width=radius*Mathf.Lerp(.96f,.78f,Mathf.Pow(t,5f));
                for(int ply=0;ply<Plies;ply++)
                {
                    float twist=t*Mathf.PI*4f+ply*Mathf.PI*2f/Plies+strand*.71f;
                    Vector3 center=point+(right*Mathf.Cos(twist)+up*Mathf.Sin(twist))*(width*.52f);
                    for(int side=0;side<Sides;side++)
                    {
                        float angle=side*Mathf.PI*2f/Sides; Vector3 normal=right*Mathf.Cos(angle)+up*Mathf.Sin(angle);
                        int index=((strand*Plies+ply)*rows+row)*Sides+side; vertices[index]=center+normal*(width*.48f); normals[index]=normal;
                    }
                }
            }
            Mesh.SetVertices(vertices); Mesh.SetNormals(normals); Mesh.RecalculateBounds();
        }
        private Vector3 Sample(int strand,float value)
        {
            int start=strand*nodes,i=Mathf.Min(nodes-2,Mathf.FloorToInt(value)); float t=value-i;
            Vector3 a=centers[start+Mathf.Max(0,i-1)],b=centers[start+i],c=centers[start+i+1],d=centers[start+Mathf.Min(nodes-1,i+2)];
            return .5f*((2f*b)+(-a+c)*t+(2f*a-5f*b+4f*c-d)*(t*t)+(-a+3f*b-3f*c+d)*(t*t*t));
        }
    }
}
