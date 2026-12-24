using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtDelight : MonoBehaviour
    {
        public ThoughtInspectable source;
        public Transform visual;
        [Min(.1f)] public float duration = 1.6f;
        [Min(0)] public float growth = .35f;
        [Min(0)] public float turn = 180;
        Vector3 scale;
        Quaternion rotation;
        float age = float.PositiveInfinity;
        void Awake()
        {
            scale = visual.localScale;
            rotation = visual.localRotation;
        }
        void OnEnable() => source.Observed += Play;
        void OnDisable() { source.Observed -= Play; Apply(1); }
        void Play()
        {
            age = 0;
            DaydreamBurst.Play(visual.position + Vector3.up * .5f);
        }
        void Update()
        {
            if (age >= duration) return;
            age += Time.deltaTime;
            Apply(Mathf.Clamp01(age / duration));
        }
        void Apply(float progress)
        {
            visual.localScale = scale * (1 + Mathf.Sin(progress * Mathf.PI) * growth);
            visual.localRotation = rotation * Quaternion.Euler(0, Mathf.SmoothStep(0, turn, progress) - (progress >= 1 ? turn : 0), 0);
        }
    }
}
