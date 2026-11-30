using AquiNoPasoNada.Tools;
using UnityEngine;

namespace AquiNoPasoNada.Campaign
{
    [CreateAssetMenu(menuName = "Aqui No Paso Nada/Mejora de herramienta")]
    public sealed class UpgradeDefinition : ScriptableObject
    {
        [SerializeField] private string identifier;
        [SerializeField] private string title;
        [SerializeField] private ToolKind tool;
        [SerializeField, Min(0)] private int price;
        [SerializeField, Min(1f)] private float speedMultiplier = 1.25f;
        [SerializeField, Min(1f)] private float radiusMultiplier = 1f;
        [SerializeField] private string prerequisite;
        [SerializeField] private UpgradeBranch branch;
        [SerializeField,Range(1,3)] private int level=1;
        [SerializeField] private string previousUpgrade;
        [SerializeField,TextArea] private string description;
        [SerializeField] private UpgradeEffects effects=new UpgradeEffects();
        public string Identifier => identifier;
        public string Title => title;
        public ToolKind Tool => tool;
        public int Price => price;
        public float SpeedMultiplier => speedMultiplier;
        public float RadiusMultiplier => radiusMultiplier;
        public string Prerequisite => prerequisite;
        public UpgradeBranch Branch=>branch;
        public int Level=>Mathf.Clamp(level,1,3);
        public string PreviousUpgrade=>previousUpgrade;
        public string Description=>description;
        public float PickupRange=>effects.pickupRange;
        public int PickupCount=>Mathf.Clamp(effects.pickupCount,1,3);
        public float ChainRadius=>Mathf.Max(0f,effects.chainRadius);
        public float PlacementRange=>effects.placementRange;
        public float AimScreenMargin=>effects.aimScreenMargin;
        public float CarrySpeed=>effects.carrySpeed;
        public float HighlightDuration=>effects.highlightDuration;
        public float HighlightCooldown=>Mathf.Max(effects.highlightDuration,effects.highlightCooldown);
        public float HighlightDistance=>effects.highlightDistance;
        public void ConfigureTier(UpgradeBranch category,int tier,string previous,UpgradeEffects values,string summary)
        {
            branch=category; level=Mathf.Clamp(tier,1,3); previousUpgrade=previous; effects=values??new UpgradeEffects(); description=summary;
        }
        public void Configure(string id, string name, ToolKind kind, int cost, string required,
            float cleaningSpeed = 1.25f, float cleaningRadius = 1f)
        {
            identifier = id; title = name; tool = kind; price = cost; prerequisite = required;
            branch=kind==ToolKind.Sponge?UpgradeBranch.Sponge:kind==ToolKind.Mop?UpgradeBranch.Mop:UpgradeBranch.Bag; level=1;
            speedMultiplier = Mathf.Max(1f, cleaningSpeed);
            radiusMultiplier = Mathf.Max(1f, cleaningRadius);
        }
    }
}
