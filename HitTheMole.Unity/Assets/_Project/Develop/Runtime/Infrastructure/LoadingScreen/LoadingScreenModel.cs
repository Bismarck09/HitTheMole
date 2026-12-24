using System;
using _Project.Develop.Runtime.Infrastructure.Flow;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.LoadingScreen
{
    public sealed class LoadingScreenModel : IFlowProgress
    {
        public event Action Changed;

        public string Description { get; private set; } = string.Empty;
        public float Progress01 { get; private set; }

        public void Report(float progress01) => ApplyData(progress01, Description);

        public void SetStage(string text) => ApplyData(Progress01, text);

        public void Reset() => ApplyData(0f, string.Empty);

        private void ApplyData(float progress01, string description)
        {
            float clampedProgress = Mathf.Clamp01(progress01);

            if (Mathf.Approximately(Progress01, clampedProgress) && Description == description)
                return;

            Description = description;
            Progress01 = clampedProgress;
            
            Changed?.Invoke();
        }
    }
}
