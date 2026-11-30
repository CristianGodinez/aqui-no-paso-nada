using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    public sealed class FurnitureCounter : MonoBehaviour
    {
        [SerializeField] private CarryableFurniture[] items = Array.Empty<CarryableFurniture>();
        private readonly HashSet<CarryableFurniture> registered = new HashSet<CarryableFurniture>();
        private readonly HashSet<CarryableFurniture> placed = new HashSet<CarryableFurniture>();
        public event Action<int, int> Changed;
        public event Action<CarryableFurniture> FurniturePlaced;
        public int Total => registered.Count;
        public int Placed => placed.Count;
        public IReadOnlyList<CarryableFurniture> Items => items;

        public void Configure(CarryableFurniture[] furniture)
        {
            Unsubscribe();
            items = furniture ?? Array.Empty<CarryableFurniture>();
            Rebuild();
        }

        private void OnEnable()
        {
            Rebuild();
        }

        public void Rebuild()
        {
            Unsubscribe();
            registered.Clear();
            placed.Clear();
            foreach (CarryableFurniture item in items)
            {
                if (item == null || !registered.Add(item))
                    continue;
                if (item.IsPlaced)
                    placed.Add(item);
                if (isActiveAndEnabled)
                    item.Placed += HandlePlaced;
            }
            Changed?.Invoke(Placed, Total);
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            foreach (CarryableFurniture item in registered)
                if (item != null)
                    item.Placed -= HandlePlaced;
        }

        private void HandlePlaced(CarryableFurniture item)
        {
            if (registered.Contains(item) && item.IsPlaced && placed.Add(item))
            {
                Changed?.Invoke(Placed, Total);
                FurniturePlaced?.Invoke(item);
            }
        }
    }
}
