using AquiNoPasoNada.Saving;
using UnityEngine;

namespace AquiNoPasoNada.Player
{
    public sealed partial class FirstPersonController
    {
        public PlayerCheckpoint CaptureCheckpoint(int tool,string carriedId)
        {
            return new PlayerCheckpoint{position=transform.position,rotation=transform.rotation,pitch=Mathf.DeltaAngle(0f,cameraPivot.localEulerAngles.x),
                height=character.height,cameraRotation=cameraPivot.localRotation,crouching=IsCrouching,tool=tool,carriedId=carriedId};
        }
        public void RestoreCheckpoint(PlayerCheckpoint data)
        {
            bool wasEnabled=character.enabled; character.enabled=false;
            transform.SetPositionAndRotation(data.position,data.rotation);
            stance??=new CharacterStance(character); stance.RestoreHeight(data.height);
            pitch=Mathf.Clamp(data.pitch,-pitchLimit,pitchLimit); horizontalVelocity=Vector3.zero; verticalVelocity=0f; cameraMotionOffset=Vector3.zero; bobPhase=0f;
            cameraPivot.localPosition=restingCameraPosition+Vector3.up*stance.CameraHeightOffset; cameraPivot.localRotation=data.cameraRotation;
            character.enabled=wasEnabled; Physics.SyncTransforms();
        }
    }
}
