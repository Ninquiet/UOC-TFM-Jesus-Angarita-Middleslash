using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtMergeVisual
    {
        static readonly Color Available = new Color(.8f, .94f, 1);
        static readonly Color Closed = new Color(1, .5f, .45f);
        static readonly Color Dark = new Color(.03f, .05f, .09f, .95f);

        public static void DrawSlots(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtToken token, Vector2 position, int limit)
        {
            float spacing = 12 * layout.Scale;
            float size = 4 * layout.Scale;
            Vector2 first = position + new Vector2(-(limit - 1) * spacing * .5f, -layout.RadiusOf(token) - 22 * layout.Scale);
            for (int i = 0; i < limit; i++)
            {
                Vector2 slot = first + Vector2.right * i * spacing;
                painter.Circle(slot, size + 1.5f * layout.Scale, Dark);
                painter.Circle(slot, size, new Color(1, 1, 1, Mathf.Lerp(.25f, 1, token.FilledRanks - i)));
            }
        }
        public static void DrawTarget(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtToken token, Vector2 position, ThoughtMerge merge)
        {
            if (merge == ThoughtMerge.Incompatible) return;
            float scale = layout.Scale;
            bool closed = merge == ThoughtMerge.LimitReached;
            float breath = closed ? 0 : (.5f + .5f * Mathf.Sin(Time.unscaledTime * 5)) * 5 * scale;
            float body = layout.RadiusOf(token);
            float radius = body + 7 * scale + breath;
            painter.Sector(position, radius, radius + 3 * scale, 0, 360, closed ? Closed : Available);
            if (closed) DrawLock(painter, position + new Vector2(body, -body) * 1.05f, scale);
        }
        static void DrawLock(ThoughtUiPainter painter, Vector2 position, float scale)
        {
            painter.Circle(position, 12 * scale, Dark);
            painter.Sector(position + Vector2.down * 1 * scale, 3 * scale, 5 * scale, 0, 180, Closed);
            painter.Rect(new Rect(position.x - 6 * scale, position.y - 1 * scale, 12 * scale, 8 * scale), Closed);
        }
    }
}
