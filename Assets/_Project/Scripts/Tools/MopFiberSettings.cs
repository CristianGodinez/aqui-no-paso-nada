using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    [CreateAssetMenu(menuName="Aqui No Paso Nada/Algodón físico del trapeador")]
    public sealed class MopFiberSettings:ScriptableObject
    {
        [Range(16,64)] public int strands=48;
        [Range(6,14)] public int nodes=9;
        [Min(.1f)] public float length=.32f;
        [Min(.003f)] public float radius=.01f;
        [Min(0f)] public float gravity=9.81f;
        [Min(0f)] public float damping=2.2f;
        [Range(0f,1f)] public float friction=.65f;
        [Range(0f,1f)] public float bending=.7f;
        [Range(3,12)] public int iterations=6;
        [Min(.001f)] public float fixedStep=1f/90f;
        [Range(1,6)] public int maximumSteps=4;
        [Min(.1f)] public float resetDistance=.65f;
        [Min(.1f)] public float maximumSpeed=3f;
        [Header("Algodón mojado fuera de la limpieza")]
        [Range(0f,1f)] public float carriedMotionFollow=.9f;
        [Min(0f)] public float carriedDamping=14f;
        [Min(.1f)] public float carriedMaximumSpeed=.65f;
    }
}
