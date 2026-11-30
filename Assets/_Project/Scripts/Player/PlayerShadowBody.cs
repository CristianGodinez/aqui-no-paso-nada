using UnityEngine;

namespace AquiNoPasoNada.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerShadowBody : MonoBehaviour
    {
        [SerializeField] private Transform head;
        [SerializeField] private Transform torso;
        [SerializeField] private Transform hips;
        [SerializeField] private Transform leftThigh;
        [SerializeField] private Transform leftShin;
        [SerializeField] private Transform leftFoot;
        [SerializeField] private Transform rightThigh;
        [SerializeField] private Transform rightShin;
        [SerializeField] private Transform rightFoot;
        [SerializeField] private Transform leftArm;
        [SerializeField] private Transform rightArm;
        [SerializeField] private Transform neck;
        [SerializeField] private Transform leftForearm;
        [SerializeField] private Transform rightForearm;
        [SerializeField] private Transform leftHand;
        [SerializeField] private Transform rightHand;
        private float currentHeight=1.8f;
        public void ConfigureLimbs(Transform collar,Transform forearmL,Transform forearmR,Transform handL,Transform handR)
        { neck=collar; leftForearm=forearmL; rightForearm=forearmR; leftHand=handL; rightHand=handR; }
        public bool HasValidReferences => head != null && torso != null && hips != null &&
            leftThigh != null && leftShin != null && leftFoot != null && rightThigh != null &&
            rightShin != null && rightFoot != null && leftArm != null && rightArm != null;

        public void Pose(float height, float phase, float movement, float airborne=0f, Vector2 direction=default)
        {
            currentHeight=height;
            float crouch=Mathf.InverseLerp(1.8f,1.05f,height);
            float hipHeight=Mathf.Lerp(.91f,.46f,crouch);
            float stride=Mathf.Sin(phase)*movement*(1f-.5f*crouch);
            float sway=Mathf.Sin(phase)*movement*.012f;
            head.localPosition=new Vector3(sway*.4f,height-.14f,.13f*crouch);
            head.localScale=new Vector3(.235f,.28f,.24f);
            torso.localPosition=new Vector3(sway,Mathf.Lerp(1.245f,.65f,crouch),.07f*crouch);
            torso.localScale=new Vector3(.43f,Mathf.Lerp(.57f,.44f,crouch),.265f);
            torso.localRotation=Quaternion.Euler(16f*crouch+Mathf.Max(0f,movement-1f)*8f,0f,-direction.x*movement*2f);
            hips.localPosition=new Vector3(sway*.5f,hipHeight,-.05f*crouch);
            hips.localScale=new Vector3(.34f,.23f,.255f);
            if(neck!=null) { neck.localPosition=new Vector3(sway*.4f,height-.295f,.11f*crouch); neck.localScale=new Vector3(.13f,.13f,.14f); }
            Vector2 travel=direction.sqrMagnitude>.01f?direction.normalized:Vector2.up;
            PoseLeg(leftThigh,leftShin,leftFoot,-.105f,hipHeight,crouch,stride,airborne,travel);
            PoseLeg(rightThigh,rightShin,rightFoot,.105f,hipHeight,crouch,-stride,airborne,travel);
            PoseArm(leftArm,leftForearm,leftHand,-1f,height,crouch,-stride,airborne);
            PoseArm(rightArm,rightForearm,rightHand,1f,height,crouch,stride,airborne);
        }
        private static void PoseLeg(Transform thigh,Transform shin,Transform foot,float side,float hipHeight,float crouch,float stride,float airborne,Vector2 direction)
        {
            Vector3 hip=new Vector3(side,hipHeight,-.05f*crouch);
            Vector3 ankle=new Vector3(side+stride*.12f*direction.x,.065f+Mathf.Max(0f,stride)*.065f,stride*.24f*direction.y);
            Vector3 knee=(hip+ankle)*.5f+Vector3.forward*(.29f*crouch+airborne*.09f+Mathf.Max(0f,stride)*.045f);
            Segment(thigh,hip,knee,.155f); Segment(shin,knee,ankle,.115f);
            foot.localPosition=ankle+new Vector3(0f,-.025f,.045f); foot.localScale=new Vector3(.125f,.08f,.235f);
        }
        private static void PoseArm(Transform upper,Transform forearm,Transform hand,float side,float height,float crouch,float stride,float airborne)
        {
            Vector3 shoulder=new Vector3(side*.17f,height-.42f,.05f*crouch);
            Vector3 elbow=shoulder+new Vector3(side*.025f,-.255f+.08f*crouch,-.035f+stride*.09f);
            Vector3 palm=elbow+new Vector3(-side*.025f,-.235f+.10f*crouch+.06f*airborne,.07f+.14f*crouch+stride*.12f);
            if(forearm==null) { Segment(upper,shoulder,palm,.105f); return; }
            Segment(upper,shoulder,elbow,.12f); Segment(forearm,elbow,palm,.095f);
            if(hand!=null) { hand.localPosition=palm+Vector3.down*.035f; hand.localScale=new Vector3(.085f,.13f,.07f); }
        }

        private static void Segment(Transform part, Vector3 start, Vector3 end, float width)
        {
            Vector3 axis = end - start;
            part.localPosition = (start + end) * 0.5f;
            part.localRotation = Quaternion.FromToRotation(Vector3.up, axis);
            part.localScale = new Vector3(width, axis.magnitude * 0.5f + width * .5f, width);
        }
        public void HoldTool(Vector3 upperGrip,Vector3 lowerGrip,bool both)
        {
            HoldArm(rightArm,rightForearm,rightHand,transform.InverseTransformPoint(lowerGrip),1f);
            if(both) HoldArm(leftArm,leftForearm,leftHand,transform.InverseTransformPoint(upperGrip),-1f);
        }
        private void HoldArm(Transform upper,Transform forearm,Transform hand,Vector3 grip,float side)
        {
            if(forearm==null || hand==null) return;
            float crouch=Mathf.InverseLerp(1.8f,1.05f,currentHeight);
            Vector3 shoulder=new Vector3(side*.17f,currentHeight-.42f,.05f*crouch);
            Vector3 elbow=Vector3.Lerp(shoulder,grip,.5f)+new Vector3(side*.09f,-.09f,-.08f);
            Segment(upper,shoulder,elbow,.12f); Segment(forearm,elbow,grip,.10f);
            hand.localPosition=grip; hand.localRotation=Quaternion.FromToRotation(Vector3.up,grip-elbow); hand.localScale=new Vector3(.10f,.14f,.095f);
        }
    }
}
