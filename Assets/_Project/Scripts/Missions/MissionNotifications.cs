using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquiNoPasoNada.Missions
{
    [DefaultExecutionOrder(210)]
    public sealed class MissionNotifications : MonoBehaviour
    {
        [SerializeField] private MissionManager mission;
        [SerializeField, Min(1f)] private float messageDuration = 12f;
        private float remaining;
        private bool midpointShown;
        private readonly List<string> history=new List<string>();
        public IReadOnlyList<string> History=>history;
        public event Action<string> Changed;
        public string CurrentMessage { get; private set; } = string.Empty;

        public void Configure(MissionManager manager)
        {
            mission = manager;
        }

        private void OnEnable()
        {
            if (mission == null)
            {
                enabled = false;
                return;
            }
            midpointShown = false;
            mission.ProgressChanged += UpdateProgress;
            mission.Completed += ShowCompletion;
            Show(mission.IsCompleted ? mission.Definition.CompletionMessage : mission.Definition.Introduction);
        }

        private void OnDisable()
        {
            if (mission != null)
            {
                mission.ProgressChanged -= UpdateProgress;
                mission.Completed -= ShowCompletion;
            }
        }

        private void Update()
        {
            if (remaining <= 0f)
                return;
            remaining -= Time.deltaTime;
            if (remaining <= 0f)
            {
                CurrentMessage = string.Empty;
                Changed?.Invoke(CurrentMessage);
            }
        }

        private void UpdateProgress(MissionProgress progress)
        {
            if (!midpointShown && progress.Fraction >= 0.5d && !progress.IsComplete)
            {
                midpointShown = true;
                Show(mission.Definition.MidpointMessage);
            }
        }

        private void ShowCompletion()
        {
            Show(mission.Definition.CompletionMessage);
        }

        private void Show(string text)
        {
            CurrentMessage = text;
            remaining = Mathf.Max(messageDuration,text.Split(' ').Length*.33f+4f);
            if(!string.IsNullOrEmpty(text) && !history.Contains(text)) history.Add(text);
            Changed?.Invoke(CurrentMessage);
        }
    }
}
