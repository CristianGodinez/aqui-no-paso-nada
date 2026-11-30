using AquiNoPasoNada.Cleaning;
using AquiNoPasoNada.Interaction;
using AquiNoPasoNada.Player;
using TMPro;
using UnityEngine;

namespace AquiNoPasoNada.UI
{
    [DisallowMultipleComponent]
    public sealed class PrototypeHud : MonoBehaviour
    {
        [SerializeField] private TrashCounter counter;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private CursorCapture cursor;
        [SerializeField] private TMP_Text counterLabel;
        [SerializeField] private TMP_Text promptLabel;
        [SerializeField] private TMP_Text resultLabel;
        [SerializeField] private GameObject cursorReleasedPanel;

        public void Configure(TrashCounter trashCounter, PlayerInteractor playerInteractor, CursorCapture cursorCapture,
            TMP_Text countText, TMP_Text promptText, TMP_Text resultText, GameObject releasedPanel)
        {
            counter = trashCounter;
            interactor = playerInteractor;
            cursor = cursorCapture;
            counterLabel = countText;
            promptLabel = promptText;
            resultLabel = resultText;
            cursorReleasedPanel = releasedPanel;
        }

        private void OnEnable()
        {
            if (counter == null || interactor == null || cursor == null || counterLabel == null ||
                promptLabel == null || resultLabel == null || cursorReleasedPanel == null)
            {
                Debug.LogError("PrototypeHud tiene referencias sin configurar.", this);
                enabled = false;
                return;
            }

            counter.Changed += UpdateCounter;
            interactor.FocusChanged += UpdatePrompt;
            UpdateCounter(counter.Collected, counter.Total);
            UpdatePrompt(interactor.CurrentPrompt);
        }

        private void OnDisable()
        {
            if (counter != null)
                counter.Changed -= UpdateCounter;
            if (interactor != null)
                interactor.FocusChanged -= UpdatePrompt;
        }

        private void Update()
        {
            bool released = !cursor.IsCaptured;
            if (cursorReleasedPanel.activeSelf != released)
                cursorReleasedPanel.SetActive(released);
        }

        private void UpdateCounter(int collected, int total)
        {
            counterLabel.text = $"BASURA RECOGIDA  {collected} / {total}";
            resultLabel.text = total > 0 && collected == total ? "¡Aquí no pasó nada!\nBotella recogida. Prototipo completado." : string.Empty;
        }

        private void UpdatePrompt(string prompt)
        {
            promptLabel.text = prompt;
        }
    }
}
