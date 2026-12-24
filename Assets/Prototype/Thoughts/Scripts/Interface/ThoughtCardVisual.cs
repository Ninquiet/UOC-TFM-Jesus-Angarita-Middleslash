using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtCardVisual
    {
        static readonly Color Core = new Color(.05f, .06f, .1f);

        public static float Opacity(ThoughtToken token, ThoughtSettings settings, float resting) =>
            Mathf.Lerp(1, resting, token.Condensation) * token.Persistence(settings);

        public static void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtToken token,
            Vector2 position, ThoughtSession session)
        {
            float scale = layout.Scale;
            float formed = token.Condensation;
            var shape = token.Definition.shape;
            var family = token.Definition.category;
            float energy = session.Momentum.Of(family);
            float radius = layout.RadiusOf(token) * ThoughtKickVisual.Size(token) * (1 + session.Momentum.SurgeOf(family) * .14f + energy * .08f) *
                Mathf.Lerp(.65f, 1, token.Persistence(session.settings)) *
                (Mathf.Lerp(.55f, 1, formed) + Mathf.Sin(formed * Mathf.PI) * .15f);
            Color color = Color.Lerp(ThoughtSpiritVisual.CondensedColor(token), ThoughtPalette.Tone(token.Definition, session.Momentum), formed);
            if (family == ThoughtCategory.Distraction) ThoughtDaydreamVisual.Draw(painter, position, radius, scale, token.Id, formed);
            if (energy > 0) DrawAura(painter, shape, position, radius, scale, color, energy);
            ThoughtSilhouette.Fill(painter, shape, position, radius + 5 * scale, ThoughtPalette.WithAlpha(Core, .94f * formed));
            ThoughtSilhouette.Fill(painter, shape, position, radius, color);
            ThoughtSilhouette.Fill(painter, shape, position, radius - 4.5f * scale, ThoughtPalette.WithAlpha(Core, .8f * formed));
            ThoughtSilhouette.Fill(painter, shape, position, radius - 4.5f * scale, ThoughtPalette.WithAlpha(color, .3f + energy * .25f));
            if (formed < 1) painter.Sector(position, radius + formed * 26 * scale, radius + (formed * 26 + 3) * scale, 0, 360,
                ThoughtPalette.WithAlpha(color, .55f * (1 - formed)));
            ThoughtSilhouette.Trace(painter, shape, position, radius + 2 * scale, radius + 4 * scale, 90, 360 * token.LifeFraction * formed, Color.white);
            if (!token.Definition.icon)
                ThoughtIcons.Draw(painter, position, radius * .5f, token.Definition.action,
                    ThoughtPalette.WithAlpha(Color.Lerp(color, Color.white, .9f), formed));
            if (token.Pressure > 0)
                ThoughtSilhouette.Trace(painter, shape, position, radius - 7 * scale, radius - 5 * scale, 90, Mathf.Min(300, token.Pressure * 75), new Color(1, .8f, .25f));
        }
        static void DrawAura(ThoughtUiPainter painter, ThoughtShape shape, Vector2 position, float radius, float scale, Color color, float energy)
        {
            float breath = .7f + .3f * Mathf.Sin(Time.unscaledTime * 4);
            for (int i = 1; i <= 3; i++)
                ThoughtSilhouette.Fill(painter, shape, position, radius + i * 6 * scale * energy * breath, ThoughtPalette.WithAlpha(color, .16f * energy));
        }
    }
}
