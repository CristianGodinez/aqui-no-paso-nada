using AquiNoPasoNada.Player;
using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    [DefaultExecutionOrder(950)]
    public sealed class MopCottonDynamics:MonoBehaviour
    {
        private MopFiberSettings settings;
        private PlayerActivityState activity;
        private ToolViewMotion motion;
        private FiberState firstPerson,shadow;
        private float accumulator;
        private bool reset=true,paused;
        public MopFiberSolver Simulation=>firstPerson?.Solver;
        public MopFiberSolver ShadowSimulation=>shadow?.Solver;
        public bool IsCarriedResponse { get; private set; }
        public void Initialize(MopGripModel model,MopGripModel shadowModel,PlayerActivityState controls,Transform owner,MopFiberSettings configuration,ToolViewMotion response)
        {
            settings=configuration; activity=controls; motion=response;
            if(model.FiberMesh==null || shadowModel.FiberMesh==null || settings==null) { Debug.LogWarning("Falta preparar el algodón físico del trapeador.",this); enabled=false; return; }
            firstPerson=new FiberState(model,owner,settings); shadow=new FiberState(shadowModel,owner,settings);
        }
        private void OnEnable() { reset=true; }
        private void LateUpdate()
        {
            if(firstPerson==null) return;
            if(Time.deltaTime<=0f || activity.IsPaused || !activity.CanUseTools || activity.GameplayBlocked) { paused=true; return; }
            if(paused) { firstPerson.Solver.StopVelocity(); shadow.Solver.StopVelocity(); accumulator=0f; paused=false; }
            IsCarriedResponse=!motion.HasContact;
            firstPerson.Prepare(reset,settings,IsCarriedResponse); shadow.Prepare(reset,settings,IsCarriedResponse); reset=false;
            accumulator=Mathf.Min(accumulator+Time.deltaTime,settings.fixedStep*settings.maximumSteps);
            int steps=0;
            while(accumulator>=settings.fixedStep && steps<settings.maximumSteps)
            {
                firstPerson.Step(settings.fixedStep,IsCarriedResponse); shadow.Step(settings.fixedStep,IsCarriedResponse); accumulator-=settings.fixedStep; steps++;
            }
            firstPerson.Render(); shadow.Render();
        }
        private void OnDestroy() { firstPerson?.Dispose(); shadow?.Dispose(); }
        private sealed class FiberState
        {
            private readonly MopGripModel model;
            private readonly MopFiberWorld world;
            private readonly MopFiberMesh mesh;
            private readonly Mesh original;
            private Vector3 last;
            private Matrix4x4 lastFrame;
            public MopFiberSolver Solver { get; }
            internal FiberState(MopGripModel source,Transform owner,MopFiberSettings settings)
            {
                model=source; world=new MopFiberWorld(owner); Solver=new MopFiberSolver(settings,world); mesh=new MopFiberMesh(Solver,settings);
                original=model.FiberMesh.sharedMesh; model.FiberMesh.sharedMesh=mesh.Mesh;
            }
            internal void Prepare(bool reset,MopFiberSettings settings,bool carried)
            {
                Vector3 position=model.Cotton.position; Matrix4x4 frame=model.Cotton.localToWorldMatrix; bool ground=world.Refresh(position,settings.length*model.Cotton.lossyScale.x);
                if(reset || Vector3.Distance(position,last)>settings.resetDistance) Solver.Reset(frame,ground);
                else if(carried) Solver.Carry(frame*lastFrame.inverse,settings.carriedMotionFollow);
                last=position; lastFrame=frame;
            }
            internal void Step(float dt,bool carried)=>Solver.Step(dt,model.Cotton.localToWorldMatrix,carried);
            internal void Render()=>mesh.Update(Solver,model.Cotton.worldToLocalMatrix);
            internal void Dispose()
            {
                if(model!=null && model.FiberMesh!=null) model.FiberMesh.sharedMesh=original;
                Object.Destroy(mesh.Mesh);
            }
        }
    }
}
