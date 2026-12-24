using UnityEngine;

namespace Aberracion.Thoughts
{
    public enum ThoughtLocation { Traveling, Wheel, Floating, Notebook, Gone }
    public sealed class ThoughtToken
    {
        public int Id { get; }
        public ThoughtActionDefinition Definition { get; }
        public ThoughtLocation Location { get; internal set; }
        public const int UsesPerRank = 2;
        public int Rank => Mathf.Max(1, (UsesRemaining + UsesPerRank - 1) / UsesPerRank);
        public int UsesRemaining { get; private set; } = 1;
        public float Bulk { get; private set; } = 1;
        public bool Fused { get; private set; }
        public int UsesWhenFused => Fused ? UsesRemaining : UsesPerRank;
        public float FilledRanks => (float)UsesWhenFused / UsesPerRank;
        internal void Swell(float step) => Bulk = Mathf.MoveTowards(Bulk, UsesRemaining, step * UsesPerRank);
        public Vector3 SourcePosition { get; internal set; }
        public bool HasWorldSource { get; internal set; }
        public float Remaining { get; private set; }
        public float LifeFraction => Mathf.Clamp01(Remaining / Definition.LifetimeFor(Rank));
        public float Angle { get; internal set; }
        public Vector2 Position { get; internal set; }
        public float Distance { get; internal set; }
        public float Flight { get; internal set; }
        public bool Held { get; internal set; }
        public bool Drifting => Location == ThoughtLocation.Floating && !Fading;
        public bool Approaching => Drifting || Location == ThoughtLocation.Traveling;
        public float Approach => Drifting ? Mathf.Clamp01(2 - Distance) : Flight;
        public float LooseAge { get; internal set; }
        public float LooseDuration(ThoughtSettings settings) =>
            Dissolving ? settings.dissolveDuration : settings.looseLifetime + settings.fadeDuration;
        public float Persistence(ThoughtSettings settings) => !Fading ? 1 :
            Mathf.Clamp01((LooseDuration(settings) - LooseAge) / (Dissolving ? settings.dissolveDuration : settings.fadeDuration));
        public bool Organized { get; internal set; }
        public float Pressure { get; internal set; }
        public bool Fading { get; internal set; }
        public bool Expelled { get; internal set; }
        public bool Dissolving { get; internal set; }
        public bool Kicked { get; private set; }
        public Vector2 KickOrigin { get; private set; }
        public float KickFlight { get; internal set; }
        internal void Launch(Vector2 origin)
        {
            Kicked = true;
            KickOrigin = origin;
        }
        public ThoughtToken Contender { get; internal set; }
        public float ArrivalAngle { get; private set; }
        public float Settling { get; private set; } = 1;
        public float Condensation => condensing ? Settling : 1;
        bool condensing;
        public ThoughtToken(int id, ThoughtActionDefinition definition, Vector2 position, float angle)
        {
            Id = id;
            Definition = definition;
            Position = position;
            Angle = Mathf.Repeat(angle, 360);
            RestoreDuration();
        }
        internal void BeginSettling(float fromAngle, bool fromSpirit)
        {
            ArrivalAngle = fromAngle;
            Settling = 0;
            condensing = fromSpirit;
        }
        internal void Settle(float progress) => Settling = Mathf.Min(1, Settling + progress);
        internal void Remain(bool fading)
        {
            Settling = 1;
            LooseAge = 0;
            Fading = fading;
            Expelled = false;
            Dissolving = false;
        }
        public void RestoreDuration() => Remaining = Definition.LifetimeFor(Rank);
        public void Wear(float amount)
        {
            amount = Mathf.Max(0, amount);
            while (amount >= Remaining && Location != ThoughtLocation.Gone)
            {
                amount -= Remaining;
                if (Rank == 1) { Remaining = 0; UsesRemaining = 0; Location = ThoughtLocation.Gone; return; }
                UsesRemaining = (Rank - 1) * UsesPerRank;
                RestoreDuration();
            }
            Remaining = Mathf.Max(0, Remaining - amount);
        }
        internal void Combine(ThoughtToken source, int maximumUses)
        {
            UsesRemaining = Mathf.Min(maximumUses, UsesWhenFused + source.UsesWhenFused);
            Fused = true;
            Pressure = 0;
            RestoreDuration();
        }
        internal void ConsumeUse()
        {
            UsesRemaining = Mathf.Max(0, UsesRemaining - 1);
            Remaining = Mathf.Min(Remaining, Definition.LifetimeFor(Rank));
            if (UsesRemaining == 0) Location = ThoughtLocation.Gone;
        }
    }
}
