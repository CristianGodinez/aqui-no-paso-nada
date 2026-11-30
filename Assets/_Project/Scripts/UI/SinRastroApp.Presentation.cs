using AquiNoPasoNada.Campaign;
using AquiNoPasoNada.Saving;
using AquiNoPasoNada.Missions;
using UnityEngine;

namespace AquiNoPasoNada.UI
{
    public sealed partial class SinRastroApp
    {
        private int selectedContract,selectedUpgrade;
        private SinRastroVisualCatalog visuals;
        public void SelectContract(int index)
        {
            if(index<0 || index>=session.Catalog.Contracts.Length || HasModal) return;
            selectedContract=index; Refresh();
        }
        public void SelectUpgrade(int index)
        {
            if(index<0 || index>=5 || HasModal) return;
            selectedUpgrade=index; Refresh();
        }
        private void RefreshContracts(CampaignProgress progress,bool browsing)
        {
            for(int index=0;index<session.Catalog.Contracts.Length;index++)
            {
                ContractDefinition job=session.Catalog.Contracts[index];
                CheckpointLoad checkpoint=session.Checkpoints.Load(job.Identifier);
                bool selected=index==selectedContract;
                view.Contracts[index].text=job.Title;
                string state=!progress.IsUnlocked(job.Identifier)?"BLOQUEADO":!job.HasScene?"PRÓXIMAMENTE":progress.IsPaid(job.Identifier)?"COMPLETADO":progress.IsCompleted(job.Identifier)?"PAGO PENDIENTE":checkpoint.HasProgress?"EN PROGRESO":"DISPONIBLE";
                view.ContractStates[index].text=System.Globalization.CultureInfo.GetCultureInfo("es-MX").TextInfo.ToTitleCase(state.ToLowerInvariant());
                view.ContractSelectors[index].interactable=browsing;
                SinRastroStyle.Select(view.ContractSelectors[index],selected);
                int pending=progress.PendingAmount(job.Identifier);
                view.ContractButtons[index].gameObject.SetActive(selected);
                view.ContractButtons[index].interactable=browsing&&progress.CanWrite&&(pending>0||progress.CanPlay(job.Identifier));
                SetButton(view.ContractButtons[index],pending>0?$"Cobrar pendiente · ${pending}":!progress.IsUnlocked(job.Identifier)?"Contrato bloqueado":!job.HasScene?"Próximamente":overlay&&session.ActiveContractId==job.Identifier?"Continuar misión":checkpoint.HasProgress&&!checkpoint.Data.completed?"Continuar misión":progress.IsCompleted(job.Identifier)?"Repetir contrato · $0":"Aceptar y comenzar");
                view.RestartContracts[index].gameObject.SetActive(selected&&browsing&&checkpoint.HasProgress&&progress.CanPlay(job.Identifier));
                if(!selected) continue;
                view.ContractTitle.text=job.Title;
                view.ContractClient.text=job.Client;
                view.SectionProgress.text=$"{progress.Snapshot.completedContracts.Count} de {session.Catalog.PlannedContractCount} completados";
                if(visuals==null) visuals=Resources.Load<SinRastroVisualCatalog>("UI/SinRastro/Visuales");
                SinRastroContractVisual visual=visuals!=null?visuals.Find(job.Identifier):null;
                view.ContractImage.texture=visual?.preview;
                double fraction=0d; int percent=0;
                if(checkpoint.HasProgress && visual?.mission!=null)
                {
                    var saved=checkpoint.Data;
                    var summary=new MissionProgress(saved.trash.Count,saved.trashTotal,saved.stains.FindAll(item=>item.completed).Count,saved.stainTotal,saved.furniture.FindAll(item=>item.state==3).Count,saved.furnitureTotal,visual.mission.CategoryWeights);
                    fraction=summary.Fraction; percent=summary.DisplayPercent;
                }
                view.ContractSavedPercent.text=percent+" %";
                view.ContractProgressFill.rectTransform.sizeDelta=new Vector2(960f*(float)fraction,6f);
                if(view.ContractImage.texture!=null)
                {
                    float height=view.ContractImage.texture.width/(float)view.ContractImage.texture.height/(view.ContractImage.rectTransform.rect.width/view.ContractImage.rectTransform.rect.height);
                    view.ContractImage.uvRect=new Rect(0f,(1f-height)*.5f,1f,height);
                }
                string required=session.Catalog.Contract(job.Prerequisite)?.Title??"el contrato anterior";
                view.ContractState.text=state+(!progress.IsUnlocked(job.Identifier)?" · Completa "+required:progress.IsPaid(job.Identifier)?" · Repetición sin pago adicional":string.Empty);
                view.ContractDescription.text=job.Description;
                view.ContractProgress.text="Progreso guardado\n"+CheckpointSummary(checkpoint);
                view.ContractReward.text=pending>0?$"Por cobrar · ${pending}":progress.IsPaid(job.Identifier)?"REPETICIÓN · $0":$"Pago base · ${job.BaseReward}";
                view.ContractExtras.text=progress.IsPaid(job.Identifier)?$"EXTRAS SIN PAGO · {job.MaximumBonuses} objetos":$"Extras hasta ${job.MaximumBonuses*job.BonusReward}";
            }
        }
        private void RefreshShop(CampaignProgress progress,bool browsing)
        {
            for(int index=0;index<5;index++)
            {
                var branch=(UpgradeBranch)index;
                UpgradeDefinition current=progress.CurrentUpgrade(branch),next=progress.NextUpgrade(branch);
                int level=progress.UpgradeLevel(branch);
                bool selected=index==selectedUpgrade;
                bool unlocked=next!=null&&(string.IsNullOrEmpty(next.Prerequisite)||progress.IsCompleted(next.Prerequisite));
                view.UpgradeLevels[index].text=$"Nivel {level} de 3";
                view.UpgradeSelectors[index].interactable=browsing;
                SinRastroStyle.Select(view.UpgradeSelectors[index],selected);
                view.UpgradeButtons[index].gameObject.SetActive(selected);
                view.UpgradeButtons[index].interactable=browsing&&unlocked&&progress.CanWrite&&progress.Balance>=next.Price;
                SetButton(view.UpgradeButtons[index],next==null?"Nivel máximo":!unlocked?"Mejora bloqueada":progress.Balance<next.Price?"Saldo insuficiente":"Comprar mejora");
                if(!selected) continue;
                view.UpgradeTitle.text=next!=null?next.Title:current!=null?current.Title:UpgradePresentation.BaseName(branch);
                view.UpgradeSubtitle.text=UpgradePresentation.Name(branch)+$" · Nivel {level} de 3";
                for(int tier=0;tier<3;tier++) view.UpgradeTierPips[tier].color=tier<level?LightPip:DimPip;
                view.UpgradePrice.text=next!=null?$"${next.Price}":"Nivel máximo";
                view.UpgradeCurrentName.text=current!=null?current.Title:UpgradePresentation.BaseName(branch);
                view.UpgradeNextName.text=next!=null?next.Title:"Ya tienes el máximo";
                view.UpgradeCurrentStats.text=UpgradePresentation.Lines(branch,current);
                view.UpgradeNextStats.text=next!=null?UpgradePresentation.Lines(branch,next):"Todos los beneficios\nestán activos.";
                view.UpgradeAvailability.text=next==null?"MEJORA PERMANENTE ACTIVA":!unlocked?"BLOQUEADO · Completa el primer contrato":progress.Balance<next.Price?$"Te faltan ${next.Price-progress.Balance}. Puedes seguir comparando.":"Solo se descuenta al confirmar. Se aplica al continuar.";
            }
        }
        private static readonly Color LightPip=new Color32(255,247,229,255),DimPip=new Color32(83,112,95,255);
    }
}
