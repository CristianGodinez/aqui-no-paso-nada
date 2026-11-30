using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Player;
using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    [DefaultExecutionOrder(800)]
    [DisallowMultipleComponent]
    public sealed class ToolViewMotion:MonoBehaviour
    {
        private ToolInventory inventory;
        private ToolCleaningController cleaning;
        private PlayerActivityState activity;
        private ToolResponseSettings settings;
        private readonly Transform[] views=new Transform[3];
        private readonly Vector3[] positions=new Vector3[3];
        private readonly Quaternion[] rotations=new Quaternion[3];
        private readonly RaycastHit[] bagHits=new RaycastHit[16];
        private Vector3 bagScale=Vector3.one;
        private bool contact;
        private Vector3 point,normal;
        private float phase,equip,pickup;
        public bool HasContact=>contact;
        public float ContactWeight { get; private set; }
        public int PickupPulses { get; private set; }
        public Vector3 ContactPoint=>point;
        public Vector3 SurfaceNormal=>normal.sqrMagnitude>.1f?normal:Vector3.up;
        public float Phase=>phase;
        public float EquipWeight=>settings!=null?equip/settings.equipDuration:0f;
        public void Initialize(ToolInventory tools,ToolCleaningController controller,PlayerActivityState state,ToolResponseSettings configuration)
        {
            inventory=tools; cleaning=controller; activity=state; settings=configuration;
            for(int index=0;index<3;index++)
            {
                views[index]=inventory.ViewFor((ToolKind)index);
                if(views[index]==null) continue;
                positions[index]=views[index].localPosition; rotations[index]=views[index].localRotation;
                if(index==(int)ToolKind.TrashBag) bagScale=views[index].localScale;
            }
            inventory.SelectionChanged+=Selected; cleaning.ContactChanged+=Contact; activity.Changed+=StateChanged;
        }
        public void ReactToPickup(int count) { if(count<1) return; pickup=settings.pickupDuration; PickupPulses++; }
        private void Selected(ToolDefinition tool) { contact=false; ContactWeight=0f; phase=0f; equip=settings.equipDuration; pickup=0f; }
        private void Contact(bool active,Vector3 position,Vector3 surfaceNormal)
        {
            contact=active && activity.CanUseTools && !activity.IsPaused;
            if(contact) { point=position; normal=surfaceNormal; }
        }
        private void StateChanged()
        {
            if(activity.CanUseTools && !activity.GameplayBlocked) return;
            ResetPose();
        }
        private void LateUpdate()
        {
            if(inventory==null) return;
            float dt=Time.deltaTime;
            if(!activity.CanUseTools) { ResetPose(); return; }
            ContactWeight=Mathf.MoveTowards(ContactWeight,contact?1f:0f,dt*(contact?settings.contactResponse:settings.returnResponse));
            ToolKind kind=inventory.Selected!=null?inventory.Selected.Kind:ToolKind.TrashBag;
            for(int index=0;index<3;index++) if(index!=(int)kind && views[index]!=null) views[index].SetLocalPositionAndRotation(RestPosition((ToolKind)index),RestRotation((ToolKind)index));
            Transform view=views[(int)kind]; if(view==null) return;
            Vector3 position=RestPosition(kind); Quaternion rotation=RestRotation(kind);
            if(ContactWeight>0f && kind==ToolKind.Mop) phase+=dt*settings.mopFrequency*Mathf.PI*2f;
            if(ContactWeight>0f && kind==ToolKind.Sponge)
            {
                phase+=dt*settings.spongeFrequency*Mathf.PI*2f;
                Vector3 tangent=Vector3.ProjectOnPlane(cleaning.ViewCamera.transform.forward,normal).normalized;
                if(tangent.sqrMagnitude<.01f) tangent=Vector3.ProjectOnPlane(cleaning.ViewCamera.transform.up,normal).normalized;
                Quaternion surface=Quaternion.LookRotation(tangent,normal);
                Vector3 offset=new Vector3(Mathf.Sin(phase)*settings.spongeStroke.x,0f,Mathf.Cos(phase)*settings.spongeStroke.z);
                Vector3 world=point+normal*.035f+surface*offset;
                Transform parent=view.parent;
                position=Vector3.Lerp(position,parent.InverseTransformPoint(world),ContactWeight);
                Quaternion target=Quaternion.Inverse(parent.rotation)*surface*Quaternion.Euler(0f,Mathf.Cos(phase)*4f,0f);
                rotation=Quaternion.Slerp(rotation,target,ContactWeight);
            }
            if(equip>0f)
            {
                float weight=equip/settings.equipDuration; position+=new Vector3(.025f,-.18f,-.06f)*weight;
                rotation*=Quaternion.Euler(-12f*weight,0f,8f*weight); equip=Mathf.Max(0f,equip-dt);
            }
            if(pickup>0f)
            {
                float weight=Mathf.Sin((1f-pickup/settings.pickupDuration)*Mathf.PI);
                position+=new Vector3(-.003f,.015f,-.008f)*weight; rotation*=Quaternion.Euler(-1.5f*weight,0f,1.2f*weight);
                pickup=Mathf.Max(0f,pickup-dt);
            }
            float blend=1f-Mathf.Exp(-(contact?settings.contactResponse:settings.returnResponse)*dt);
            view.localPosition=Vector3.Lerp(view.localPosition,position,blend); view.localRotation=Quaternion.Slerp(view.localRotation,rotation,blend);
        }
        private Vector3 RestPosition(ToolKind kind)
        {
            if(cleaning==null || settings==null || views[(int)kind]==null) return positions[(int)kind];
            Vector3 anchor=kind==ToolKind.TrashBag?settings.bagViewport:kind==ToolKind.Sponge?settings.spongeViewport:Vector3.zero;
            if(kind==ToolKind.Mop) return positions[(int)kind];
            Vector3 world=cleaning.ViewCamera.ViewportToWorldPoint(anchor);
            if(kind==ToolKind.TrashBag) world=FrameBag(world);
            return views[(int)kind].parent.InverseTransformPoint(world);
        }
        private Vector3 FrameBag(Vector3 world)
        {
            Vector3 origin=cleaning.ViewCamera.transform.position,delta=world-origin;
            float distance=delta.magnitude,scale=1f;
            int count=Physics.RaycastNonAlloc(origin,delta.normalized,bagHits,distance+.6f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            for(int index=0;index<count;index++)
            {
                Collider collider=bagHits[index].collider;
                if(collider.transform.IsChildOf(transform) || collider.GetComponentInParent<CleanableStain>()!=null || collider.GetComponentInParent<TrashPickup>()!=null) continue;
                scale=Mathf.Min(scale,Mathf.Clamp((bagHits[index].distance-.08f)/(distance+.6f),.12f,1f));
            }
            views[(int)ToolKind.TrashBag].localScale=bagScale*scale;
            return origin+delta*scale;
        }
        private Quaternion RestRotation(ToolKind kind)
        {
            if(settings==null) return rotations[(int)kind];
            return kind==ToolKind.TrashBag?Quaternion.FromToRotation(Vector3.up,settings.bagMouthNormal.normalized):kind==ToolKind.Sponge?Quaternion.Euler(-50f,0f,-8f):rotations[(int)kind];
        }
        private void ResetPose()
        {
            contact=false; ContactWeight=0f; phase=0f; equip=0f; pickup=0f;
            for(int index=0;index<3;index++) if(views[index]!=null) views[index].SetLocalPositionAndRotation(RestPosition((ToolKind)index),RestRotation((ToolKind)index));
        }
        private void OnDisable() { ResetPose(); }
        private void OnDestroy()
        {
            if(inventory!=null) inventory.SelectionChanged-=Selected;
            if(cleaning!=null) cleaning.ContactChanged-=Contact;
            if(activity!=null) activity.Changed-=StateChanged;
        }
    }
}
