using UnityEngine;

namespace AquiNoPasoNada.Missions
{
    [CreateAssetMenu(menuName="Aqui No Paso Nada/Resaltado de objetivos")]
    public sealed class ObjectiveHighlightSettings : ScriptableObject
    {
        [SerializeField, Min(.1f)] private float duration=3f;
        [SerializeField, Min(.1f)] private float cooldown=8f;
        [SerializeField, Min(1f)] private float distance=60f;
        [SerializeField, Range(.1f,4f)] private float pulseFrequency=1.4f;
        [SerializeField, Range(1,5)] private int fewRemainingThreshold=2;
        [SerializeField] private Material overlayMaterial;
        [SerializeField] private Color trashColor=new Color(1f,.82f,.08f);
        [SerializeField] private Color stainColor=new Color(.05f,.92f,1f);
        [SerializeField] private Color furnitureColor=new Color(1f,.37f,.05f);
        [SerializeField] private Color extraColor=new Color(1f,.12f,.78f);
        public float Duration=>duration;
        public float Cooldown=>Mathf.Max(duration,cooldown);
        public float Distance=>distance;
        public float PulseFrequency=>pulseFrequency;
        public int FewRemainingThreshold=>fewRemainingThreshold;
        public Material OverlayMaterial=>overlayMaterial;
        public Color ColorFor(HighlightKind kind)=>kind switch {HighlightKind.Trash=>trashColor,HighlightKind.Stain=>stainColor,HighlightKind.Furniture=>furnitureColor,_=>extraColor};
    }
}
