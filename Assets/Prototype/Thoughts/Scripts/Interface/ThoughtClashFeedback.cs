using System.Collections.Generic;
using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtClashFeedback
    {
        const float ContentionStart = .55f;
        const float Duration = 1.3f;
        static readonly Color Shield = new Color(1, .9f, .55f);
        readonly struct Clash
        {
            public readonly ThoughtToken Arriving, Holding;
            public readonly bool Displaced;
            public readonly float Angle, Started;
            public Clash(ThoughtToken arriving, ThoughtToken holding, bool displaced)
            {
                Arriving = arriving;
                Holding = holding;
                Displaced = displaced;
                Angle = holding.Angle;
                Started = Time.unscaledTime;
            }
        }
        readonly struct Renewal
        {
            public readonly ThoughtToken Token;
            public readonly float Started;
            public Renewal(ThoughtToken token) { Token = token; Started = Time.unscaledTime; }
        }
        readonly List<Clash> clashes = new List<Clash>();
        readonly List<Renewal> renewals = new List<Renewal>();

        public void PlayClash(ThoughtToken arriving, ThoughtToken holding, bool displaced) => clashes.Add(new Clash(arriving, holding, displaced));
        public void PlayRenewal(ThoughtToken token) => renewals.Add(new Renewal(token));
        public void Clear() { clashes.Clear(); renewals.Clear(); }

        public static Vector2 Tremor(IReadOnlyList<ThoughtToken> tokens, ThoughtToken holding, float scale)
        {
            float threat = 0;
            foreach (var token in tokens)
                if (token.Approaching && token.Contender == holding)
                    threat = Mathf.Max(threat, Mathf.InverseLerp(ContentionStart, 1, token.Approach));
            float time = Time.unscaledTime * 38;
            return new Vector2(Mathf.Sin(time), Mathf.Cos(time * 1.3f)) * threat * threat * 4 * scale;
        }
        public void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout, IReadOnlyList<ThoughtToken> tokens)
        {
            foreach (var token in tokens)
                if (token.Approaching && token.Contender != null) DrawApproach(painter, layout, token);
            clashes.RemoveAll(clash => Time.unscaledTime - clash.Started > Duration);
            renewals.RemoveAll(renewal => Time.unscaledTime - renewal.Started > Duration);
            foreach (var clash in clashes) DrawClash(painter, layout, clash, (Time.unscaledTime - clash.Started) / Duration);
            foreach (var renewal in renewals)
                DrawRenewal(painter, layout, renewal.Token, (Time.unscaledTime - renewal.Started) / Duration);
        }
        static void DrawApproach(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtToken token)
        {
            float closing = Mathf.InverseLerp(ContentionStart, 1, token.Approach);
            float scale = layout.Scale;
            Vector2 target = layout.Position(token.Contender);
            float radius = layout.RadiusOf(token.Contender) + Mathf.Lerp(46, 8, closing) * scale;
            Color color = ThoughtPalette.WithAlpha(token.Definition.color, closing * .95f);
            for (int i = 0; i < 4; i++)
                painter.Sector(target, radius, radius + 4 * scale, i * 90 + closing * 160, Mathf.Lerp(18, 74, closing), color);
        }
        static void DrawClash(ThoughtUiPainter painter, ThoughtUiLayout layout, Clash clash, float progress)
        {
            float scale = layout.Scale;
            Vector2 slot = layout.WheelPosition(clash.Angle);
            Vector2 outward = (slot - layout.Center).normalized;
            float burst = Mathf.Clamp01(progress / .4f), fade = 1 - burst;
            float spread = 1 - (1 - burst) * (1 - burst);
            Color winner = (clash.Displaced ? clash.Arriving : clash.Holding).Definition.color;
            painter.Circle(slot, layout.CardRadius * (1.1f + spread * .7f), ThoughtPalette.WithAlpha(Color.white, .45f * fade * fade));
            float ring = layout.CardRadius + spread * 52 * scale;
            painter.Sector(slot, ring, ring + 6 * scale * fade, 0, 360, ThoughtPalette.WithAlpha(winner, fade));
            var expelled = clash.Displaced ? clash.Holding : clash.Arriving;
            if (expelled.Location == ThoughtLocation.Floating && expelled.Expelled)
                DrawTrail(painter, layout, slot, layout.Position(expelled), expelled.Definition.color, 1 - progress);
            if (clash.Displaced) DrawShards(painter, slot, outward, clash.Holding.Definition.color, burst, scale);
            else DrawShield(painter, layout, clash.Angle, progress);
        }
        static void DrawTrail(ThoughtUiPainter painter, ThoughtUiLayout layout, Vector2 from, Vector2 to, Color color, float fade)
        {
            for (int i = 1; i <= 14; i++)
            {
                float along = i / 14f;
                painter.Circle(Vector2.Lerp(from, to, along), layout.CardRadius * Mathf.Lerp(.12f, .6f, along),
                    ThoughtPalette.WithAlpha(color, .4f * along * fade));
            }
            Vector2 heading = (to - from).normalized;
            Vector2 side = new Vector2(-heading.y, heading.x);
            Vector2 tip = to + heading * (layout.CardRadius + 20 * layout.Scale);
            foreach (int sign in new[] { -1, 1 })
                painter.Line(tip, tip + (side * sign - heading) * 11 * layout.Scale, 4 * layout.Scale, ThoughtPalette.WithAlpha(color, fade));
        }
        static void DrawShards(ThoughtUiPainter painter, Vector2 slot, Vector2 outward, Color color, float progress, float scale)
        {
            for (int i = 0; i < 9; i++)
            {
                float angle = (i - 4) * 17 * Mathf.Deg2Rad;
                Vector2 direction = new Vector2(outward.x * Mathf.Cos(angle) - outward.y * Mathf.Sin(angle),
                    outward.x * Mathf.Sin(angle) + outward.y * Mathf.Cos(angle));
                painter.Diamond(slot + direction * (24 + progress * (60 + i % 3 * 24)) * scale, 6 * scale * (1 - progress),
                    ThoughtPalette.WithAlpha(color, 1 - progress));
            }
        }
        static void DrawShield(ThoughtUiPainter painter, ThoughtUiLayout layout, float angle, float progress)
        {
            float fade = 1 - progress;
            float radius = layout.Radius + (40 + Mathf.Sin(progress * Mathf.PI) * 8) * layout.Scale;
            float width = Mathf.Lerp(10, 34, Mathf.Clamp01(progress * 6));
            painter.Sector(layout.Center, radius, radius + 6 * layout.Scale, angle - width * .5f, width, ThoughtPalette.WithAlpha(Shield, fade));
            painter.Sector(layout.Center, radius + 9 * layout.Scale, radius + 11 * layout.Scale, angle - width * .4f, width * .8f,
                ThoughtPalette.WithAlpha(Shield, fade * .6f));
        }
        static void DrawRenewal(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtToken token, float progress)
        {
            Vector2 position = layout.Position(token);
            float scale = layout.Scale;
            float sweep = Mathf.SmoothStep(0, 1, Mathf.Clamp01(progress / .6f));
            float fade = 1 - Mathf.InverseLerp(.6f, 1, progress);
            float radius = layout.RadiusOf(token) + 9 * scale;
            painter.Sector(position, radius, radius + 5 * scale, 90, 360 * sweep, ThoughtPalette.WithAlpha(Color.white, fade));
            painter.Sector(position, radius, radius + (5 + 40 * progress) * scale, 0, 360, ThoughtPalette.WithAlpha(Color.white, .22f * (1 - progress)));
        }
    }
}
