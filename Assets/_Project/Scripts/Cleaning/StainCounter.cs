using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquiNoPasoNada.Cleaning
{
    [DisallowMultipleComponent]
    public sealed class StainCounter : MonoBehaviour
    {
        [SerializeField] private CleanableStain[] stains = Array.Empty<CleanableStain>();
        private readonly HashSet<CleanableStain> registered = new HashSet<CleanableStain>();
        private readonly HashSet<CleanableStain> completed = new HashSet<CleanableStain>();
        public event Action<int, int> Changed;
        public event Action<CleanableStain> StainCompleted;
        public int Total => registered.Count;
        public int Cleaned => completed.Count;
        public IReadOnlyList<CleanableStain> Items => stains;

        public void Configure(CleanableStain[] items)
        {
            Unsubscribe();
            stains = items ?? Array.Empty<CleanableStain>();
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
            completed.Clear();
            foreach (CleanableStain stain in stains)
            {
                if (stain == null || !registered.Add(stain))
                    continue;
                if (stain.IsCompleted)
                    completed.Add(stain);
                if (isActiveAndEnabled)
                    stain.Completed += HandleCompleted;
            }
            Changed?.Invoke(Cleaned, Total);
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            foreach (CleanableStain stain in registered)
                if (stain != null)
                    stain.Completed -= HandleCompleted;
        }

        private void HandleCompleted(CleanableStain stain)
        {
            if (!registered.Contains(stain) || !stain.IsCompleted || !completed.Add(stain))
                return;
            Changed?.Invoke(Cleaned, Total);
            StainCompleted?.Invoke(stain);
        }
    }
}
