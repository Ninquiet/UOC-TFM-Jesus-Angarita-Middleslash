using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtKickVisual
    {
        const float ImpactEnds = .4f;
        const float SparkleStarts = .86f;

        public static float Size(ThoughtToken token) => token.Kicked ? Mathf.Lerp(1.12f, .3f, token.KickFlight) : 1;

        public static void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtToken token)
        {
            float flight = token.KickFlight;
            Color color = token.Definition.color;
            DrawWake(painter, layout, token, flight, color);
            if (flight < ImpactEnds) DrawImpact(painter, layout, token, flight / ImpactEnds, color);
            if (flight > SparkleStarts) DrawSparkle(painter, layout, token, Mathf.InverseLerp(SparkleStarts, 1, flight), color);
        }
        static void DrawWake(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtToken token, float flight, Color color)
        {
            for (int i = 12; i > 0; i--)
            {
                float moment = flight - i * .018f;
                if (moment <= 0) continue;
                float strength = 1 - i / 13f;
                painter.Circle(layout.KickPosition(token, moment), layout.RadiusOf(token) * Mathf.Lerp(1, .25f, moment) * strength * .8f,
                    ThoughtPalette.WithAlpha(color, .35f * strength));
            }
            Vector2 tip = layout.KickPosition(token, flight), heading = (tip - layout.KickPosition(token, flight - .03f)).normalized;
            Vector2 side = Vector2.Perpendicular(heading);
            for (int i = -1; i <= 1; i++)
            {
                Vector2 start = tip - heading * 34 * layout.Scale + side * i * 13 * layout.Scale;
                painter.Line(start, start - heading * (i == 0 ? 60 : 38) * Mathf.Sin(flight * Mathf.PI) * layout.Scale, 2.5f * layout.Scale,
                    ThoughtPalette.WithAlpha(Color.white, .6f * (1 - flight)));
            }
        }
        static void DrawImpact(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtToken token, float progress, Color color)
        {
            float scale = layout.Scale, fade = 1 - progress, spread = 1 - fade * fade;
            Vector2 center = layout.KickPosition(token, 0);
            Vector2 heading = (layout.KickPosition(token, .1f) - center).normalized;
            float body = layout.RadiusOf(token);
            painter.Circle(center - heading * body * .6f, body * .5f * fade, ThoughtPalette.WithAlpha(Color.white, .55f * fade));
            float ring = body + 30 * spread * scale;
            painter.Sector(center, ring, ring + 5 * scale * fade, 0, 360, ThoughtPalette.WithAlpha(color, fade));
            for (int i = 0; i < 7; i++)
            {
                float angle = (i - 3) * 24 * Mathf.Deg2Rad;
                Vector2 back = -heading;
                Vector2 direction = new Vector2(back.x * Mathf.Cos(angle) - back.y * Mathf.Sin(angle), back.x * Mathf.Sin(angle) + back.y * Mathf.Cos(angle));
                painter.Line(center + direction * (body + 12 * spread * scale), center + direction * (body + (16 + 34 * spread) * scale),
                    4 * scale * fade, ThoughtPalette.WithAlpha(Color.white, fade));
            }
        }
        static void DrawSparkle(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtToken token, float progress, Color color)
        {
            Vector2 corner = layout.KickPosition(token, 1);
            float size = Mathf.Sin(progress * Mathf.PI) * 30 * layout.Scale;
            for (int i = 0; i < 4; i++)
            {
                float angle = (i * 45 + progress * 40) * Mathf.Deg2Rad;
                Vector2 arm = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * size * (i % 2 == 0 ? 1 : .5f);
                painter.Line(corner - arm, corner + arm, 3 * layout.Scale, i % 2 == 0 ? Color.white : color);
            }
        }
    }
}
