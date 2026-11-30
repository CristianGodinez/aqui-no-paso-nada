using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace AquiNoPasoNada.Furniture
{
    [DisallowMultipleComponent]
    public sealed class FurnitureStack : MonoBehaviour
    {
        [SerializeField] private string identifier;
        [SerializeField] private string displayName = "Pila de sillas";
        [SerializeField] private CarryableFurniture[] members = Array.Empty<CarryableFurniture>();
        [SerializeField] private Vector3 slotOffset = new Vector3(0f, .154f, -.0168f);
        [SerializeField] private TMP_Text label;
        private readonly HashSet<CarryableFurniture> placed = new HashSet<CarryableFurniture>();

        public event Action<int, int> Changed;
        public string Identifier => identifier;
        public string DisplayName => displayName;
        public int Placed => placed.Count;
        public int Capacity => members.Length;
        public Vector3 SlotOffset => slotOffset;
        public IReadOnlyList<CarryableFurniture> Members => members;
        public bool CanAccept(CarryableFurniture item) => placed.Count < members.Length && item != null && !item.IsPlaced && Array.IndexOf(members, item) >= 0;

        public void Configure(string id, string title, CarryableFurniture[] items, Vector3 offset, TMP_Text countLabel)
        {
            Unsubscribe(); identifier = id; displayName = title; members = items ?? Array.Empty<CarryableFurniture>(); slotOffset = offset; label = countLabel;
            Rebuild();
        }

        public bool PrepareDestination(CarryableFurniture item, Transform destination)
        {
            if (!CanAccept(item) || destination == null) return false;
            destination.SetPositionAndRotation(transform.TransformPoint(slotOffset * placed.Count), transform.rotation);
            return true;
        }

        private void OnEnable() => Rebuild();
        private void OnDisable() => Unsubscribe();
        public void Rebuild()
        {
            Unsubscribe(); placed.Clear();
            foreach (CarryableFurniture item in members)
            {
                if (item == null) continue;
                if (item.IsPlaced) placed.Add(item);
                if (isActiveAndEnabled) item.Placed += HandlePlaced;
            }
            Refresh();
        }
        private void Unsubscribe()
        {
            foreach (CarryableFurniture item in members) if (item != null) item.Placed -= HandlePlaced;
        }
        private void HandlePlaced(CarryableFurniture item)
        {
            if (item.Stack == this && item.IsPlaced && placed.Add(item)) Refresh();
        }
        private void Refresh()
        {
            if (label != null) label.text = displayName.ToUpperInvariant() + "\n" + Placed + "/" + Capacity;
            Changed?.Invoke(Placed, Capacity);
        }
    }
}
