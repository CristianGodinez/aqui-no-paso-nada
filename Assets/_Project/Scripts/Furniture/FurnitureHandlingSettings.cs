using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    [CreateAssetMenu(menuName="Aqui No Paso Nada/Transporte y física de muebles")]
    public sealed class FurnitureHandlingSettings : ScriptableObject
    {
        [SerializeField] private Material destinationMaterial;
        [SerializeField,Min(.1f)] private float placementDistance=3f;
        [SerializeField,Min(0f)] private float aimPadding=.25f;
        [SerializeField,Range(0f,.3f)] private float aimScreenMargin=.18f;
        [SerializeField] private Color validDestinationColor=new Color(.1f,1f,.4f,.48f);
        [SerializeField] private Color invalidDestinationColor=new Color(1f,.12f,.06f,.5f);
        [SerializeField] private Color guidanceColor=new Color(.08f,.78f,1f,1f);
        [SerializeField] private Material guidanceMaterial;
        [SerializeField,Range(.025f,.15f)] private float guidanceWidth=.065f;
        [SerializeField,Min(.1f)] private float mass=4f;
        [SerializeField,Min(.5f)] private float dropDistance=1.1f;
        [SerializeField,Min(.2f)] private float dropHeight=.65f;
        [SerializeField,Min(0f)] private float dropLift=.35f;
        [SerializeField,Min(.01f)] private float clearance=.05f;
        [SerializeField,Min(0f)] private float forwardSpeed=.35f;
        [SerializeField,Min(0f)] private float angularSpeed=.4f;
        [SerializeField,Min(0f)] private float linearDamping=.25f;
        [SerializeField,Min(0f)] private float angularDamping=1.5f;
        [SerializeField,Min(1f)] private float recoveryDepth=4f;
        public Material DestinationMaterial=>destinationMaterial;
        public float PlacementDistance=>placementDistance;
        public float AimPadding=>aimPadding;
        public float AimScreenMargin=>aimScreenMargin;
        public Color ValidDestinationColor=>validDestinationColor;
        public Color InvalidDestinationColor=>invalidDestinationColor;
        public Color GuidanceColor=>guidanceColor;
        public Material GuidanceMaterial=>guidanceMaterial;
        public float GuidanceWidth=>guidanceWidth;
        public float Mass=>mass;
        public float DropDistance=>dropDistance;
        public float DropHeight=>dropHeight;
        public float DropLift=>dropLift;
        public float Clearance=>clearance;
        public float ForwardSpeed=>forwardSpeed;
        public float AngularSpeed=>angularSpeed;
        public float LinearDamping=>linearDamping;
        public float AngularDamping=>angularDamping;
        public float RecoveryDepth=>recoveryDepth;
    }
}
