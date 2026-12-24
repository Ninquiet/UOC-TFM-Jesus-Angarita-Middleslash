using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtUseFeedback
    {
        Vector2 position;
        Color color;
        float started = -10;
        public void Play(ThoughtToken token, ThoughtUiLayout layout)
        {
            if (token.UsesRemaining > 0) return;
            position = layout.WheelPosition(token.Angle);
            color = token.Definition.color;
            started = Time.unscaledTime;
        }
        public void Draw(ThoughtUiPainter painter, float scale)
        {
            float progress = (Time.unscaledTime - started) / .45f;
            if (progress < 0 || progress > 1) return;
            color.a = 1 - progress;
            for (int i = 0; i < 7; i++)
            {
                float angle = i * Mathf.PI * 2 / 7;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Vector2 point = position + direction * (12 + progress * 45) * scale;
                painter.Line(point, point + direction * 8 * scale, 3 * scale, color);
            }
        }
    }
}
