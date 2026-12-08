using System;
using UnityEngine;

namespace Aberracion
{
    public sealed class Chaos : MonoBehaviour
    {
        public Calm calm;
        public StageProgression progression;
        public FocusState focus;
        [Min(1)] public int focusHitsRequired = 3;
        [Range(0,1)] public float focusedGrowthMultiplier = .5f;
        public float GrowthMultiplier => focus && focus.IsEngaged(focusHitsRequired) ? focusedGrowthMultiplier : 1;
        public float EffectiveGrowthPerSecond => growthPerSecond * GrowthMultiplier;
        [Min(0)] public float growthPerSecond = .025f;
        public float Progress { get; private set; }
        public bool AccumulationPaused { get; set; }
        public void RaiseTo(float minimum) => Progress = Mathf.Max(Progress, Mathf.Clamp01(minimum));
        public event Action Dissipated;
        public event Action Reset;
        bool wasCalm;

        void Update() => Tick(Time.deltaTime);

        public void Tick(float seconds)
        {
            if (progression && progression.IsTransitioning) return;
            bool complete = calm && calm.maxSlowdown > 0 && calm.Slowdown >= calm.maxSlowdown - .001f;
            if (complete)
            {
                Progress = 0;
                if (!wasCalm) Dissipated?.Invoke();
            }
            else if (!AccumulationPaused) Progress = Mathf.Clamp01(Progress + EffectiveGrowthPerSecond * Mathf.Max(0, seconds));
            wasCalm = complete;
        }

        public void ResetProgress()
        {
            Progress = 0;
            wasCalm = false;
            Reset?.Invoke();
        }
    }
}
