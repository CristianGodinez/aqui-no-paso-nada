using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    public sealed class MopGripModel:MonoBehaviour
    {
        [SerializeField] private Transform cotton;
        [SerializeField] private Transform shaft;
        [SerializeField] private MeshFilter fiberMesh;
        [SerializeField] private Transform ferrule;
        [SerializeField,Min(.015f)] private float handleDiameter=.036f;
        public float HandleDiameter=>handleDiameter;
        public Transform Cotton=>cotton;
        public MeshFilter FiberMesh=>fiberMesh;
        public Vector3 Head=>cotton.position;
        public Vector3 Axis { get; private set; }
        public Vector3 UpperGrip { get; private set; }
        public Vector3 LowerGrip { get; private set; }
        public Transform Shaft=>shaft;
        public float ShaftBaseHeight=>.115f*cotton.localScale.y;
        public void SetHeadScale(float scale) { cotton.localScale=Vector3.one*scale; }
        public void Configure(Transform head,Transform handle) { cotton=head; shaft=handle; }
        public void ConfigureFibers(MeshFilter fibers,Transform sleeve) { fiberMesh=fibers; ferrule=sleeve; }
        public void SetHandleDiameter(float diameter) { handleDiameter=Mathf.Clamp(diameter,.015f,.06f); }
        public void Pose(Vector3 head,Vector3 normal,Vector3 forward,Vector3 handleAnchor,float length,float gripReach=-1f)
        {
            Vector3 tangent=Vector3.ProjectOnPlane(forward,normal).normalized;
            if(tangent.sqrMagnitude<.01f) tangent=Vector3.forward;
            cotton.SetPositionAndRotation(head,Quaternion.LookRotation(tangent,normal));
            Vector3 start=head+normal*ShaftBaseHeight;
            Axis=(handleAnchor-start).normalized;
            if(Axis.sqrMagnitude<.1f) Axis=normal;
            shaft.SetPositionAndRotation(start+Axis*(length*.5f),Quaternion.FromToRotation(Vector3.up,Axis));
            shaft.localScale=new Vector3(handleDiameter,length*.5f,handleDiameter);
            if(ferrule!=null) { ferrule.SetPositionAndRotation(start+Axis*.065f,shaft.rotation); float width=Mathf.Max(.038f,handleDiameter*1.36f); ferrule.localScale=new Vector3(width,.085f,width); }
            float reach=gripReach>0f?Mathf.Clamp(gripReach,.45f,length-.10f):length*.78f;
            UpperGrip=start+Axis*reach; LowerGrip=start+Axis*(reach-.25f);
        }
    }
}
