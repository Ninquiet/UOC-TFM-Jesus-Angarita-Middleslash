using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtDissolveVisual
    {
        const int Motes = 9;

        public static void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtToken token, Vector2 position, float progress)
        {
            float scale = layout.Scale, radius = layout.RadiusOf(token);
            for (int i = 0; i < Motes; i++)
            {
                float seed = Mathf.Repeat(i * .618f, 1);
                float rise = Mathf.Clamp01(progress * 1.4f - seed * .4f);
                float sway = Mathf.Sin(rise * 5 + i * 2) * 7;
                Vector2 mote = position + new Vector2((seed * 2 - 1) * radius + sway * scale, radius * .5f - rise * 74 * scale);
                painter.Circle(mote, Mathf.Lerp(4.5f, 1.5f, rise) * scale,
                    ThoughtPalette.WithAlpha(ThoughtPalette.Daydream(seed + progress * .3f), Mathf.Sin(rise * Mathf.PI) * .85f));
            }
        }
    }
}
