using System;
using UnityEngine;

namespace AquiNoPasoNada.Campaign
{
    [CreateAssetMenu(menuName = "Aqui No Paso Nada/Contrato de campaña")]
    public sealed class ContractDefinition : ScriptableObject
    {
        [SerializeField] private string identifier;
        [SerializeField] private string title;
        [SerializeField] private string client;
        [SerializeField, TextArea] private string description;
        [SerializeField, Min(0)] private int baseReward;
        [SerializeField, Min(0)] private int bonusReward = 50;
        [SerializeField] private string scenePath;
        [SerializeField] private bool initiallyUnlocked;
        [SerializeField] private string prerequisite;
        [SerializeField, Range(0, 5)] private int maximumBonuses;
        [SerializeField] private string[] bonusIdentifiers = Array.Empty<string>();
        public string Identifier => identifier;
        public string Title => title;
        public string Client => client;
        public string Description => description;
        public int BaseReward => baseReward;
        public int BonusReward => bonusReward;
        public string ScenePath => scenePath;
        public bool InitiallyUnlocked => initiallyUnlocked;
        public string Prerequisite => prerequisite;
        public int MaximumBonuses => maximumBonuses;
        public string[] BonusIdentifiers => bonusIdentifiers;
        public bool HasScene => !string.IsNullOrWhiteSpace(scenePath);
        public void Configure(string id, string name, string customer, string summary, int payment, string scene,
            bool unlocked, string required, int bonusLimit, string[] bonuses, int bonusPayment = 50)
        {
            identifier = id; title = name; client = customer; description = summary; baseReward = payment;
            scenePath = scene; initiallyUnlocked = unlocked; prerequisite = required;
            maximumBonuses = bonusLimit; bonusIdentifiers = bonuses ?? Array.Empty<string>();
            bonusReward = Mathf.Max(0, bonusPayment);
        }
    }
}
