using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    [Serializable]
    public sealed class MissionHudView
    {
        public TMP_Text Title;
        public TMP_Text OverallProgress;
        public TMP_Text FurnitureCount;
        public TMP_Text ObjectivesText;
        public TMP_Text ResultsText;
        public TMP_Text NotificationText;
        public TMP_Text TutorialText;
        public TMP_Text DestinationText;
        public GameObject ObjectivesPanel;
        public GameObject ResultsPanel;
        public GameObject HomePanel;
        public GameObject NotificationPanel;
        public GameObject TutorialPanel;
        public Button RestartButton;
        public Button HomeButton;
        public Button ResultsButton;
        public Button HomeRestartButton;

        public bool IsConfigured => Title != null && OverallProgress != null && FurnitureCount != null &&
            ObjectivesText != null && ResultsText != null && NotificationText != null && TutorialText != null &&
            DestinationText != null && ObjectivesPanel != null && ResultsPanel != null && HomePanel != null &&
            NotificationPanel != null && TutorialPanel != null && RestartButton != null && HomeButton != null &&
            ResultsButton != null && HomeRestartButton != null;
    }
}
