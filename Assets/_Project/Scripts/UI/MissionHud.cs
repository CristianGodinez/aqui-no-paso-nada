using AquiNoPasoNada.Furniture;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Player;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AquiNoPasoNada.UI
{
    [DefaultExecutionOrder(300)]
    public sealed class MissionHud : MonoBehaviour
    {
        [SerializeField] private MissionManager mission;
        [SerializeField] private MissionNotifications notifications;
        [SerializeField] private MissionTutorial tutorial;
        [SerializeField] private MissionSession session;
        [SerializeField] private FurnitureCarryController carry;
        [SerializeField] private PrototypeInput input;
        [SerializeField] private Camera viewCamera;
        [SerializeField] private CleaningHud cleaningHud;
        [SerializeField] private MissionHudView view = new MissionHudView();
        [SerializeField] private bool compactPresentation;
        private CompactMissionHud compact;
        public bool IsCompact=>compactPresentation;
        public void AttachBonusPanel(RectTransform panel) { if(compact!=null) compact.AttachBonusPanel(panel); }
        private float nextDirectionUpdate;
        private string paymentSummary;
        public System.Action HomeRequested { get; set; }
        public System.Action RestartRequested { get; set; }
        private void RequestRestart() { if(RestartRequested!=null) RestartRequested(); else session.Restart(); }
        public bool ObjectivesVisible => view.ObjectivesPanel != null && view.ObjectivesPanel.activeSelf;
        public bool ResultsVisible => view.ResultsPanel != null && view.ResultsPanel.activeSelf;
        public bool HomeVisible => view.HomePanel != null && view.HomePanel.activeSelf;

        public void Configure(MissionManager manager, MissionNotifications messages, MissionTutorial instructions,
            MissionSession sceneSession, FurnitureCarryController carrier, PrototypeInput playerInput,
            Camera camera, CleaningHud baseHud, MissionHudView bindings)
        {
            mission = manager;
            notifications = messages;
            tutorial = instructions;
            session = sceneSession;
            carry = carrier;
            input = playerInput;
            viewCamera = camera;
            cleaningHud = baseHud;
            view = bindings;
            compactPresentation=true;
        }

        private void OnEnable()
        {
            if (mission == null || notifications == null || tutorial == null || session == null || carry == null ||
                input == null || viewCamera == null || cleaningHud == null || view == null || !view.IsConfigured)
            {
                Debug.LogError("MissionHud tiene referencias sin configurar.", this);
                enabled = false;
                return;
            }
            mission.ProgressChanged += UpdateProgress;
            if(compactPresentation)
            {
                compact=GetComponent<CompactMissionHud>(); if(compact==null) compact=gameObject.AddComponent<CompactMissionHud>();
                compact.Initialize(mission,view,cleaningHud);
            }
            mission.Completed += ShowResults;
            notifications.Changed += UpdateNotification;
            tutorial.Changed += UpdateTutorial;
            carry.Changed += UpdateCarry;
            view.RestartButton.onClick.AddListener(RequestRestart);
            view.HomeRestartButton.onClick.AddListener(RequestRestart);
            view.HomeButton.onClick.AddListener(ShowHome);
            view.ResultsButton.onClick.AddListener(ShowResults);
            cleaningHud.SetPrototypeResultVisible(false);
            cleaningHud.SetCursorHintVisible(true);
            view.Title.text = compactPresentation?mission.Definition.Title:mission.Definition.Title.ToUpperInvariant();
            view.ObjectivesPanel.SetActive(false);
            view.ResultsPanel.SetActive(false);
            view.HomePanel.SetActive(false);
            UpdateProgress(mission.Progress);
            UpdateNotification(notifications.CurrentMessage);
            UpdateTutorial(tutorial.CurrentMessage);
            UpdateCarry();
            if (mission.IsCompleted) ShowResults();
            foreach(TMPro.TMP_Text text in GetComponentsInChildren<TMPro.TMP_Text>(true))
                if(text.text.Contains("E Interactuar / Cancelar")) text.text=text.text.Replace("E Interactuar / Cancelar","E Recoger / Colocar / Soltar");
        }

        private void OnDisable()
        {
            if (mission != null)
            {
                mission.ProgressChanged -= UpdateProgress;
                mission.Completed -= ShowResults;
            }
            if (notifications != null) notifications.Changed -= UpdateNotification;
            if (tutorial != null) tutorial.Changed -= UpdateTutorial;
            if (carry != null) carry.Changed -= UpdateCarry;
            if (view != null)
            {
                if (view.RestartButton != null) view.RestartButton.onClick.RemoveListener(RequestRestart);
                if (view.HomeRestartButton != null) view.HomeRestartButton.onClick.RemoveListener(RequestRestart);
                if (view.HomeButton != null) view.HomeButton.onClick.RemoveListener(ShowHome);
                if (view.ResultsButton != null) view.ResultsButton.onClick.RemoveListener(ShowResults);
            }
            if (cleaningHud != null) cleaningHud.SetContextOverride(string.Empty);
            if (cleaningHud != null) cleaningHud.SetCursorHintVisible(true);
        }

        private void Update()
        {
            if (input.ObjectivesPressed && !mission.IsCompleted)
                view.ObjectivesPanel.SetActive(!view.ObjectivesPanel.activeSelf);
            if (carry.Current == null || Time.unscaledTime < nextDirectionUpdate)
                return;
            nextDirectionUpdate = Time.unscaledTime + 0.1f;
            Vector3 destination = carry.Current.Destination.position;
            Vector3 viewport = viewCamera.WorldToViewportPoint(destination + Vector3.up * 0.5f);
            bool visible = viewport.z > 0f && viewport.x >= 0f && viewport.x <= 1f && viewport.y >= 0f && viewport.y <= 1f;
            string direction = visible ? "Destino al frente" :
                Vector3.Dot(viewCamera.transform.right, destination - input.transform.position) >= 0f ? "Destino a tu derecha" : "Destino a tu izquierda";
            view.DestinationText.text = direction + " · " + Vector3.ProjectOnPlane(destination-input.transform.position,Vector3.up).magnitude.ToString("F1") + " m";
        }

        private void UpdateProgress(MissionProgress progress)
        {
            if(compact!=null) compact.Progress(progress); else view.OverallProgress.text = "LIMPIEZA\n" + progress.DisplayPercent + " %";
            view.FurnitureCount.text = $"MUEBLES ACOMODADOS  {progress.FurnitureDone} / {progress.FurnitureTotal}";
            view.ObjectivesText.text = mission.Definition.Title + "\n\n" +
                $"Basura recogida: {progress.TrashDone} / {progress.TrashTotal}\n" +
                $"Manchas terminadas: {progress.StainsDone} / {progress.StainsTotal}\n" +
                $"Muebles en su lugar: {progress.FurnitureDone} / {progress.FurnitureTotal}\n\n" +
                "Basura 40 % · Manchas 40 % · Muebles 20 %\n\nTab para cerrar · Completa todos los objetivos.";
        }

        private void UpdateNotification(string text)
        {
            view.NotificationPanel.SetActive(!string.IsNullOrEmpty(text) && !mission.IsCompleted);
            string body=text;
            if(compactPresentation && body.StartsWith(mission.Definition.Client+":")) body=body.Substring(mission.Definition.Client.Length+1).TrimStart();
            view.NotificationText.text = mission.Definition.Client + "\n" + body;
            if(compact!=null) compact.Message();
        }

        private void UpdateTutorial(string text)
        {
            view.TutorialPanel.SetActive(!string.IsNullOrEmpty(text) && !mission.IsCompleted);
            view.TutorialText.text = compactPresentation?CompactMissionHud.Tutorial(text):text;
        }

        private void UpdateCarry()
        {
            cleaningHud.SetContextOverride(carry.Hint);
            if (carry.Current == null)
                view.DestinationText.text = string.Empty;
            nextDirectionUpdate = 0f;
        }

        public void ShowResults()
        {
            if (!mission.IsCompleted)
                return;
            MissionProgress progress = mission.Progress;
            cleaningHud.SetCursorHintVisible(false);
            view.ResultsText.text = "CONTRATO COMPLETADO\n" + mission.Definition.Title + "\n\n100 % de limpieza\n" +
                $"Basura: {progress.TrashDone}/{progress.TrashTotal}    Manchas: {progress.StainsDone}/{progress.StainsTotal}\n" +
                $"Muebles: {progress.FurnitureDone}/{progress.FurnitureTotal}\n\n" +
                (paymentSummary ?? $"Pago base de referencia: ${mission.Definition.TheoreticalPayment}") + "\n\n" +
                mission.Definition.Client + ": " + mission.Definition.CompletionMessage;
            view.ObjectivesPanel.SetActive(false);
            view.TutorialPanel.SetActive(false);
            view.NotificationPanel.SetActive(false);
            view.HomePanel.SetActive(false);
            view.ResultsPanel.SetActive(true);
            view.ResultsPanel.transform.SetAsLastSibling();
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(view.RestartButton.gameObject);
        }

        public void ShowHome()
        {
            if (!mission.IsCompleted)
                return;
            if (HomeRequested != null)
            {
                HomeRequested.Invoke();
                return;
            }
            view.ResultsPanel.SetActive(false);
            view.HomePanel.SetActive(true);
            view.HomePanel.transform.SetAsLastSibling();
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(view.HomeRestartButton.gameObject);
        }

        public void SetPaymentSummary(string text)
        {
            paymentSummary = text;
            if (mission.IsCompleted) ShowResults();
        }

        public void SetHomeCaption(string text)
        {
            view.HomeButton.GetComponentInChildren<TMPro.TMP_Text>().text = text;
        }
    }
}
