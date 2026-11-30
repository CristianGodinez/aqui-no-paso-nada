using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    public sealed class QuintaChairLayoutSettings : ScriptableObject
    {
        public Vector3 chairScale = Vector3.one * 1.4f;
        [Min(1)] public int chairsPerStack = 5;
        public Vector3[] stackPositions = { new Vector3(-10.25f, 0f, -2.65f), new Vector3(-10.25f, 0f, -1.3f),
            new Vector3(-10.25f, 0f, 2.35f), new Vector3(-8.95f, 0f, 3.6f) };
        public float stackYaw = 90f;
        public Vector3 stackStep = new Vector3(0f, .11f, -.012f);
        public Vector3 placementPadding = Vector3.one * .06f;
        [Range(.1f, 1.2f)] public float heldScale = .82f;
        public Vector3 heldPosition = new Vector3(.55f, -.95f, 1.15f);
        public Vector3 heldRotation = new Vector3(8f, 180f, -14f);
        public int TotalChairs => 4 + stackPositions.Length * chairsPerStack;
    }
}
