using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    public sealed class FirstPersonHands:MonoBehaviour
    {
        [SerializeField] private Transform leftUpper,leftForearm,leftHand;
        [SerializeField] private Transform rightUpper,rightForearm,rightHand;
        public Transform LeftGrip=>leftHand;
        public Transform RightGrip=>rightHand;
        public void Configure(Transform upperL,Transform forearmL,Transform handL,Transform upperR,Transform forearmR,Transform handR)
        { leftUpper=upperL; leftForearm=forearmL; leftHand=handL; rightUpper=upperR; rightForearm=forearmR; rightHand=handR; }
        public void Pose(Camera camera,Vector3 upperGrip,Vector3 lowerGrip,Vector3 axis,bool both)
        {
            leftUpper.gameObject.SetActive(both); leftForearm.gameObject.SetActive(both); leftHand.gameObject.SetActive(both);
            PoseArm(camera,rightUpper,rightForearm,rightHand,lowerGrip,axis,1f);
            if(both) PoseArm(camera,leftUpper,leftForearm,leftHand,upperGrip,axis,-1f);
        }
        private static void PoseArm(Camera camera,Transform upper,Transform forearm,Transform hand,Vector3 grip,Vector3 axis,float side)
        {
            Vector3 shoulder=camera.transform.TransformPoint(new Vector3(side*.33f,-.43f,-.1f));
            Vector3 outward=Vector3.ProjectOnPlane(shoulder-grip,axis).normalized;
            if(outward.sqrMagnitude<.01f) outward=camera.transform.right*side;
            Quaternion rotation=Quaternion.LookRotation(Vector3.Cross(outward,axis),axis);
            hand.SetPositionAndRotation(grip,rotation);
            Vector3 wrist=hand.TransformPoint(new Vector3(.105f,0f,0f));
            Vector3 elbow=Vector3.Lerp(shoulder,wrist,.55f)+camera.transform.TransformDirection(new Vector3(side*.075f,-.09f,0f));
            Segment(upper,shoulder,elbow,.115f); Segment(forearm,elbow,wrist,.09f);
        }
        private static void Segment(Transform part,Vector3 start,Vector3 end,float width)
        {
            part.SetPositionAndRotation((start+end)*.5f,Quaternion.FromToRotation(Vector3.up,end-start));
            part.localScale=new Vector3(width,(end-start).magnitude*.5f+width*.35f,width);
        }
    }
}
