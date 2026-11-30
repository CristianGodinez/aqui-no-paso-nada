using UnityEngine;

namespace AquiNoPasoNada.Player
{
    internal sealed class CharacterStance
    {
        private readonly CharacterController character;
        private readonly float standingHeight;
        private readonly Vector3 standingCenter;
        private readonly float standingStepOffset;
        private readonly Collider[] obstructions = new Collider[24];
        public bool IsCrouching => character.height < standingHeight - 0.01f;
        public float CameraHeightOffset => character.height - standingHeight;
        public void RestoreHeight(float value)
        {
            float height=Mathf.Clamp(value,character.radius*2f,standingHeight);
            character.height=height; character.center=standingCenter+Vector3.up*((height-standingHeight)*.5f);
            character.stepOffset=Mathf.Min(standingStepOffset,Mathf.Max(0f,height-.01f));
        }

        public CharacterStance(CharacterController controller)
        {
            character = controller;
            standingHeight = controller.height;
            standingCenter = controller.center;
            standingStepOffset = controller.stepOffset;
        }

        public void Update(bool crouchHeld, float crouchedHeight, float smoothness, LayerMask mask, float deltaTime)
        {
            float minimum = character.radius * 2f;
            float target = crouchHeld ? Mathf.Clamp(crouchedHeight, minimum, standingHeight) : standingHeight;
            if (target > character.height && !CanStand(mask))
                target = character.height;
            float height = Mathf.Lerp(character.height, target, 1f - Mathf.Exp(-smoothness * deltaTime));
            if (Mathf.Abs(height - target) < 0.001f)
                height = target;
            if (Mathf.Approximately(character.height, height))
                return;
            character.height = height;
            character.center = standingCenter + Vector3.up * ((height - standingHeight) * 0.5f);
            character.stepOffset = Mathf.Min(standingStepOffset, Mathf.Max(0f, height - 0.01f));
        }

        private bool CanStand(LayerMask mask)
        {
            Transform player = character.transform;
            float verticalScale = Mathf.Abs(player.lossyScale.y);
            float radialScale = Mathf.Max(Mathf.Abs(player.lossyScale.x), Mathf.Abs(player.lossyScale.z));
            float radius = character.radius * radialScale;
            float inset = Mathf.Min(character.skinWidth * radialScale, radius * 0.2f);
            Vector3 center = player.TransformPoint(standingCenter);
            float segment = Mathf.Max(0f, standingHeight * verticalScale * 0.5f - radius);
            int count = Physics.OverlapCapsuleNonAlloc(center - player.up * segment, center + player.up * segment,
                Mathf.Max(0.01f, radius - inset), obstructions, mask, QueryTriggerInteraction.Ignore);
            if (count == obstructions.Length)
                return false;
            for (int index = 0; index < count; index++)
                if (!obstructions[index].transform.IsChildOf(player) &&
                    !Physics.GetIgnoreLayerCollision(player.gameObject.layer, obstructions[index].gameObject.layer))
                    return false;
            return true;
        }
    }
}
