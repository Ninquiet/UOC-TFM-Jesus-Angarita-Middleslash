using System.Collections.Generic;
using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtWheel
    {
        readonly ThoughtSettings settings;
        readonly ThoughtMomentum momentum;
        readonly List<ThoughtToken> tokens;
        public ThoughtWheel(ThoughtSettings configuration, ThoughtMomentum families, List<ThoughtToken> owned)
        {
            settings = configuration;
            momentum = families;
            tokens = owned;
        }
        public int Count
        {
            get { int count = 0; foreach (var token in tokens) if (token.Location == ThoughtLocation.Wheel) count++; return count; }
        }
        public bool IsFull => Count >= Mathf.Max(1, settings.wheelCapacity);
        public ThoughtToken AtAngle(float angle)
        {
            foreach (var token in tokens)
            {
                if (token.Location != ThoughtLocation.Wheel) continue;
                Sector(token, out float start, out float size);
                if (Mathf.Repeat(angle - start, 360) <= size) return token;
            }
            return Nearest(angle, false);
        }
        public ThoughtToken Contested(float angle) => Nearest(angle, true);
        ThoughtToken Nearest(float angle, bool avoidingStrength)
        {
            ThoughtToken nearest = null;
            float best = float.PositiveInfinity;
            foreach (var token in tokens)
            {
                if (token.Location != ThoughtLocation.Wheel) continue;
                float distance = Mathf.Abs(Mathf.DeltaAngle(angle, token.Angle));
                if (avoidingStrength) distance += momentum.Of(token.Definition.category) * settings.momentumDeflection;
                if (distance < best) { best = distance; nearest = token; }
            }
            return nearest;
        }
        public void Sector(ThoughtToken token, out float start, out float size)
        {
            float before = 360, after = 360;
            ThoughtToken previous = token, next = token;
            foreach (var other in tokens)
            {
                if (other == token || other.Location != ThoughtLocation.Wheel) continue;
                float backward = Mathf.Repeat(token.Angle - other.Angle, 360);
                float forward = Mathf.Repeat(other.Angle - token.Angle, 360);
                if (backward < before) { before = backward; previous = other; }
                if (forward < after) { after = forward; next = other; }
            }
            if (previous == token) { start = token.Angle - 180; size = 360; return; }
            before *= Share(token, previous);
            start = token.Angle - before;
            size = before + after * Share(token, next);
        }
        float Share(ThoughtToken token, ThoughtToken neighbour)
        {
            float own = Presence(token);
            return own / (own + Presence(neighbour));
        }
        float Presence(ThoughtToken token) => momentum.Expansion(token.Definition.category) *
            Mathf.Lerp(.15f, 1, Mathf.SmoothStep(0, 1, token.Settling));
        public bool Withstands(ThoughtToken token)
        {
            token.Pressure += Mathf.Max(.1f, settings.arrivalPressure);
            return token.Pressure < token.Definition.StabilityFor(token.Rank) +
                momentum.Resistance(token.Definition.category) + (token.Organized ? settings.organizedStabilityBonus : 0);
        }
        public float FindAngle(float preferred)
        {
            float gap = Mathf.Min(settings.minimumAngleGap, 300f / Mathf.Max(3, settings.wheelCapacity));
            int attempts = Mathf.CeilToInt(360 / gap);
            for (int step = 0; step <= attempts; step++)
                foreach (int sign in new[] { 1, -1 })
                {
                    float angle = Mathf.Repeat(preferred + step * gap * sign, 360);
                    var nearest = Nearest(angle, false);
                    if (nearest == null || Mathf.Abs(Mathf.DeltaAngle(angle, nearest.Angle)) >= gap - .01f) return angle;
                }
            return Mathf.Repeat(preferred, 360);
        }
    }
}
