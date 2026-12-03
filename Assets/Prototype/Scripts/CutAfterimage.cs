using UnityEngine;

namespace Aberracion
{
    public sealed class CutAfterimage : MonoBehaviour
    {
        LineRenderer line;
        Color color;
        float duration;
        float elapsed;

        internal void Initialize(LineRenderer line, Color color, float duration)
        {
            this.line = line;
            this.color = color;
            this.duration = Mathf.Max(.01f, duration);
            line.startColor = color;
            line.endColor = color;
        }

        void Update()
        {
            elapsed += Time.deltaTime;
            Color fading = color;
            fading.a *= Mathf.Clamp01(1f - elapsed / duration);
            line.startColor = fading;
            line.endColor = fading;
            if (elapsed >= duration)
                Destroy(gameObject);
        }
    }
}
