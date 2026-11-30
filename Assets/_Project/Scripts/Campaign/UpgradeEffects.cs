using System;

namespace AquiNoPasoNada.Campaign
{
    public enum UpgradeBranch { Sponge,Mop,Bag,Gloves,Detector }
    [Serializable]
    public sealed class UpgradeEffects
    {
        public float pickupRange=2.5f;
        public int pickupCount=1;
        public float chainRadius=.8f;
        public float placementRange=3f;
        public float aimScreenMargin=.12f;
        public float carrySpeed=1f;
        public float highlightDuration=3f;
        public float highlightCooldown=8f;
        public float highlightDistance=60f;
    }
}
