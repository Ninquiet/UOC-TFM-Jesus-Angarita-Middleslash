using UnityEngine;

namespace Aberracion.Thoughts
{
    internal sealed class ThoughtGestureGhost
    {
        const float Press = .16f, Depart = .24f, Arrive = .62f, Release = .76f;
        static readonly Color Light = new Color(.6f, .95f, 1);
        static readonly Color Gold = new Color(1, .8f, .35f);
        static readonly Color Ink = new Color(.03f, .05f, .1f, .95f);
        readonly ThoughtUiPainter painter;
        public ThoughtGestureGhost(ThoughtUiPainter painter) => this.painter = painter;

        public void Draw(Vector2 from, Vector2 to, float targetRadius, float scale, float progress, float visibility)
        {
            painter.Opacity = visibility;
            Ring(to, targetRadius, scale);
            if (progress >= 0) Gesture(from, to, targetRadius, scale, progress, visibility);
            painter.Opacity = 1;
        }

        void Ring(Vector2 center, float radius, float scale)
        {
            float breath = 8 + 4 * Mathf.Sin(Time.unscaledTime * 5);
            float inner = radius + breath * scale;
            painter.Sector(center, inner, inner + 3 * scale, 0, 360, ThoughtPalette.WithAlpha(Light, .9f));
        }

        void Gesture(Vector2 from, Vector2 to, float radius, float scale, float progress, float visibility)
        {
            Vector2 heading = (to - from).normalized, end = to - heading * (radius + 16 * scale);
            Path(from, end, heading, scale);
            float travel = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Depart, Arrive, progress));
            Vector2 pointer = Vector2.Lerp(from, to, travel);
            bool held = progress > Press && progress < Release;
            float presence = Mathf.Clamp01(progress / .1f) * (1 - Mathf.InverseLerp(.88f, 1, progress));
            painter.Opacity = visibility * presence;
            if (held) for (int i = 1; i <= 8; i++)
                painter.Circle(Vector2.Lerp(pointer, from, i / 8f * travel), (7 - i * .6f) * scale, ThoughtPalette.WithAlpha(Gold, .5f * (1 - i / 9f)));
            if (progress >= Release)
            {
                float burst = Mathf.InverseLerp(Release, .95f, progress);
                float reach = radius + 40 * burst * scale;
                painter.Sector(to, reach, reach + 6 * (1 - burst) * scale, 0, 360, ThoughtPalette.WithAlpha(Gold, 1 - burst));
            }
            painter.Circle(pointer, (held ? 9 : 12) * scale, Ink);
            painter.Circle(pointer, (held ? 6 : 8) * scale, held ? Gold : Color.white);
            Mouse(pointer + new Vector2(34, 36) * scale, scale, held);
        }

        void Path(Vector2 from, Vector2 end, Vector2 heading, float scale)
        {
            float length = Vector2.Distance(from, end), flow = Mathf.Repeat(Time.unscaledTime * 40, 16) * scale;
            for (float reach = flow; reach < length - 10 * scale; reach += 16 * scale)
                painter.Circle(from + heading * reach, 2.6f * scale, ThoughtPalette.WithAlpha(Light, .8f));
            Vector2 side = new Vector2(-heading.y, heading.x) * 9 * scale;
            painter.Triangle(end + heading * 6 * scale, end - heading * 10 * scale + side, end - heading * 10 * scale - side, Light);
        }

        void Mouse(Vector2 center, float scale, bool held)
        {
            float width = 13 * scale, half = 9 * scale;
            Capsule(center, width + 3 * scale, half, Ink);
            Capsule(center, width, half, new Color(.9f, .94f, 1));
            if (held)
            {
                painter.Sector(center + Vector2.down * half, 0, width, 90, 90, Gold);
                painter.Rect(new Rect(center.x - width, center.y - half, width, half), Gold);
            }
            painter.Rect(new Rect(center.x - scale, center.y - half - width, 2 * scale, half + width), Ink);
            painter.Rect(new Rect(center.x - width, center.y - scale, width * 2, 2 * scale), Ink);
        }

        void Capsule(Vector2 center, float radius, float half, Color color)
        {
            painter.Sector(center + Vector2.down * half, 0, radius, 0, 180, color);
            painter.Sector(center + Vector2.up * half, 0, radius, 180, 180, color);
            painter.Rect(new Rect(center.x - radius, center.y - half, radius * 2, half * 2), color);
        }
    }
}
