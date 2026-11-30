using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    public sealed class MopFiberSolver
    {
        private readonly MopFiberSettings settings;
        private readonly MopFiberWorld world;
        private readonly Vector3[] positions,previous;
        private readonly float[] links;
        private Matrix4x4 frame;
        public int Strands { get; }
        public int Nodes { get; }
        public int Steps { get; private set; }
        public int Contacts { get; private set; }
        public int FloorContacts { get; private set; }
        public Vector3 this[int strand,int node]=>positions[strand*Nodes+node];
        public MopFiberSolver(MopFiberSettings configuration,MopFiberWorld collisions)
        {
            settings=configuration; world=collisions; Strands=Mathf.Clamp(settings.strands,16,64); Nodes=Mathf.Clamp(settings.nodes,6,14);
            positions=new Vector3[Strands*Nodes]; previous=new Vector3[positions.Length]; links=new float[Strands];
            for(int strand=0;strand<Strands;strand++) links[strand]=settings.length*(.95f+.10f*Noise(strand))/(Nodes-1);
        }
        public static float Noise(int index)=>Mathf.Repeat(Mathf.Sin(index*27.31f+3.7f)*43758.54f,1f);
        public Vector3 Root(int strand,int node)
        {
            float angle=strand*Mathf.PI*2f/Strands,ring=.025f+.012f*Noise(strand+91);
            Vector3 radial=new Vector3(Mathf.Cos(angle),0f,Mathf.Sin(angle));
            return radial*ring+Vector3.up*.112f+(radial*.65f-Vector3.up*.76f).normalized*(node*links[strand]);
        }
        public void Reset(Matrix4x4 transform,bool grounded)
        {
            frame=transform;
            for(int strand=0;strand<Strands;strand++) for(int node=0;node<Nodes;node++)
            {
                float t=node/(float)(Nodes-1),angle=strand*Mathf.PI*2f/Strands;
                Vector3 radial=new Vector3(Mathf.Cos(angle),0f,Mathf.Sin(angle)),side=Vector3.Cross(Vector3.up,radial);
                Vector3 point=grounded?radial*(.03f+(.19f+.035f*Noise(strand+11))*Mathf.Sin(t*Mathf.PI*.5f))+Vector3.up*(.009f+.103f*Mathf.Pow(1f-t,1.7f)):Root(strand,0)+radial*(.018f*Mathf.Sin(t*Mathf.PI))-Vector3.up*(links[strand]*(Nodes-1)*t);
                point+=side*(Mathf.Sin(t*Mathf.PI*1.7f+angle)*.012f*t);
                if(node<2) point=Root(strand,node);
                positions[strand*Nodes+node]=previous[strand*Nodes+node]=frame.MultiplyPoint3x4(point);
            }
            if(world!=null) for(int strand=0;strand<Strands;strand++) for(int node=2;node<Nodes;node++)
            {
                int index=strand*Nodes+node; world.Resolve(ref positions[index],positions[index-1],settings.radius*frame.MultiplyVector(Vector3.right).magnitude,out _); previous[index]=positions[index];
            }
        }
        public void StopVelocity() { System.Array.Copy(positions,previous,positions.Length); }
        public void Carry(Matrix4x4 displacement,float follow)
        {
            for(int index=0;index<positions.Length;index++)
            {
                positions[index]=Vector3.Lerp(positions[index],displacement.MultiplyPoint3x4(positions[index]),follow);
                previous[index]=Vector3.Lerp(previous[index],displacement.MultiplyPoint3x4(previous[index]),follow);
            }
        }
        public void Step(float dt,Matrix4x4 transform,bool carried=false)
        {
            frame=transform; float scale=frame.MultiplyVector(Vector3.right).magnitude,radius=settings.radius*scale;
            float damping=carried?Mathf.Max(settings.damping,settings.carriedDamping):settings.damping;
            float speed=carried?Mathf.Min(settings.maximumSpeed,settings.carriedMaximumSpeed):settings.maximumSpeed;
            float retention=Mathf.Exp(-damping*dt),maximum=speed*dt;
            Contacts=0; FloorContacts=0;
            for(int strand=0;strand<Strands;strand++) for(int node=2;node<Nodes;node++)
            {
                int index=strand*Nodes+node; Vector3 value=positions[index];
                positions[index]+=Vector3.ClampMagnitude((value-previous[index])*retention,maximum)+Physics.gravity.normalized*settings.gravity*(dt*dt);
                previous[index]=value;
            }
            for(int iteration=0;iteration<settings.iterations;iteration++)
            {
                Pin();
                for(int strand=0;strand<Strands;strand++)
                {
                    int start=strand*Nodes;
                    for(int node=2;node<Nodes;node++)
                    {
                        int a=start+node-2,b=start+node; float span=links[strand]*scale*Mathf.Lerp(1.3f,1.9f,settings.bending);
                        if((positions[b]-positions[a]).sqrMagnitude<span*span) Link(a,b,span,node<4);
                    }
                    for(int node=2;node<Nodes;node++) Link(start+node-1,start+node,links[strand]*scale,node==2);
                    for(int node=Nodes-1;node>=2;node--) Link(start+node-1,start+node,links[strand]*scale,node==2);
                }
                if(iteration==settings.iterations-1) Separate(radius*1.6f);
                if(iteration%2==1 || iteration==settings.iterations-1) Collide(radius,iteration==settings.iterations-1);
            }
            Pin(); Steps++;
        }
        private void Pin()
        {
            for(int strand=0;strand<Strands;strand++) for(int node=0;node<2;node++) positions[strand*Nodes+node]=previous[strand*Nodes+node]=frame.MultiplyPoint3x4(Root(strand,node));
        }
        private void Link(int a,int b,float length,bool pinned)
        {
            Vector3 delta=positions[b]-positions[a]; float distance=delta.magnitude; if(distance<.000001f) return;
            Vector3 correction=delta*((distance-length)/distance);
            if(!pinned) positions[a]+=correction*.5f;
            positions[b]-=correction*(pinned?1f:.5f);
        }
        private void Separate(float minimum)
        {
            for(int node=4;node<Nodes;node++) for(int a=0;a<Strands;a++) for(int b=a+1;b<Strands;b++)
            {
                int first=a*Nodes+node,second=b*Nodes+node; Vector3 delta=positions[second]-positions[first]; float squared=delta.sqrMagnitude;
                if(squared>=minimum*minimum || squared<.0000001f) continue;
                float distance=Mathf.Sqrt(squared); Vector3 push=delta*((minimum-distance)*.5f/distance); positions[first]-=push; positions[second]+=push;
            }
        }
        private void Collide(float radius,bool friction)
        {
            if(world==null) return;
            for(int strand=0;strand<Strands;strand++) for(int node=2;node<Nodes;node++)
            {
                int index=strand*Nodes+node;
                bool contact=world.Resolve(ref positions[index],previous[index],radius,out Vector3 normal);
                if(world.Sweep(ref positions[index],positions[index-1],radius,out Vector3 linkNormal)) { normal=(normal+linkNormal).normalized; contact=true; }
                if(!contact) continue;
                if(friction)
                {
                    Vector3 velocity=positions[index]-previous[index];
                    previous[index]=positions[index]-Vector3.ProjectOnPlane(velocity,normal)*(1f-settings.friction)-normal*Mathf.Max(0f,Vector3.Dot(velocity,normal));
                    Contacts++; if(normal.y>.6f) FloorContacts++;
                }
            }
        }
    }
}
