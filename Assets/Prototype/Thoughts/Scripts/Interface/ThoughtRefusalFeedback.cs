using System.Collections.Generic;
using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtRefusalFeedback
    {
        const float Duration = .95f;
        const float Impact = .2f;
        static readonly Color Spark = new Color(1, .5f, .45f);
        readonly struct Refusal
        {
            public readonly ThoughtToken Target, Source;
            public readonly Vector2 Dropped;
            public readonly float Started;
            public float Progress => (Time.unscaledTime - Started) / Duration;
            public Refusal(ThoughtToken target, ThoughtToken source, Vector2 dropped)
            {
                Target = target;
                Source = source;
                Dropped = dropped;
                Started = Time.unscaledTime;
            }
        }
        readonly List<Refusal> refusals = new List<Refusal>();

        public void Play(ThoughtToken target, ThoughtToken source, Vector2 dropped)
        {
            refusals.RemoveAll(refusal => refusal.Source == source || refusal.Target == target);
            refusals.Add(new Refusal(target, source, dropped));
        }
        public void Clear() => refusals.Clear();

        public Vector2 Position(ThoughtUiLayout layout, ThoughtToken token)
        {
            Vector2 rest = layout.Position(token);
            foreach (var refusal in refusals)
            {
                if (refusal.Progress >= 1) continue;
                if (token == refusal.Source) return SourcePosition(layout, refusal, rest);
                if (token == refusal.Target) return rest + Recoil(layout, refusal);
            }
            return rest;
        }
        static Vector2 SourcePosition(ThoughtUiLayout layout, Refusal refusal, Vector2 rest)
        {
            Vector2 target = layout.Position(refusal.Target);
            if (refusal.Progress < Impact)
            {
                float push = refusal.Progress / Impact;
                return Vector2.Lerp(refusal.Dropped, target, push * push) + Strain(layout, push);
            }
            float release = (refusal.Progress - Impact) / (1 - Impact);
            float travel = 1 - Mathf.Pow(1 - release, 3);
            Vector2 side = Vector2.Perpendicular((rest - target).normalized);
            return Vector2.Lerp(target, rest, travel) + side * Mathf.Sin(travel * Mathf.PI) * 26 * layout.Scale;
        }
        static Vector2 Recoil(ThoughtUiLayout layout, Refusal refusal)
        {
            if (refusal.Progress < Impact) return Strain(layout, refusal.Progress / Impact);
            float release = (refusal.Progress - Impact) / (1 - Impact);
            Vector2 away = (layout.Position(refusal.Target) - layout.Position(refusal.Source)).normalized;
            return away * Mathf.Sin(release * Mathf.PI * 3) * (1 - release) * (1 - release) * 34 * layout.Scale;
        }
        static Vector2 Strain(ThoughtUiLayout layout, float push)
        {
            float time = Time.unscaledTime * 60;
            return new Vector2(Mathf.Sin(time), Mathf.Cos(time * 1.3f)) * push * 3 * layout.Scale;
        }
        public void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout)
        {
            refusals.RemoveAll(refusal => refusal.Progress >= 1);
            foreach (var refusal in refusals)
                if (refusal.Progress >= Impact) DrawBurst(painter, layout, refusal, (refusal.Progress - Impact) / (1 - Impact));
        }
        static void DrawBurst(ThoughtUiPainter painter, ThoughtUiLayout layout, Refusal refusal, float release)
        {
            float scale = layout.Scale;
            float spread = 1 - (1 - release) * (1 - release);
            Vector2 center = layout.Position(refusal.Target);
            float body = layout.RadiusOf(refusal.Target);
            float radius = body + 34 * spread * scale;
            painter.Sector(center, radius, radius + 5 * scale * (1 - release), 0, 360, ThoughtPalette.WithAlpha(Spark, 1 - release));
            for (int i = 0; i < 8; i++)
            {
                float angle = (i * 45 + 20) * Mathf.Deg2Rad;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                painter.Line(center + direction * (body + 14 * spread * scale), center + direction * (body + (22 + 30 * spread) * scale),
                    3 * scale * (1 - release), ThoughtPalette.WithAlpha(refusal.Target.Definition.color, 1 - release));
            }
        }
    }
}
