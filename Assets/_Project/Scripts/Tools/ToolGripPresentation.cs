using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Player;
using UnityEngine;
using UnityEngine.Rendering;

namespace AquiNoPasoNada.Tools
{
    [DefaultExecutionOrder(900)]
    [DisallowMultipleComponent]
    public sealed class ToolGripPresentation:MonoBehaviour
    {
        private ToolInventory tools;
        private ToolViewMotion motion;
        private PlayerActivityState activity;
        private PlayerShadow shadow;
        private Camera camera;
        private ToolResponseSettings settings;
        private CharacterController character;
        private MopFirstPersonPose firstPersonPose;
        private GameObject openBag;
        private MopGripModel mop,shadowMop;
        private Transform shadowBag,shadowSponge;

        public MopGripModel Mop=>mop;
        public GameObject OpenBag=>openBag;
        public Vector3 MopNearEnd=>firstPersonPose.NearEnd;
        public float MopStrokeScale=>firstPersonPose.StrokeScale;
        public MopGripModel ShadowMop=>shadowMop;
        public Transform ShadowBag=>shadowBag;
        public MopCottonDynamics CottonPhysics { get; private set; }
        public void Initialize(ToolInventory inventory,ToolViewMotion movement,ToolCleaningController cleaning,PlayerActivityState state,ToolResponseSettings configuration)
        {
            tools=inventory; motion=movement; activity=state; settings=configuration; camera=cleaning.ViewCamera; shadow=GetComponent<PlayerShadow>(); character=GetComponent<CharacterController>();
            if(settings.mopModel==null || shadow==null || shadow.Body==null)
            { Debug.LogError("Faltan el trapeador o el cuerpo de sombra para la presentación.",this); enabled=false; return; }
            shadowBag=CloneShadow(tools.ViewFor(ToolKind.TrashBag),"Bolsa sujeta · sombra");
            shadowSponge=CloneShadow(tools.ViewFor(ToolKind.Sponge),"Esponja sujeta · sombra");
            Transform bagView=tools.ViewFor(ToolKind.TrashBag);
            foreach(Renderer renderer in bagView.GetComponentsInChildren<Renderer>(true)) renderer.enabled=false;
            if(settings.openBagModel!=null) { openBag=Instantiate(settings.openBagModel,bagView,false); SetRendering(openBag,ShadowCastingMode.Off,2); }
            else Debug.LogWarning("Falta el prefab de bolsa abierta FPS; las demás herramientas siguen disponibles.",this);
            Transform view=tools.ViewFor(ToolKind.Mop);
            foreach(Renderer renderer in view.GetComponentsInChildren<Renderer>(true)) renderer.enabled=false;
            mop=Instantiate(settings.mopModel,view,false); SetRendering(mop.gameObject,ShadowCastingMode.Off,2);
            firstPersonPose=new MopFirstPersonPose(camera,transform,settings);
            shadowMop=Instantiate(settings.mopModel,transform,false); SetRendering(shadowMop.gameObject,ShadowCastingMode.ShadowsOnly,gameObject.layer);
            mop.SetHandleDiameter(settings.mopHandleDiameter); shadowMop.SetHandleDiameter(settings.mopHandleDiameter);
            CottonPhysics=mop.gameObject.AddComponent<MopCottonDynamics>();
            CottonPhysics.Initialize(mop,shadowMop,activity,transform,Resources.Load<MopFiberSettings>("Tools/FibrasTrapeador"),motion);
        }
        private Transform CloneShadow(Transform source,string label)
        {
            var root=new GameObject(label); root.transform.SetParent(transform,false);
            foreach(MeshFilter filter in source.GetComponentsInChildren<MeshFilter>(true))
            {
                MeshRenderer original=filter.GetComponent<MeshRenderer>(); if(original==null) continue;
                var part=new GameObject(filter.name); part.transform.SetParent(root.transform,false);
                part.transform.localPosition=source.InverseTransformPoint(filter.transform.position); part.transform.localRotation=Quaternion.Inverse(source.rotation)*filter.transform.rotation;
                part.transform.localScale=filter.transform.lossyScale;
                part.AddComponent<MeshFilter>().sharedMesh=filter.sharedMesh; part.AddComponent<MeshRenderer>().sharedMaterials=original.sharedMaterials;
            }
            SetRendering(root,ShadowCastingMode.ShadowsOnly,gameObject.layer); return root.transform;
        }
        private static void SetRendering(GameObject root,ShadowCastingMode mode,int layer)
        {
            foreach(Transform part in root.GetComponentsInChildren<Transform>(true)) part.gameObject.layer=layer;
            foreach(Renderer renderer in root.GetComponentsInChildren<Renderer>(true)) { renderer.shadowCastingMode=mode; renderer.receiveShadows=mode!=ShadowCastingMode.ShadowsOnly; }
        }
        private void LateUpdate()
        {
            if(mop==null || activity.IsPaused) return;
            bool visible=activity.CanUseTools && !activity.GameplayBlocked;

            ToolKind kind=tools.Selected!=null?tools.Selected.Kind:ToolKind.TrashBag;
            bool shadowVisible=visible && shadow.isActiveAndEnabled && shadow.Body.gameObject.activeInHierarchy;
            shadowMop.gameObject.SetActive(shadowVisible && kind==ToolKind.Mop); shadowBag.gameObject.SetActive(shadowVisible && kind==ToolKind.TrashBag); shadowSponge.gameObject.SetActive(shadowVisible && kind==ToolKind.Sponge);
            if(!visible) return;
            Transform body=shadow.Body.transform;
            if(kind==ToolKind.Mop)
            {
                firstPersonPose.Pose(mop,motion);
                Vector3 normal=Vector3.Slerp(Vector3.up,motion.SurfaceNormal,motion.ContactWeight).normalized;
                Vector3 forward=Vector3.ProjectOnPlane(camera.transform.forward,normal).normalized;
                if(forward.sqrMagnitude<.01f) forward=transform.forward;
                Vector3 contact=firstPersonPose.ContactHead;
                Vector3 shadowReady=body.TransformPoint(new Vector3(.26f,.008f,.65f));
                shadowReady=firstPersonPose.SurfacePoint(shadowReady,Vector3.up)+Vector3.up*.004f;
                Vector3 shadowHead=Vector3.Lerp(shadowReady,contact,motion.ContactWeight);
                float height=character.height;
                Vector3 shadowAnchor=body.position+transform.up*(height*.80f)+transform.right*.18f+transform.forward*.24f;
                shadowMop.Pose(shadowHead,normal,forward,shadowAnchor,settings.mopHandleLength,Vector3.Distance(shadowHead,shadowAnchor)*.88f);
                shadow.Body.HoldTool(shadowMop.UpperGrip,shadowMop.LowerGrip,true);
            }
            else
            {
                float crouch=Mathf.InverseLerp(1.8f,1.05f,character.height);
                Vector3 palm=body.TransformPoint(new Vector3(.25f,Mathf.Lerp(1.05f,.62f,crouch),.32f));
                Transform proxy=kind==ToolKind.TrashBag?shadowBag:shadowSponge;
                proxy.SetPositionAndRotation(kind==ToolKind.TrashBag?palm-transform.up*.22f:palm+transform.forward*.055f,transform.rotation);
                shadow.Body.HoldTool(palm,palm,false);
            }
        }
        private void OnDestroy()
        {
            if(openBag!=null) Destroy(openBag);
            if(mop!=null) Destroy(mop.gameObject);
            if(shadowMop!=null) Destroy(shadowMop.gameObject);
            if(shadowBag!=null) Destroy(shadowBag.gameObject);
            if(shadowSponge!=null) Destroy(shadowSponge.gameObject);
        }
    }
}
