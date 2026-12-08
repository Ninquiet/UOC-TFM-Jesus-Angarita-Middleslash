using UnityEngine;

namespace Aberracion
{
    public sealed class CalmWave : MonoBehaviour
    {
        public LineRenderer stroke;
        [Range(32, 160)] public int segments = 128;
        [Min(0)] public float noiseAmplitude = .8f;
        [Range(0, 1)] public float unsettledOpacity = .8f;
        public Color settledColor = Color.white;
        public bool IsActive { get; private set; }
        Vector3[] points;
        float age;
        float duration;
        float outerRadius;
        float phase;
        float hue;

        void Awake()
        {
            points = new Vector3[segments];
            stroke.positionCount = segments;
            stroke.useWorldSpace = false;
            stroke.loop = true;
            stroke.enabled = false;
        }

        public void Play(float radius, float seconds, float seed)
        {
            outerRadius = radius;
            duration = Mathf.Max(.1f, seconds);
            phase = seed;
            hue = Mathf.Repeat(seed * .17f, 1);
            age = 0;
            IsActive = true;
            stroke.enabled = true;
        }

        public void Tick(float delta, float calm, float visibility)
        {
            if (!IsActive) return;
            age += delta;
            float progress = Mathf.Clamp01(age / duration);
            if (progress >= 1 || visibility <= .001f)
            {
                Clear();
                return;
            }
            phase += delta * Mathf.Lerp(7, .6f, calm);
            float radius = Mathf.Lerp(outerRadius, .15f, Mathf.SmoothStep(0, 1, progress));
            float roughness = noiseAmplitude * Mathf.Pow(1 - calm, 1.25f) * Mathf.Min(1, radius);
            for (int i = 0; i < points.Length; i++)
            {
                float angle = i * Mathf.PI * 2 / points.Length;
                float spikes = 1 - 4 * Mathf.Abs(Mathf.Repeat(angle * 13 / (Mathf.PI * 2) + phase * .05f, 1) - .5f);
                float noise = spikes * .55f + Mathf.Sin(angle * 23 - phase * .7f) * .3f +
                    Mathf.Sin(angle * 37 + phase * 1.1f) * .15f;
                float distance = radius + noise * roughness;
                points[i] = new Vector3(Mathf.Cos(angle) * distance, 0, Mathf.Sin(angle) * distance);
            }
            stroke.SetPositions(points);
            Color chaotic = Color.HSVToRGB(Mathf.Repeat(hue + age * .18f, 1), .9f, 1);
            chaotic.a = unsettledOpacity;
            Color color = Color.Lerp(chaotic, settledColor, Mathf.SmoothStep(0, 1, calm));
            color.a *= Mathf.SmoothStep(0, 1, progress / .12f) * Mathf.SmoothStep(0, 1, (1 - progress) / .25f) * visibility;
            stroke.startColor = stroke.endColor = color;
        }

        public void Clear()
        {
            IsActive = false;
            stroke.enabled = false;
        }
    }
}
