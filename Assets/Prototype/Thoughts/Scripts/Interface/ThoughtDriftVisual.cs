using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtDriftVisual
    {
        const int Steps = 4;

        public static void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtToken token, Vector2 position)
        {
            float scale = layout.Scale;
            Vector2 inward = (layout.Center - position).normalized;
            float room = Mathf.Min(70 * scale, Vector2.Distance(position, layout.WheelPosition(token.Angle)));
            for (int i = 0; i < Steps; i++)
            {
                float travel = Mathf.Repeat(Time.unscaledTime * .5f + i / (float)Steps, 1);
                painter.Circle(position + inward * (layout.RadiusOf(token) + travel * room), Mathf.Lerp(6.5f, 2.5f, travel) * scale,
                    ThoughtPalette.WithAlpha(token.Definition.color, Mathf.Sin(travel * Mathf.PI) * .9f));
            }
        }
    }
}
