using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AquiNoPasoNada.Campaign
{
    public sealed class BonusObjectives : MonoBehaviour
    {
        [SerializeField] private BonusPickup[] items = Array.Empty<BonusPickup>();
        private readonly HashSet<BonusPickup> collected = new HashSet<BonusPickup>();
        private bool closed;
        public event Action Changed;
        public string[] CompletedIds => collected.Select(item => item.Identifier).ToArray();
        public int Collected => collected.Count;
        public BonusPickup[] Items => items;
        public bool RewardsAvailable { get; set; } = true;
        public int UnitReward { get; set; } = 50;
        public bool CanCollect => isActiveAndEnabled && !closed;
        public void Restore(string[] identifiers,bool finished)
        {
            collected.Clear(); closed=finished;
            foreach(BonusPickup item in items)
            {
                bool found=System.Array.IndexOf(identifiers,item.Identifier)>=0;
                item.RestoreCollected(found); if(found) collected.Add(item);
            }
            Changed?.Invoke();
        }
        public void Close() { closed = true; }
        public void Configure(BonusPickup[] targets) { items = targets ?? Array.Empty<BonusPickup>(); }
        public bool TryCollect(BonusPickup item)
        {
            if (!CanCollect || item == null || !items.Contains(item) || !collected.Add(item)) return false;
            Changed?.Invoke(); return true;
        }
    }
}
