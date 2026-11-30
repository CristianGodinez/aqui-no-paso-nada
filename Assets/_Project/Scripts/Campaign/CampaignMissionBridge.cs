using System.Linq;
using AquiNoPasoNada.Missions;
using AquiNoPasoNada.Tools;
using AquiNoPasoNada.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquiNoPasoNada.Campaign
{
    [DefaultExecutionOrder(400)]
    public sealed class CampaignMissionBridge : MonoBehaviour
    {
        [SerializeField] private MissionManager mission;
        [SerializeField] private MissionHud hud;
        [SerializeField] private ToolInventory inventory;
        [SerializeField] private BonusObjectives bonuses;
        [SerializeField] private TMP_Text bonusLabel;
        [SerializeField] private Button claimButton;
        [SerializeField, TextArea] private string bonusHints = "USB: escritorio · Credencial: entrada · Celular: sofá";
        private CampaignSession session;
        private string contractId;
        private int received;
        private bool repeated;
        public void Configure(MissionManager manager, MissionHud display, ToolInventory tools, BonusObjectives extras,
            TMP_Text label, Button claim, string hints = null)
        {
            mission = manager; hud = display; inventory = tools; bonuses = extras; bonusLabel = label; claimButton = claim;
            if (hints != null) bonusHints = hints;
        }
        private void OnEnable()
        {
            if (mission == null || hud == null || inventory == null || bonuses == null || bonusLabel == null || claimButton == null)
            {
                Debug.LogError("CampaignMissionBridge requiere misión, herramientas, extras e interfaz.", this);
                enabled = false; return;
            }
            session = CampaignSession.Current;
            bool active = session != null && session.Catalog.Contract(session.ActiveContractId) is ContractDefinition job &&
                job.ScenePath == gameObject.scene.path;
            bonuses.gameObject.SetActive(active);
            bonusLabel.transform.parent.gameObject.SetActive(active);
            claimButton.gameObject.SetActive(false);
            if (!active) return;
            if(hud.IsCompact) hud.AttachBonusPanel((RectTransform)bonusLabel.transform.parent);
            contractId = session.ActiveContractId;
            bonuses.UnitReward = session.Catalog.Contract(contractId).BonusReward;
            repeated = session.Progress.IsCompleted(contractId);
            bonuses.RewardsAvailable = !repeated;
            inventory.SetUpgradeProvider(session.Progress.CleaningMultiplier, session.Progress.CleaningRadiusMultiplier, session.Progress.UpgradedToolName);
            session.Progress.Changed+=RefreshUpgrades;
            mission.Completed += Complete;
            bonuses.Changed += RefreshBonuses;
            claimButton.onClick.AddListener(Claim);
            hud.HomeRequested = ReturnHome;
            hud.SetHomeCaption("Volver a SinRastro");
            foreach(TMP_Text label in hud.GetComponentsInChildren<TMP_Text>(true))
                if(label.text.Contains("Esc Cursor")) label.text=label.text.Replace("Esc Cursor","Esc SinRastro");
            RefreshBonuses();
            if(!mission.TryGetComponent<Saving.MissionCheckpointRuntime>(out var checkpoint)) checkpoint=mission.gameObject.AddComponent<Saving.MissionCheckpointRuntime>();
            checkpoint.Initialize(session,mission,bonuses);
            if(!mission.TryGetComponent<MissionPauseController>(out var pause)) pause=mission.gameObject.AddComponent<MissionPauseController>();
            pause.Initialize(session,mission,hud,bonuses);
            MissionSaveIndicator.Create(hud.transform,checkpoint);
            var gear=mission.gameObject.AddComponent<MissionGearUpgrades>(); gear.Initialize(session.Progress,mission);
        }
        private void RefreshUpgrades()=>inventory.SetUpgradeProvider(session.Progress.CleaningMultiplier,session.Progress.CleaningRadiusMultiplier,session.Progress.UpgradedToolName);
        private void RefreshBonuses()
        {
            bonusLabel.text = $"EXTRAS OPCIONALES  {bonuses.Collected}/{bonuses.Items.Length}" +
                (bonuses.RewardsAvailable ? $"  ·  +${bonuses.UnitReward} c/u\n" : "  ·  REPETICIÓN SIN PAGO\n") +
                string.Join(" · ", bonuses.Items.Select(item => (bonuses.CompletedIds.Contains(item.Identifier) ? "[OK] " : "") + item.DisplayName)) +
                (string.IsNullOrEmpty(bonusHints) ? string.Empty : "\n" + bonusHints);
        }
        private void Complete()
        {
            bonuses.Close();
            bonusLabel.transform.parent.gameObject.SetActive(false);
            CampaignResult result = session.Progress.Complete(contractId, bonuses.CompletedIds);
            if (!result.Success) { hud.SetPaymentSummary(result.Message + "\nPulsa Cobrar para reintentar."); }
            else UpdatePayment();
            claimButton.gameObject.SetActive(true);
            claimButton.interactable = !session.Progress.IsPaid(contractId);
        }
        public void Claim()
        {
            if (!mission.IsCompleted) return;
            CampaignResult completion = session.Progress.Complete(contractId, bonuses.CompletedIds);
            if (!completion.Success) { hud.SetPaymentSummary(completion.Message); return; }
            CampaignResult result = session.Progress.Claim(contractId);
            if (result.Success) received = result.Amount;
            UpdatePayment(result.Success ? null : result.Message);
        }
        private void UpdatePayment(string error = null)
        {
            int pending = session.Progress.PendingAmount(contractId);
            int baseReward = session.Catalog.Contract(contractId).BaseReward;
            string payment = received > 0 ? $"Pago recibido: ${received} · Saldo: ${session.Progress.Balance}" :
                session.Progress.IsPaid(contractId) ? "Misión repetida · Pago recibido en esta partida: $0" :
                $"Base ${baseReward} + extras ${Mathf.Max(0, pending - baseReward)} = ${pending} por cobrar";
            if (repeated && !session.Progress.IsPaid(contractId)) payment += "\nCobro pendiente de la primera entrega.";
            hud.SetPaymentSummary(payment + (string.IsNullOrEmpty(error) ? string.Empty : "\n" + error));
            claimButton.interactable = pending > 0 && session.Progress.CanWrite;
            claimButton.GetComponentInChildren<TMP_Text>().text = session.Progress.IsPaid(contractId) ? "Cobrado" : "Cobrar recompensa";
        }
        private void ReturnHome()
        {
            if (!session.Progress.IsCompleted(contractId))
            {
                CampaignResult result = session.Progress.Complete(contractId, bonuses.CompletedIds);
                if (!result.Success) { hud.SetPaymentSummary(result.Message); return; }
            }
            if(!session.ReturnHome()) hud.SetPaymentSummary(session.LastError);
        }
        private void OnDisable()
        {
            if(session!=null) session.Progress.Changed-=RefreshUpgrades;
            if (mission != null) mission.Completed -= Complete;
            if (bonuses != null) bonuses.Changed -= RefreshBonuses;
            if (claimButton != null) claimButton.onClick.RemoveListener(Claim);
            if (hud != null) hud.HomeRequested = null;
            if (inventory != null) inventory.SetUpgradeProvider(null);
        }
    }
}
