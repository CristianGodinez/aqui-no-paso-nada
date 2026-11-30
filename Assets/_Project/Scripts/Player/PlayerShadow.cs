using UnityEngine;

namespace AquiNoPasoNada.Player
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerShadow : MonoBehaviour
    {
        [SerializeField] private PlayerShadowBody bodyPrefab;
        [SerializeField, Min(0.1f)] private float strideLength = 2.8f;
        [SerializeField, Min(0.1f)] private float motionSmoothness = 12f;
        private CharacterController character;
        private PlayerShadowBody body;
        private Vector3 previousPosition;
        private float standingHeight;
        private float phase;
        private float motion;
        private float airborne;
        private float previousHeight;
        private Vector2 direction;
        public PlayerShadowBody Body => body;

        private void Awake()
        {
            character = GetComponent<CharacterController>();
            standingHeight = character.height;
            if (bodyPrefab == null)
            {
                GameObject prefab = Resources.Load<GameObject>("Player/SombraJugador");
                if (prefab != null)
                    bodyPrefab = prefab.GetComponent<PlayerShadowBody>();
            }
            if (bodyPrefab == null || !bodyPrefab.HasValidReferences)
            {
                Debug.LogError("PlayerShadow requiere el prefab Resources/Player/SombraJugador con sus referencias completas.", this);
                enabled = false;
                return;
            }
            body = Instantiate(bodyPrefab, transform, false);
            body.name = "Sombra del jugador";
            foreach (Transform part in body.GetComponentsInChildren<Transform>(true))
                part.gameObject.layer = gameObject.layer;
            UpdatePose(0f);
        }

        private void OnEnable()
        {
            previousPosition = transform.position;
            previousHeight=transform.position.y; airborne=0f;
            motion = 0f;
            if (body != null)
                body.gameObject.SetActive(true);
        }

        private void LateUpdate()
        {
            if(Time.timeScale==0f) return;
            Vector3 delta = transform.position - previousPosition;
            previousPosition = transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;
            bool walking = character.enabled && character.isGrounded && distance < 1f;
            float speed = walking ? distance / Mathf.Max(Time.deltaTime, 0.0001f) : 0f;
            float target = Mathf.Clamp(speed / 4.2f,0f,1.5f);
            motion = Mathf.Lerp(motion, target, 1f - Mathf.Exp(-motionSmoothness * Time.deltaTime));
            bool inAir=character.enabled && !character.isGrounded && Mathf.Abs(transform.position.y-previousHeight)>.0001f;
            previousHeight=transform.position.y;
            airborne=Mathf.Lerp(airborne,inAir?1f:0f,1f-Mathf.Exp(-motionSmoothness*Time.deltaTime));
            Vector3 local=transform.InverseTransformDirection(delta);
            Vector2 travel=distance>.001f?new Vector2(local.x,local.z).normalized:direction;
            direction=Vector2.Lerp(direction,travel,1f-Mathf.Exp(-motionSmoothness*Time.deltaTime));
            if (walking && distance > 0.001f)
                phase = Mathf.Repeat(phase + distance / strideLength * Mathf.PI * 2f, Mathf.PI * 2f);
            UpdatePose(motion);
        }

        private void UpdatePose(float movement)
        {
            if (body == null)
                return;
            body.transform.localPosition = character.center - Vector3.up * (character.height * 0.5f);
            body.transform.localRotation = Quaternion.identity;
            body.transform.localScale = Vector3.one * (standingHeight / 1.8f);
            body.Pose(character.height * 1.8f / standingHeight, phase, movement,airborne,direction);
        }

        private void OnDisable()
        {
            if (body != null)
                body.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (body != null)
                Destroy(body.gameObject);
        }
    }
}
