using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtChargeVisual
    {
        const float BurstDuration = .4f;
        const float PopDuration = .22f;
        static readonly Color Gold = new Color(1, .82f, .36f);
        static readonly Color Empty = new Color(.03f, .05f, .09f, .85f);
        int unleashed;
        float heading;
        float unleashedAt = -10;

        public void Unleash(ThoughtToken token, int hits)
        {
            if (hits < 2) return;
            unleashed = hits;
            heading = token.Angle;
            unleashedAt = Time.unscaledTime;
        }

        public void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtCharge charge)
        {
            float burst = (Time.unscaledTime - unleashedAt) / BurstDuration;
            if (burst < 1) DrawSlashes(painter, layout, unleashed, heading, 1 + burst * 1.3f, 1 - burst, 0);
            if (!charge.IsAvailable) return;
            float pop = 1 - Mathf.Clamp01(charge.SinceLoaded / PopDuration);
            DrawMagazine(painter, layout, charge, pop);
            DrawSlashes(painter, layout, charge.Loaded, charge.Token.Angle, 1, 1, pop);
        }

        static void DrawMagazine(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtCharge charge, float pop)
        {
            float scale = layout.Scale;
            Vector2 center = layout.Position(charge.Token);
            float inner = layout.RadiusOf(charge.Token) * ThoughtSilhouette.Tip(charge.Token.Definition.shape) + 8 * scale;
            float outer = inner + (7 + 4 * pop) * scale;
            float step = 360f / charge.Capacity, gap = Mathf.Min(8, step * .2f);
            for (int i = 0; i < charge.Capacity; i++)
            {
                float end = 90 - i * step - gap * .5f, length = step - gap;
                painter.Sector(center, inner - 2 * scale, outer + 2 * scale, end - length, length, Empty);
                float filled = i < charge.Loaded ? 1 : i == charge.Loaded ? charge.NextProgress : 0;
                if (filled <= 0) continue;
                Color color = filled < 1 ? Color.Lerp(charge.Token.Definition.color, Color.white, .35f)
                    : Color.Lerp(Gold, Color.white, i == charge.Loaded - 1 ? pop : 0);
                painter.Sector(center, inner, outer, end - length * filled, length * filled, color);
            }
            if (pop > 0) painter.Sector(center, outer + 24 * (1 - pop) * scale, outer + (24 * (1 - pop) + 4) * scale, 0, 360,
                ThoughtPalette.WithAlpha(Gold, pop));
            if (!charge.IsFull) return;
            float breath = .5f + .5f * Mathf.Sin(Time.unscaledTime * 9);
            painter.Sector(center, outer + 3 * scale, outer + (5 + 5 * breath) * scale, 0, 360, ThoughtPalette.WithAlpha(Gold, .3f + .35f * breath));
        }

        static void DrawSlashes(ThoughtUiPainter painter, ThoughtUiLayout layout, int count, float direction, float reach, float opacity, float pop)
        {
            float scale = layout.Scale;
            float spacing = Mathf.Min(34, 300f / Mathf.Max(1, count));
            for (int i = 0; i < count; i++)
            {
                float angle = (direction + ((count - 1) * .5f - i) * spacing) * Mathf.Deg2Rad;
                Vector2 position = layout.Center + new Vector2(Mathf.Cos(angle), -Mathf.Sin(angle)) * 84 * reach * scale;
                float size = (13 + (i == count - 1 ? 9 * pop : 0)) * scale;
                painter.Circle(position, size * 1.7f, ThoughtPalette.WithAlpha(Empty, .6f * opacity));
                ThoughtIcons.Draw(painter, position, size, ThoughtActionKind.Attack, ThoughtPalette.WithAlpha(Gold, opacity));
            }
        }
    }
}
