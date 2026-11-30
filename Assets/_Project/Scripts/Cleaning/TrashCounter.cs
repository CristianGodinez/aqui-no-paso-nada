using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquiNoPasoNada.Cleaning
{
    [DisallowMultipleComponent]
    public sealed class TrashCounter : MonoBehaviour
    {
        [SerializeField] private TrashPickup[] trashItems = Array.Empty<TrashPickup>();

        private readonly HashSet<TrashPickup> registeredItems = new HashSet<TrashPickup>();
        private readonly HashSet<TrashPickup> collectedItems = new HashSet<TrashPickup>();

        public event Action<int, int> Changed;
        public int Collected => collectedItems.Count;
        public int Total => registeredItems.Count;
        public System.Collections.Generic.IReadOnlyList<TrashPickup> Items=>trashItems;

        public void Configure(TrashPickup[] items)
        {
            trashItems = items ?? Array.Empty<TrashPickup>();
            Rebuild();
        }

        private void OnEnable()
        {
            Rebuild();
        }

        public void Rebuild()
        {
            registeredItems.Clear();
            collectedItems.Clear();
            foreach (TrashPickup item in trashItems)
            {
                if (item != null)
                {
                    registeredItems.Add(item);
                    if (item.IsCollected)
                        collectedItems.Add(item);
                }
            }

            Changed?.Invoke(Collected, Total);
        }

        public bool TryCollect(TrashPickup item)
        {
            if (item == null || !registeredItems.Contains(item) || !collectedItems.Add(item))
                return false;

            Changed?.Invoke(Collected, Total);
            return true;
        }
    }
}
