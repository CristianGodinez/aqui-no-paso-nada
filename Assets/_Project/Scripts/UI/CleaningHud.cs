using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Player;
using AquiNoPasoNada.Tools;
using TMPro;
using UnityEngine;

namespace AquiNoPasoNada.UI
{
    [DisallowMultipleComponent]
    public sealed class CleaningHud : MonoBehaviour
    {
        [SerializeField] private TrashCounter trash;
        [SerializeField] private StainCounter stains;
        [SerializeField] private ToolInventory tools;
        [SerializeField] private ToolCleaningController cleaning;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private CursorCapture cursor;
        [SerializeField] private TMP_Text trashLabel;
        [SerializeField] private TMP_Text stainLabel;
        [SerializeField] private TMP_Text toolLabel;
        [SerializeField] private TMP_Text promptLabel;
        [SerializeField] private TMP_Text progressLabel;
        [SerializeField] private TMP_Text resultLabel;
        [SerializeField] private RectTransform progressFill;
        [SerializeField] private GameObject progressPanel;
        [SerializeField] private GameObject releasedPanel;
        [SerializeField] private TMP_Text crosshair;
        [SerializeField] private Color readyColor = new Color(0.25f, 1f, 0.65f);
        [SerializeField] private Color attentionColor = new Color(1f, 0.75f, 0.25f);
        private CleanableStain watched;
        private string contextOverride = string.Empty;
        private bool showPrototypeResult = true;
        private bool showCursorHint = true;
        private bool compact;
        internal TMP_Text TrashText=>trashLabel;
        internal TMP_Text StainText=>stainLabel;
        internal TMP_Text ToolText=>toolLabel;
        internal TMP_Text PromptText=>promptLabel;
        internal TMP_Text ProgressText=>progressLabel;
        internal GameObject ProgressPanel=>progressPanel;
        internal RectTransform ProgressFill=>progressFill;
        internal void EnableCompact() { compact=true; UpdateTool(tools.Selected); RefreshPrompt(); UpdateProgress(watched); }

        public void SetContextOverride(string text)
        {
            contextOverride = text ?? string.Empty;
            RefreshPrompt();
        }

        public void SetPrototypeResultVisible(bool visible)
        {
            showPrototypeResult = visible;
            UpdateResult();
        }

        public void SetCursorHintVisible(bool visible)
        {
            showCursorHint = visible;
            if (!visible && releasedPanel != null) releasedPanel.SetActive(false);
        }

        public void Configure(TrashCounter trashCounter, StainCounter stainCounter, ToolInventory inventory,
            ToolCleaningController controller, PlayerInteractor playerInteractor, CursorCapture cursorCapture,
            TMP_Text trashText, TMP_Text stainText, TMP_Text toolText, TMP_Text promptText, TMP_Text progressText,
            TMP_Text resultText, RectTransform fill, GameObject barPanel, GameObject cursorPanel, TMP_Text aimingLabel = null)
        {
            trash = trashCounter;
            stains = stainCounter;
            tools = inventory;
            cleaning = controller;
            interactor = playerInteractor;
            cursor = cursorCapture;
            trashLabel = trashText;
            stainLabel = stainText;
            toolLabel = toolText;
            promptLabel = promptText;
            progressLabel = progressText;
            resultLabel = resultText;
            progressFill = fill;
            progressPanel = barPanel;
            releasedPanel = cursorPanel;
            crosshair = aimingLabel;
        }

        private void OnEnable()
        {
            if (crosshair == null)
            {
                foreach (TMP_Text label in GetComponentsInChildren<TMP_Text>(true))
                    if (label.name == "Mira")
                    {
                        crosshair = label;
                        break;
                    }
            }
            if (crosshair != null)
                crosshair.alignment = TextAlignmentOptions.MidlineGeoAligned;
            if (trash == null || stains == null || tools == null || cleaning == null || interactor == null || cursor == null ||
                trashLabel == null || stainLabel == null || toolLabel == null || promptLabel == null || progressLabel == null ||
                resultLabel == null || progressFill == null || progressPanel == null || releasedPanel == null)
            {
                Debug.LogError("CleaningHud tiene referencias sin asignar.", this);
                enabled = false;
                return;
            }
            trash.Changed += UpdateTrash;
            stains.Changed += UpdateStains;
            tools.SelectionChanged += UpdateTool;
            tools.PresentationChanged += UpdateTool;
            interactor.FocusChanged += UpdateInteraction;
            cleaning.FocusChanged += UpdateFocus;
            UpdateTrash(trash.Collected, trash.Total);
            UpdateStains(stains.Cleaned, stains.Total);
            UpdateTool(tools.Selected);
            UpdateFocus();
        }

        private void OnDisable()
        {
            if (trash != null) trash.Changed -= UpdateTrash;
            if (stains != null) stains.Changed -= UpdateStains;
            if (tools != null) tools.SelectionChanged -= UpdateTool;
            if (tools != null) tools.PresentationChanged -= UpdateTool;
            if (interactor != null) interactor.FocusChanged -= UpdateInteraction;
            if (cleaning != null) cleaning.FocusChanged -= UpdateFocus;
            if (watched != null) watched.ProgressChanged -= UpdateProgress;
            watched = null;
        }

        private void Update()
        {
            if(compact) progressPanel.SetActive(cleaning.IsCleaning && watched!=null && !watched.IsCompleted);
            bool released = showCursorHint && !cursor.IsCaptured;
            if (releasedPanel.activeSelf != released)
                releasedPanel.SetActive(released);
        }

        private void UpdateTrash(int collected, int total)
        {
            trashLabel.text = $"BASURA RECOGIDA  {collected} / {total}";
            UpdateResult();
        }

        private void UpdateStains(int cleaned, int total)
        {
            stainLabel.text = $"MANCHAS LIMPIAS  {cleaned} / {total}";
            UpdateResult();
        }

        private void UpdateResult()
        {
            resultLabel.text = showPrototypeResult && stains.Total > 0 && stains.Cleaned == stains.Total && trash.Collected == trash.Total ?
                "¡Aquí no pasó nada!\nHabitación de prueba limpia." : string.Empty;
        }

        private void UpdateTool(ToolDefinition selected)
        {
            toolLabel.text = compact?tools.SelectedDisplayName:"HERRAMIENTA: " + tools.SelectedDisplayName.ToUpperInvariant();
        }

        private void UpdateInteraction(string prompt)
        {
            RefreshPrompt();
        }

        private void UpdateFocus()
        {
            if (watched != null)
                watched.ProgressChanged -= UpdateProgress;
            watched = cleaning.FocusedStain;
            if (watched != null)
                watched.ProgressChanged += UpdateProgress;
            UpdateProgress(watched);
            RefreshPrompt();
        }

        private void RefreshPrompt()
        {
            promptLabel.text = string.IsNullOrEmpty(cleaning.Context) ? interactor.CurrentPrompt : cleaning.Context;
            if (!string.IsNullOrEmpty(contextOverride))
                promptLabel.text = contextOverride;
            if(compact) promptLabel.text=CompactPrompt(promptLabel.text);
            if (crosshair == null)
                return;
            bool ready = cleaning.FocusedStain != null ? cleaning.CanCleanFocusedStain :
                string.IsNullOrEmpty(cleaning.Context) && interactor.HasTarget;
            crosshair.color = string.IsNullOrEmpty(promptLabel.text) ? Color.white : ready ? readyColor : attentionColor;
        }

        private void UpdateProgress(CleanableStain stain)
        {
            bool visible = stain != null && !stain.IsCompleted;
            progressPanel.SetActive(visible && (!compact || cleaning.IsCleaning));
            float progress = stain != null ? stain.Progress : 0f;
            progressFill.anchorMax = new Vector2(progress, 1f);
            progressLabel.text = compact?$"{Mathf.FloorToInt(progress*100f)} %":$"LIMPIEZA DE MANCHA  {Mathf.FloorToInt(progress * 100f)} %";
        }
        private static string CompactPrompt(string text)
        {
            if(string.IsNullOrEmpty(text)) return string.Empty;
            if(text.Contains("[E] Colocar")) return "[E] Colocar";
            if(text.Contains("Destino ocupado")) return "Destino ocupado · [E] Soltar";
            if(text.Contains("Acércate por el rastro")) return "Rodea el obstáculo · [E] Soltar";
            if(text.Contains("Sigue el rastro azul")) return "Sigue el rastro azul · [E] Soltar";
            if(text.Contains("Mira hacia la silueta")) return "Mira hacia la silueta · [E] Soltar";
            if(text.Contains("Destino bloqueado")) return "Destino bloqueado · [E] Soltar";
            if(text.Contains("[E] Soltar")) return "Acerca la mira al destino · [E] Soltar";
            if(text.Contains("[E] Reintentar")) return "Busca espacio libre · [E] Reintentar";
            if(text.Contains("[E] Recoger")) return "[E] Recoger";
            if(text.Contains("Mantén clic")) return "Mantén clic para limpiar";
            if(text.Contains("Zona limpia")) return "Mueve la mira a la suciedad";
            if(text.Contains("ESPONJA")) return "[2] Esponja para esta superficie";
            if(text.Contains("TRAPEADOR")) return "[3] Trapeador para el piso";
            if(text.Contains("BOLSA")) return "[1] Bolsa para recoger";
            return text;
        }
    }
}
