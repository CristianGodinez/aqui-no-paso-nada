using System.Collections.Generic;
using System.Linq;
using AquiNoPasoNada.Campaign;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace AquiNoPasoNada.UI
{
    [DefaultExecutionOrder(100)]
    public sealed partial class SinRastroApp : MonoBehaviour
    {
        [SerializeField] private SinRastroView view;
        private CampaignSession session;
        private readonly List<KeyValuePair<Button, UnityAction>> bindings = new List<KeyValuePair<Button, UnityAction>>();
        public void Configure(SinRastroView controls) { view = controls; }
        private void OnEnable()
        {
            EnsureShell();
            session = CampaignSession.Current;
            if (session != null && view != null && view.IsConfigured)
                SinRastroContractList.EnsureCapacity(view, session.Catalog.Contracts.Length);
            if (session == null || session.Progress == null || view == null || !view.IsConfigured ||
                view.Contracts.Length < session.Catalog.Contracts.Length || view.ContractButtons.Length < session.Catalog.Contracts.Length ||
                view.Upgrades.Length < 5 || view.UpgradeButtons.Length < 5)
            {
                Debug.LogError("SinRastroApp requiere la sesión y sus vistas.", this); enabled = false; return;
            }
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            CoverMissionHud();
            SinRastroContractList.EnableMessageScroll(view.Messages);
            session.Progress.Changed += Refresh;
            for (int index = 0; index < view.Tabs.Length; index++)
            {
                int page = index; Bind(view.Tabs[index], () => ShowPage(page));
            }
            for (int index = 0; index < view.ContractButtons.Length; index++)
            {
                int contract = index; Bind(view.ContractButtons[index], () => ChooseContract(contract));
            }
            for (int index = 0; index < view.UpgradeButtons.Length; index++)
            {
                int product = index; Bind(view.UpgradeButtons[index], () => Purchase(product));
            }
            for(int index=0;index<view.ContractSelectors.Length;index++) { int selected=index; Bind(view.ContractSelectors[index],()=>SelectContract(selected)); }
            for(int index=0;index<view.UpgradeSelectors.Length;index++) { int selected=index; Bind(view.UpgradeSelectors[index],()=>SelectUpgrade(selected)); }
            if(overlay) selectedContract=System.Array.FindIndex(session.Catalog.Contracts,item=>item.Identifier==session.ActiveContractId);
            selectedContract=Mathf.Clamp(selectedContract,0,session.Catalog.Contracts.Length-1);
            Bind(view.NewGame, RequestNewGame);
            Bind(view.Continue, Continue);
            Bind(view.Profile, () => { view.SecondaryPanel.SetActive(false); view.StartPanel.SetActive(true); Refresh(); });
            Bind(view.ConfirmReset, NewGame);
            Bind(view.CancelReset, () => { view.ResetPanel.SetActive(false); Refresh(); });
            BindShell();
            if(view.HelpPanel!=null) view.HelpPanel.SetActive(false);
            view.ResetPanel.SetActive(false);
            view.SecondaryPanel.SetActive(false);
            view.StartPanel.SetActive(!overlay && !session.HasEnteredApp);
            bool finished = session.Catalog.Contracts.All(item => session.Progress.IsCompleted(item.Identifier));
            ShowPage(!overlay && finished && session.HasEnteredApp ? 3 : 0); Refresh();
            view.Status.text = string.IsNullOrEmpty(session.Progress.LoadNotice) ? "SinRastro · Tu jale, bien guardado." : session.Progress.LoadNotice;
        }
        public void ShowPage(int page)
        {
            view.SecondaryPanel.SetActive(false);
            if(view.OptionsPanel!=null) view.OptionsPanel.SetActive(false);
            SinRastroStyle.Select(view.Options,false,true);
            for (int index = 0; index < view.Pages.Length; index++) { view.Pages[index].SetActive(index == page); SinRastroStyle.Select(view.Tabs[index],index==page,true); view.TabUnderlines[index].SetActive(index==page); }
        }
        private void Refresh()
        {
            CampaignProgress progress = session.Progress;
            bool browsing = !view.StartPanel.activeSelf && !view.ResetPanel.activeSelf && !HasModal;
            foreach (Button tab in view.Tabs) tab.interactable = browsing;
            view.Profile.interactable = browsing;
            view.Balance.text = $"${progress.Balance}";
            view.Continue.interactable = progress.HasSave || session.HasEnteredApp;
            AppUi.Caption(view.Continue,session.HasEnteredApp?"Volver a SinRastro":"Continuar");
            RefreshContracts(progress,browsing);
            RefreshShop(progress,browsing);
            view.Messages.text = "MENSAJES\n\n" + string.Join("\n\n", session.Catalog.Messages.Where(item => progress.HasMessage(item.Identifier))
                .Select(item => item.Sender + "\n" + item.Body));
            var notifications=session.ActiveMission!=null?session.ActiveMission.GetComponent<Missions.MissionNotifications>():null;
            if(notifications!=null && notifications.History.Count>0) view.Messages.text+="\n\nEN ESTE CONTRATO\n\n"+string.Join("\n\n",notifications.History);
            var snapshot = progress.Snapshot;
            view.Company.text = "MI EMPRESA\n\nAQUÍ NO PASÓ NADA\nLimpieza discreta. Cero preguntas incómodas.\n\n" +
                $"Saldo disponible: ${progress.Balance}\nContratos completados: {snapshot.completedContracts.Count}/{session.Catalog.PlannedContractCount}\n" +
                $"Mejoras permanentes: {snapshot.purchasedUpgrades.Count}\nBonificaciones cobradas: {snapshot.claimedBonuses.Count}\n\n" +
                "Reputación: "+new[]{"Empezando el jale","Ya te recomiendan","Experto en desastres","Leyenda de la limpieza"}[Mathf.Clamp(snapshot.completedContracts.Count,0,3)]+"\n"+
                string.Join("\n",System.Enum.GetValues(typeof(UpgradeBranch)).Cast<UpgradeBranch>().Select(branch=>UpgradePresentation.Name(branch)+": nivel "+progress.UpgradeLevel(branch)+"/3"))+"\n\nHistorial\n"+
                string.Join("\n",session.Catalog.Contracts.Select(job=>job.Title+": "+(progress.IsPaid(job.Identifier)?"completado y cobrado":progress.IsCompleted(job.Identifier)?"completado, pago pendiente":"pendiente")))+"\n\n"+
                "Tu empresa y cada misión tienen guardado persistente.\nLos checkpoints conservan la suciedad parcial y tus muebles." +
                (snapshot.completedContracts.Count >= session.Catalog.PlannedContractCount ?
                    "\n\nCAMPAÑA COMPLETADA · Tu empresa ya tiene reputación.\nDoña Chayo: Tres desastres y ni una pregunta. Ya te recomiendan hasta los que juran que nunca hicieron fiesta.\nPuedes repetir sin pago adicional." :
                    progress.CanPlay("contrato-03") ? "\n\nÚltimo contrato disponible: Los XV de la destrucción.\nMarisol ya dejó las llaves del salón." : string.Empty);
        }
        private void ChooseContract(int index)
        {
            ContractDefinition job = session.Catalog.Contracts[index];
            if (session.Progress.PendingAmount(job.Identifier) > 0)
                Report(session.Progress.Claim(job.Identifier));
            else ChooseSavedContract(job.Identifier);
        }
        private void Purchase(int index)
        {
            var branch=(UpgradeBranch)index;
            UpgradeDefinition product=session.Progress.NextUpgrade(branch);
            if(product==null) return;
            int price=product.Price;
            Confirm("CONFIRMAR COMPRA",product.Title+"\n\nPrecio: $"+price+"\nSaldo actual: $"+session.Progress.Balance+"\nSaldo después de confirmar: $"+(session.Progress.Balance-price)+"\n\nLa compra se guarda al confirmar.\nÚsala al continuar con el jale.","Confirmar compra",()=>
                {
                    if(product.Price!=price) { SetStatus("El precio cambió. Vuelve a elegir la mejora."); return; }
                    CampaignResult result=session.Progress.Purchase(product.Identifier); Report(result);
                    if(result.Success)
                    {
                        MissionFeedback.Show("¡MEJORA LISTA! · "+product.Title,true,false);
                        SetStatus("¡MEJORA LISTA! · "+product.Title+" · Úsala al continuar.");
                    }
                });
        }
        private void Report(CampaignResult result) { Refresh(); view.Status.text = result.Message; }
        private void RequestNewGame()
        {
            if (session.Progress.HasSave || session.HasEnteredApp) { view.ResetPanel.SetActive(true); Refresh(); }
            else NewGame();
        }
        private void NewGame()
        {
            CampaignResult result = session.Progress.NewGame(); Report(result);
            if (!result.Success) return;
            session.EnterApp(); session.ClearActiveContract(); view.ResetPanel.SetActive(false); view.StartPanel.SetActive(false); ShowPage(0); Refresh();
        }
        private void Continue()
        {
            if (session.Progress.HasSave || session.HasEnteredApp) { session.EnterApp(); view.StartPanel.SetActive(false); Refresh(); }
        }
        private void Bind(Button button, UnityAction action)
        {
            button.onClick.AddListener(action); bindings.Add(new KeyValuePair<Button, UnityAction>(button, action));
        }
        private static void SetButton(Button button, string title) { button.GetComponentInChildren<TMP_Text>().text = title; }
        private void OnDisable()
        {
            RestoreMissionHud();
            if (session != null && session.Progress != null) session.Progress.Changed -= Refresh;
            foreach (var pair in bindings) if (pair.Key != null) pair.Key.onClick.RemoveListener(pair.Value);
            bindings.Clear();
        }
    }
}
