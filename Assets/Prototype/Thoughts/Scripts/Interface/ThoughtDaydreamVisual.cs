using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtDaydreamVisual
    {
        const int Petals = 7;

        public static void Draw(ThoughtUiPainter painter, Vector2 position, float radius, float scale, int seed, float strength)
        {
            float time = Time.unscaledTime;
            float breath = .5f + .5f * Mathf.Sin(time * 1.8f + seed);
            for (int i = 0; i < 3; i++)
                painter.Circle(position, radius + (10 + i * 9 + breath * 6) * scale,
                    ThoughtPalette.WithAlpha(ThoughtPalette.Daydream(time * .08f + i * .2f + seed * .13f), .07f * strength));
            for (int i = 0; i < Petals; i++)
            {
                float phase = i / (float)Petals;
                float angle = (phase + time * .11f) * Mathf.PI * 2 + seed;
                float distance = radius + (13 + 8 * Mathf.Sin(time * 1.6f + i * 2.2f)) * scale;
                Vector2 petal = position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * .8f) * distance;
                Color color = ThoughtPalette.Daydream(phase + time * .06f);
                painter.Circle(petal, 3.2f * scale, ThoughtPalette.WithAlpha(color, .75f * strength));
                painter.Circle(petal - new Vector2(Mathf.Cos(angle - .16f), Mathf.Sin(angle - .16f)) * 3 * scale, 2 * scale,
                    ThoughtPalette.WithAlpha(color, .4f * strength));
            }
        }
    }
}
