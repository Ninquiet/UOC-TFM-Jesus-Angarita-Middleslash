using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtSpiritVisual
    {
        const float CondensationStart = .7f;

        public static Color CondensedColor(ThoughtToken token) => Color.Lerp(Color.white, token.Definition.color, .6f);

        public static void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtToken token)
        {
            bool dreaming = token.Definition.category == ThoughtCategory.Distraction;
            float condensing = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(CondensationStart, 1, token.Flight));
            float size = Mathf.Lerp(6 * layout.Scale, layout.CardRadius * .55f, condensing);
            Color color = Color.Lerp(Color.white, CondensedColor(token), Mathf.Max(condensing, .45f));
            for (int i = 9; i >= 0; i--)
            {
                float trail = i / 9f;
                float flight = Mathf.Max(0, token.Flight - i * .012f);
                Vector2 position = layout.TravelPosition(token, flight) + Wander(dreaming, flight, layout.Scale);
                Color tint = dreaming ? ThoughtPalette.Daydream(trail * .5f + Time.unscaledTime * .2f) : color;
                painter.Circle(position, size * (1 - trail * .75f), ThoughtPalette.WithAlpha(tint, .8f * (1 - trail)));
            }
            Vector2 head = layout.Position(token) + Wander(dreaming, token.Flight, layout.Scale);
            if (dreaming) ThoughtDaydreamVisual.Draw(painter, head, size, layout.Scale, token.Id, .8f);
            painter.Circle(head, size * Mathf.Lerp(2.2f, 1.5f, condensing), ThoughtPalette.WithAlpha(color, .12f));
            painter.Circle(head, size * Mathf.Lerp(1.4f, 1.2f, condensing), ThoughtPalette.WithAlpha(color, .22f));
            painter.Circle(head, size * Mathf.Lerp(.7f, 1, condensing), color);
        }
        static Vector2 Wander(bool dreaming, float flight, float scale) => !dreaming ? Vector2.zero :
            new Vector2(Mathf.Cos(flight * 26), Mathf.Sin(flight * 26)) * Mathf.Sin(flight * Mathf.PI) * 30 * scale;
    }
}
