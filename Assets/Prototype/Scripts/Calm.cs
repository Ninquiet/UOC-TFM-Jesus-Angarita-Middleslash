using UnityEngine;

namespace Aberracion
{
    public sealed class Calm : MonoBehaviour
    {
        [Tooltip("X: segundos continuos en reposo. Y: ralentización (0 = ninguna, 0.85 = 85%).")]
        public AnimationCurve chargeCurve = new AnimationCurve(
            new Keyframe(0f, .25f, .025f, .025f),
            new Keyframe(1f, .30f, .08f, .08f),
            new Keyframe(2f, .45f, .23f, .23f),
            new Keyframe(3f, .85f, .55f, .55f));
        [Range(0, 1)] public float maxSlowdown = .85f;
        [Min(0)] public float recoveryRate = .12f;
        [Min(.01f)] public float hitBreakDuration = .15f;

        public float Slowdown { get; private set; }
        public float Scale => 1f - Slowdown;
        public bool IsCharging => stationaryTime > 0 && breakRemaining <= 0;
        public float StationarySeconds => stationaryTime;
        public bool Available { get; private set; } = true;
        public void SetAvailable(bool available)
        {
            Available = available;
            if (!available) ResetProgress();
        }
        public float ChargeProgress => IsCharging && maxSlowdown > 0 ? Slowdown / maxSlowdown : 0;
        float stationaryTime;
        float breakRemaining;
        float breakRate;

        void OnDisable() => ResetProgress();

        internal void ResetProgress()
        {
            Slowdown = 0f;
            stationaryTime = 0f;
            breakRemaining = 0f;
            breakRate = 0f;
        }

        internal void BreakOnHit()
        {
            stationaryTime = 0f;
            breakRemaining = Mathf.Max(.01f, hitBreakDuration);
            breakRate = Slowdown / breakRemaining;
        }

        internal void Tick(bool stationary, float deltaTime)
        {
            if (!Available) return;
            if (breakRemaining > 0f)
            {
                float step = Mathf.Min(Mathf.Max(0f, deltaTime), breakRemaining);
                Slowdown = Mathf.MoveTowards(Slowdown, 0f, breakRate * step);
                breakRemaining = Mathf.Max(0f, breakRemaining - step);
                if (breakRemaining == 0f)
                    Slowdown = 0f;
                return;
            }
            if (stationary)
            {
                stationaryTime += Mathf.Max(0f, deltaTime);
                if (chargeCurve != null && chargeCurve.length > 0)
                {
                    float time = Mathf.Clamp(stationaryTime, chargeCurve[0].time,
                        chargeCurve[chargeCurve.length - 1].time);
                    float amount = Mathf.Clamp(chargeCurve.Evaluate(time), 0f, maxSlowdown);
                    Slowdown = Mathf.Clamp(Mathf.Max(Slowdown, amount), 0f, maxSlowdown);
                }
            }
            else
            {
                stationaryTime = 0f;
                Slowdown = Mathf.MoveTowards(Slowdown, 0f, recoveryRate * deltaTime);
            }
        }
    }
}
