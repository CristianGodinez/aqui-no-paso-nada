using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    [CreateAssetMenu(menuName = "Aqui No Paso Nada/Herramienta")]
    public sealed class ToolDefinition : ScriptableObject
    {
        [SerializeField] private ToolKind kind;
        [SerializeField] private string displayName;
        [SerializeField, Min(0.01f)] private float cleaningSpeed = 1f;
        [SerializeField, Min(0.01f)] private float brushRadius = 0.2f;
        [SerializeField] private AudioClip cleaningLoop;
        [SerializeField] private AudioClip completionSound;

        public ToolKind Kind => kind;
        public string DisplayName => displayName;
        public float CleaningSpeed => cleaningSpeed;
        public float BrushRadius => brushRadius;
        public AudioClip CleaningLoop => cleaningLoop;
        public AudioClip CompletionSound => completionSound;

        public void Configure(ToolKind toolKind, string label, float speed, float radius,
            AudioClip loop = null, AudioClip completion = null)
        {
            kind = toolKind;
            displayName = label;
            cleaningSpeed = Mathf.Max(0.01f, speed);
            brushRadius = Mathf.Max(0.01f, radius);
            cleaningLoop = loop;
            completionSound = completion;
        }
    }
}
