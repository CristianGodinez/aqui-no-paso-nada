using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    [CreateAssetMenu(menuName="Aqui No Paso Nada/Respuesta de herramientas")]
    public sealed class ToolResponseSettings:ScriptableObject
    {
        [Min(.01f)] public float spongeFrequency=4.2f;
        public Vector3 spongeStroke=new Vector3(.025f,0f,.015f);
        [Min(.01f)] public float mopFrequency=1.15f;
        public Vector3 mopStroke=new Vector3(.035f,.003f,.08f);
        [Min(1f)] public float contactResponse=18f;
        [Min(1f)] public float returnResponse=14f;
        [Min(.01f)] public float equipDuration=.2f;
        [Min(.01f)] public float pickupDuration=.22f;
        [Min(0f)] public float contactSideOffset=.14f;
        [Min(0f)] public float spongeSideOffset=.045f;
        [Range(0f,1f)] public float pickupVolume=.5f;
        [Range(0f,1f)] public float impactVolume=.6f;
        [Min(0f)] public float impactMinimumSpeed=.6f;
        [Min(.01f)] public float impactCooldown=.22f;
        public AudioClip pickup;
        public AudioClip taskCompleted;
        public AudioClip furniturePlaced;
        public AudioClip furnitureImpact;
        public MopGripModel mopModel;
        [HideInInspector] public FirstPersonHands handModel;
        [Min(.5f)] public float mopHandleLength=1.8f;
        [HideInInspector] public Vector3 mopRestHead=new Vector3(.42f,-1.2f,1.05f);
        [Tooltip("Prefab visual con boca abierta, sin colliders ni sombras FPS.")]
        public GameObject openBagModel;
        [Tooltip("Centro de la boca: X/Y en pantalla normalizada; Z en metros desde la cámara.")]
        public Vector3 bagViewport=new Vector3(.98f,.26f,.70f);
        public Vector3 bagMouthNormal=new Vector3(-.78f,.52f,-.34f);
        [Tooltip("Reposo bajo: X/Y en pantalla normalizada; Z en metros desde la cámara.")]
        public Vector3 spongeViewport=new Vector3(.62f,.20f,.65f);
        public Vector3 mopIdleViewport=new Vector3(.74f,.24f,.95f);
        [Tooltip("Anclaje bajo la pantalla. X ajusta la entrada inferior; mantener Y negativo.")]
        public Vector3 mopOutsideViewport=new Vector3(.79f,-.04f,.50f);
        [Tooltip("Longitud FPS constante, independiente de la distancia de limpieza. La sombra conserva su longitud propia.")]
        [Min(.5f)] public float mopFirstPersonHandleLength=2.1f;
        [Min(.015f)] public float mopHandleDiameter=.036f;
        [Min(.05f)] public float mopIdleClearance=.18f;
        [Min(.01f)] public float mopIdleSurfaceMargin=.04f;
    }
}
