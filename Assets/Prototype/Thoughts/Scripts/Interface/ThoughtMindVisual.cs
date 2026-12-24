using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtMindVisual
    {
        const int Bands = 8;
        static readonly Color Edge = new Color(.8f, .94f, 1);
        static readonly Color Rejection = new Color(1, .5f, .45f);
        static readonly Color Oblivion = new Color(.01f, .015f, .04f);

        public static void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout, float opacity, bool rejecting)
        {
            painter.Opacity = opacity;
            DrawOblivion(painter, layout);
            DrawEdge(painter, layout, rejecting ? Rejection : Edge);
        }
        static void DrawOblivion(ThoughtUiPainter painter, ThoughtUiLayout layout)
        {
            float width = 9 * layout.Scale;
            for (int i = 0; i < Bands; i++)
                Ring(painter, layout, layout.MindRadius + i * width, width, Oblivion, .62f * (i + 1) / Bands);
            Ring(painter, layout, layout.MindRadius + Bands * width, Screen.width + Screen.height, Oblivion, .62f);
        }
        static void DrawEdge(ThoughtUiPainter painter, ThoughtUiLayout layout, Color color)
        {
            float width = 3 * layout.Scale;
            for (int i = 0; i < Bands; i++)
                Ring(painter, layout, layout.MindRadius - (i + 1) * width, width, color, .2f * (1 - (float)i / Bands));
            Ring(painter, layout, layout.MindRadius, 2.5f * layout.Scale, color, .75f);
        }
        static void Ring(ThoughtUiPainter painter, ThoughtUiLayout layout, float inner, float width, Color color, float alpha)
        {
            color.a = alpha;
            painter.Sector(layout.Center, inner, inner + width, 0, 360, color);
        }
    }
}
