using System;

namespace AquiNoPasoNada.Missions
{
    public sealed class HighlightPulse
    {
        private float duration;
        private float cooldown;
        private double started=double.NegativeInfinity;
        private bool cancelled;
        public HighlightPulse(float seconds,float reuseSeconds) { Reconfigure(seconds,reuseSeconds); }
        public void Reconfigure(float seconds,float reuseSeconds) { duration=Math.Max(.1f,seconds); cooldown=Math.Max(duration,reuseSeconds); }
        public bool IsActive(double now)=>!cancelled && now<started+duration;
        public float CooldownRemaining(double now)=>(float)Math.Max(0d,started+cooldown-now);
        public bool TryStart(double now)
        {
            if(CooldownRemaining(now)>0f) return false;
            started=now; cancelled=false; return true;
        }
        public void Cancel()=>cancelled=true;
    }
}
