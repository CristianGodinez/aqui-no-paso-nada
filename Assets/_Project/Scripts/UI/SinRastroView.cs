using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    [Serializable]
    public sealed class SinRastroView
    {
        public TMP_Text Balance;
        public TMP_Text Status;
        public TMP_Text Messages;
        public TMP_Text Company;
        public TMP_Text[] Contracts;
        public TMP_Text[] Upgrades;
        public Button[] Tabs;
        public GameObject[] Pages;
        public Button[] ContractButtons;
        public Button[] UpgradeButtons;
        public Button NewGame;
        public Button Continue;
        public Button Profile;
        public Button ConfirmReset;
        public Button CancelReset;
        public GameObject StartPanel;
        public GameObject ResetPanel;
        public Button Resume,Options,Save,Restart,SaveHome,SaveQuit,RecoverBackup,ApplyOptions,BackOptions;
        public Button[] RestartContracts;
        public GameObject DialogPanel,OptionsPanel;
        public TMP_Text DialogTitle,DialogMessage;
        public Button DialogConfirm,DialogCancel;
        public Slider Sensitivity,Master,Effects,Music;
        public Toggle Fullscreen;
        public CanvasGroup Fade;
        public Button[] ContractSelectors,UpgradeSelectors;
        public TMP_Text[] ContractStates,UpgradeLevels;
        public TMP_Text ContractTitle,ContractClient,ContractState,ContractDescription,ContractProgress,ContractReward,ContractExtras;
        public TMP_Text UpgradeTitle,UpgradeCurrentName,UpgradeNextName,UpgradeCurrentStats,UpgradeNextStats,UpgradeAvailability;
        public TMP_Text UpgradeSubtitle,UpgradePrice,SectionProgress;
        public GameObject[] TabUnderlines;
        public GameObject SecondaryPanel;
        public Button MenuToggle;
        public Button Help,CloseHelp;
        public GameObject HelpPanel;
        public RawImage ContractImage;
        public Image ContractProgressFill;
        public Image[] UpgradeTierPips;
        public TMP_Text ContractSavedPercent;
        public bool IsConfigured => Balance != null && Status != null && Messages != null && Company != null &&
            NewGame != null && Continue != null && Profile != null && ConfirmReset != null && CancelReset != null &&
            StartPanel != null && ResetPanel != null && Tabs != null && Pages != null && Contracts != null && Upgrades != null &&
            ContractButtons != null && UpgradeButtons != null && Tabs.Length == 4 && Pages.Length == 4 &&
            Array.TrueForAll(Tabs, item => item != null) && Array.TrueForAll(Pages, item => item != null) &&
            Array.TrueForAll(Contracts, item => item != null) && Array.TrueForAll(Upgrades, item => item != null) &&
            Array.TrueForAll(ContractButtons, item => item != null) && Array.TrueForAll(UpgradeButtons, item => item != null);
    }
}
