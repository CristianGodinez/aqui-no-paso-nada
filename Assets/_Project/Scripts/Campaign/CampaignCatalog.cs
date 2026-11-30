using System;
using System.Linq;
using UnityEngine;

namespace AquiNoPasoNada.Campaign
{
    [Serializable]
    public sealed class BusinessMessage
    {
        public string Identifier;
        public string Sender;
        [TextArea] public string Body;
        public string RequiredContract;
    }

    [CreateAssetMenu(menuName = "Aqui No Paso Nada/Catálogo SinRastro")]
    public sealed class CampaignCatalog : ScriptableObject
    {
        [SerializeField] private ContractDefinition[] contracts = Array.Empty<ContractDefinition>();
        [SerializeField] private UpgradeDefinition[] upgrades = Array.Empty<UpgradeDefinition>();
        [SerializeField] private BusinessMessage[] messages = Array.Empty<BusinessMessage>();
        [SerializeField] private string homeScene;
        [SerializeField, Min(1)] private int plannedContractCount = 3;
        public ContractDefinition[] Contracts => contracts;
        public UpgradeDefinition[] Upgrades => upgrades;
        public BusinessMessage[] Messages => messages;
        public string HomeScene => homeScene;
        public int PlannedContractCount => Mathf.Max(plannedContractCount, contracts.Length);
        public ContractDefinition Contract(string id) => contracts.FirstOrDefault(item => item != null && item.Identifier == id);
        public UpgradeDefinition Upgrade(string id) => upgrades.FirstOrDefault(item => item != null && item.Identifier == id);
        public void Configure(ContractDefinition[] jobs, UpgradeDefinition[] products, BusinessMessage[] texts, string scene)
        {
            contracts = jobs; upgrades = products; messages = texts; homeScene = scene;
        }
    }
}
