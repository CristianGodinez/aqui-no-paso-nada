using System;
using AquiNoPasoNada.Player;
using UnityEngine;

namespace AquiNoPasoNada.Tools
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PrototypeInput), typeof(CursorCapture))]
    public sealed class ToolInventory : MonoBehaviour
    {
        [SerializeField] private ToolDefinition[] definitions = Array.Empty<ToolDefinition>();
        [SerializeField] private GameObject[] toolViews = Array.Empty<GameObject>();
        [SerializeField, Min(0.01f)] private float cleaningSpeedMultiplier = 1f;
        [SerializeField, HideInInspector] private int selectedIndex;
        private PrototypeInput input;
        private IPlayerControlState controls;
        private bool presentationVisible = true;
        private Func<ToolKind, float> upgradeProvider;
        private Func<ToolKind, float> radiusProvider;
        private Func<ToolKind, string> upgradedNameProvider;

        public event Action<ToolDefinition> SelectionChanged;
        public event Action<ToolDefinition> PresentationChanged;
        public ToolDefinition Selected => selectedIndex >= 0 && selectedIndex < definitions.Length ? definitions[selectedIndex] : null;
        public float CleaningSpeedMultiplier => cleaningSpeedMultiplier * (Selected != null && upgradeProvider != null ? upgradeProvider(Selected.Kind) : 1f);
        public float CleaningRadiusMultiplier => Selected != null && radiusProvider != null ? radiusProvider(Selected.Kind) : 1f;
        public string SelectedDisplayName => Selected != null ? upgradedNameProvider?.Invoke(Selected.Kind) ?? Selected.DisplayName : "NINGUNA";

        public Transform ViewFor(ToolKind kind)
        {
            for(int index=0;index<definitions.Length && index<toolViews.Length;index++)
                if(definitions[index]!=null && definitions[index].Kind==kind) return toolViews[index]!=null?toolViews[index].transform:null;
            return null;
        }

        public void SetUpgradeProvider(Func<ToolKind, float> provider, Func<ToolKind, float> radius = null, Func<ToolKind, string> name = null)
        {
            upgradeProvider = provider;
            radiusProvider = radius;
            upgradedNameProvider = name;
            PresentationChanged?.Invoke(Selected);
        }

        public void SetControlState(IPlayerControlState controlState)
        {
            controls = controlState ?? GetComponent<CursorCapture>();
        }

        public void SetPresentationVisible(bool visible)
        {
            presentationVisible = visible;
            UpdateViews();
        }

        public void Configure(ToolDefinition[] tools, GameObject[] views, IPlayerControlState controlState = null)
        {
            definitions = tools ?? Array.Empty<ToolDefinition>();
            toolViews = views ?? Array.Empty<GameObject>();
            controls = controlState ?? GetComponent<CursorCapture>();
            selectedIndex = 0;
            UpdateViews();
        }

        private void OnEnable()
        {
            input = GetComponent<PrototypeInput>();
            controls = GetComponent<CursorCapture>();
            selectedIndex = Mathf.Clamp(selectedIndex, 0, Mathf.Max(0, definitions.Length - 1));
            UpdateViews();
        }

        private void Update()
        {
            if (!controls.IsCaptured)
                return;
            if (input.SelectBagPressed)
                Select(ToolKind.TrashBag);
            else if (input.SelectSpongePressed)
                Select(ToolKind.Sponge);
            else if (input.SelectMopPressed)
                Select(ToolKind.Mop);
        }

        public bool Select(ToolKind kind)
        {
            for (int index = 0; index < definitions.Length; index++)
            {
                if (definitions[index] == null || definitions[index].Kind != kind)
                    continue;
                if (selectedIndex != index)
                {
                    selectedIndex = index;
                    UpdateViews();
                    SelectionChanged?.Invoke(Selected);
                }
                return true;
            }
            return false;
        }

        private void UpdateViews()
        {
            for (int index = 0; index < toolViews.Length; index++)
                if (toolViews[index] != null)
                {
                    foreach(Renderer renderer in toolViews[index].GetComponentsInChildren<Renderer>(true)) renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                    toolViews[index].SetActive(presentationVisible && index == selectedIndex);
                }
        }
    }
}
