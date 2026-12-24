using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtSectorVisual
    {
        const int Glow = 6;
        const int Sparks = 4;

        public static void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtSession session, ThoughtToken selected, float visibility)
        {
            float scale = layout.Scale;
            float inner = layout.Radius - 28 * scale, outer = layout.Radius + 30 * scale;
            painter.Opacity = visibility;
            painter.Sector(layout.Center, inner, outer, 0, 360, new Color(.03f, .05f, .09f, .48f));
            foreach (var token in session.Inventory.Tokens)
            {
                if (token.Location != ThoughtLocation.Wheel) continue;
                session.Inventory.Wheel.Sector(token, out float start, out float size);
                start += 1;
                size = Mathf.Max(0, size - 2);
                var family = token.Definition.category;
                Color color = ThoughtPalette.Tone(token.Definition, session.Momentum);
                float energy = session.Momentum.Of(family), surge = session.Momentum.SurgeOf(family);
                painter.Opacity = visibility;
                painter.Sector(layout.Center, inner, outer, start, size,
                    ThoughtPalette.WithAlpha(color, (token == selected ? .65f : .24f) * token.Condensation));
                painter.Opacity = Mathf.Max(visibility, Mathf.Clamp01(energy * .7f + surge * .5f)) * token.Condensation;
                if (energy > .01f) Fill(painter, layout, inner, outer, start, size, color, energy, scale);
                if (surge > 0) Surge(painter, layout, inner, outer, start, size, color, 1 - surge, scale);
            }
        }
        static void Fill(ThoughtUiPainter painter, ThoughtUiLayout layout, float inner, float outer, float start, float size,
            Color color, float energy, float scale)
        {
            float depth = (outer - inner) * Mathf.Lerp(.15f, 1, energy);
            for (int i = 0; i < Glow; i++)
                painter.Sector(layout.Center, inner, inner + depth * (i + 1) / Glow, start, size, ThoughtPalette.WithAlpha(color, .1f * energy));
            float surface = inner + depth + Mathf.Sin(Time.unscaledTime * 3) * 2 * scale * energy;
            painter.Sector(layout.Center, surface - 3 * scale, surface, start, size, ThoughtPalette.WithAlpha(Color.Lerp(color, Color.white, .35f), .75f * energy));
            painter.Sector(layout.Center, outer, outer + 7 * scale * energy, start, size, ThoughtPalette.WithAlpha(color, .85f * energy));
            for (int i = 0; i < Sparks; i++)
            {
                float travel = Mathf.Repeat(Time.unscaledTime * .45f + i / (float)Sparks, 1);
                float angle = start + size * Mathf.Repeat(i * .618f + .2f, 1);
                painter.Diamond(At(layout, angle, Mathf.Lerp(inner, outer + 14 * scale, travel)), 4 * scale * energy,
                    ThoughtPalette.WithAlpha(Color.white, Mathf.Sin(travel * Mathf.PI) * .8f * energy));
            }
        }
        static void Surge(ThoughtUiPainter painter, ThoughtUiLayout layout, float inner, float outer, float start, float size,
            Color color, float progress, float scale)
        {
            float front = Mathf.Lerp(inner * .35f, outer + 26 * scale, 1 - (1 - progress) * (1 - progress));
            float fade = 1 - progress;
            for (int i = 0; i < 4; i++)
                painter.Sector(layout.Center, Mathf.Max(0, front - (i + 1) * 9 * scale), front - i * 9 * scale, start, size,
                    ThoughtPalette.WithAlpha(color, .5f * fade * (1 - i / 4f)));
        }
        static Vector2 At(ThoughtUiLayout layout, float angle, float radius) =>
            layout.Center + (layout.WheelPosition(angle) - layout.Center).normalized * radius;
    }
}
