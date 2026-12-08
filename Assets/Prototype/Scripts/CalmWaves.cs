using UnityEngine;

namespace Aberracion
{
    public sealed class CalmWaves : MonoBehaviour
    {
        public Calm calm;
        public Transform center;
        public DamageableActor actor;
        public CalmWave[] waves;
        [Min(0)] public float appearanceDelay = 1;
        [Min(.1f)] public float outerRadius = 2.8f;
        [Min(.01f)] public float agitatedInterval = .42f;
        [Min(.01f)] public float calmInterval = 1.2f;
        [Min(.1f)] public float agitatedDuration = .8f;
        [Min(.1f)] public float calmDuration = 1.8f;
        [Min(.01f)] public float fadeOnMovement = .25f;
        [Min(0)] public float groundOffset = .06f;
        public bool SettledWaveEmitted { get; private set; }
        public float CurrentSmoothness { get; private set; }
        public float CurrentInterval => Mathf.Lerp(agitatedInterval, calmInterval, WaveProgress);
        float WaveProgress
        {
            get
            {
                float initial = calm.maxSlowdown > 0 && calm.chargeCurve != null && calm.chargeCurve.length > 0
                    ? Mathf.Clamp01(calm.chargeCurve.Evaluate(appearanceDelay) / calm.maxSlowdown) : 0;
                return initial >= .999f ? calm.ChargeProgress : Mathf.InverseLerp(initial, 1, calm.ChargeProgress);
            }
        }
        public int ActiveWaveCount
        {
            get
            {
                int count = 0;
                foreach (var wave in waves) if (wave.IsActive) count++;
                return count;
            }
        }
        float visibility;
        float untilNext;
        float seed;
        bool wasCharging;
        Vector3 origin;

        void OnEnable()
        {
            actor.Restored += Clear;
            origin = center.position;
        }

        void OnDisable()
        {
            actor.Restored -= Clear;
            Clear();
        }

        void LateUpdate() => Tick(Time.deltaTime);

        public void Tick(float delta)
        {
            bool charging = calm.IsCharging && calm.StationarySeconds >= appearanceDelay && actor.IsAlive;
            float progress = WaveProgress;
            visibility = Mathf.MoveTowards(visibility, charging ? 1 : 0, delta / fadeOnMovement);
            if (charging)
            {
                CurrentSmoothness = progress;
                origin = center.position;
                if (!wasCharging)
                {
                    untilNext = 0;
                    SettledWaveEmitted = false;
                }
                untilNext -= delta;
                if (progress >= .999f && !SettledWaveEmitted)
                {
                    Emit(1);
                    SettledWaveEmitted = true;
                }
                else if (!SettledWaveEmitted && untilNext <= 0)
                {
                    Emit(progress);
                    untilNext = CurrentInterval;
                }
            }
            transform.SetPositionAndRotation(origin + Vector3.up * groundOffset, Quaternion.identity);
            foreach (var wave in waves) wave.Tick(delta, CurrentSmoothness, visibility);
            wasCharging = charging;
        }

        void Emit(float progress)
        {
            foreach (var wave in waves)
            {
                if (wave.IsActive) continue;
                seed += 2.37f;
                wave.Play(outerRadius, Mathf.Lerp(agitatedDuration, calmDuration, progress), seed);
                return;
            }
        }

        void Clear()
        {
            foreach (var wave in waves) if (wave) wave.Clear();
            visibility = untilNext = 0;
            wasCharging = SettledWaveEmitted = false;
        }
    }
}
