using System;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.Missions;
using UnityEngine;

namespace AquiNoPasoNada.Cleaning
{
    public enum StainSurface
    {
        Furniture,
        Floor
    }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshRenderer), typeof(MeshCollider))]
    public sealed partial class CleanableStain : MonoBehaviour, IHighlightObjective
    {
        [SerializeField] private string identifier;
        [SerializeField] private StainSurface surface;
        [SerializeField] private ToolKind requiredTool = ToolKind.Sponge;
        [SerializeField, Min(0.01f)] private float resistance = 1.3f;
        [SerializeField, Range(16, 256)] private int maskResolution = 128;
        [SerializeField] private int patternSeed = 1;
        [SerializeField, Range(0.95f, 1f)] private float completionThreshold = 0.985f;
        [SerializeField, HideInInspector] private float progress;
        [SerializeField, HideInInspector] private bool completed;
        private DirtMask mask;
        private Texture2D texture;
        private MeshRenderer stainRenderer;
        private MeshCollider stainCollider;
        private bool textureDirty;

        public event Action<CleanableStain> ProgressChanged;
        public event Action<CleanableStain> Completed;
        public string Identifier => identifier;
        public StainSurface Surface => surface;
        public ToolKind RequiredTool => requiredTool;
        public float Progress => progress;
        public bool IsCompleted => completed;
        public Texture2D RuntimeMask => texture;
        public HighlightKind HighlightKind=>HighlightKind.Stain;
        public bool HighlightPending=>!completed && isActiveAndEnabled;
        public Transform HighlightRoot=>transform;
        public Texture HighlightMask=>texture;

        public void Configure(string id, StainSurface surfaceType, ToolKind tool, float strength, int seed = 1)
        {
            identifier = id;
            surface = surfaceType;
            requiredTool = tool;
            resistance = Mathf.Max(0.01f, strength);
            patternSeed = seed;
        }

        private void OnEnable()
        {
            stainRenderer = GetComponent<MeshRenderer>();
            stainCollider = GetComponent<MeshCollider>();
            if (mask == null || (progress == 0f && mask.Progress > 0f))
                InitializeMask();
            stainRenderer.enabled = !completed;
            stainCollider.enabled = !completed;
        }

        private void InitializeMask()
        {
            stainRenderer = GetComponent<MeshRenderer>();
            stainCollider = GetComponent<MeshCollider>();
            ReleaseTexture();
            mask = new DirtMask(maskResolution, patternSeed);
            texture = new Texture2D(mask.Resolution, mask.Resolution, TextureFormat.RGBA32, false, true)
            {
                name = identifier + " máscara runtime",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            texture.SetPixels32(mask.Pixels);
            texture.Apply(false, false);
            var properties = new MaterialPropertyBlock();
            stainRenderer.GetPropertyBlock(properties);
            properties.SetTexture("_BaseMap", texture);
            stainRenderer.SetPropertyBlock(properties);
            progress = 0f;
            completed = false;
        }

        public bool TryClean(ToolDefinition tool, Vector2 uv, float deltaTime, float speedMultiplier = 1f, float radiusMultiplier = 1f)
        {
            if(gameplayGate!=null && !gameplayGate()) return false;
            if (!isActiveAndEnabled || completed || tool == null || tool.Kind != requiredTool ||
                requiredTool == ToolKind.TrashBag || deltaTime <= 0f || speedMultiplier <= 0f ||
                radiusMultiplier <= 0f || float.IsNaN(radiusMultiplier) || float.IsInfinity(radiusMultiplier))
                return false;
            if (mask == null)
                InitializeMask();
            Vector3 scale = transform.lossyScale;
            if (!mask.Brush(uv, new Vector2(scale.x, scale.y), tool.BrushRadius * radiusMultiplier,
                    deltaTime * tool.CleaningSpeed * speedMultiplier / Mathf.Max(0.01f, resistance)))
                return false;

            progress = mask.Progress;
            textureDirty = true;
            if (progress >= completionThreshold)
            {
                completed = true;
                progress = 1f;
                mask.Clear();
                stainRenderer.enabled = false;
                stainCollider.enabled = false;
            }
            ProgressChanged?.Invoke(this);
            if (completed)
                Completed?.Invoke(this);
            return true;
        }

        private void LateUpdate()
        {
            if (!textureDirty || texture == null)
                return;
            texture.SetPixels32(mask.Pixels);
            texture.Apply(false, false);
            textureDirty = false;
        }

        private void OnDestroy()
        {
            ReleaseTexture();
            mask = null;
        }

        private void ReleaseTexture()
        {
            if (texture == null)
                return;
            if (Application.isPlaying)
                Destroy(texture);
            else
                DestroyImmediate(texture);
            texture = null;
        }
    }
}
