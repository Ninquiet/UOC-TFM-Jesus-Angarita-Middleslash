using System;
using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtMomentum
    {
        static readonly int Categories = Enum.GetValues(typeof(ThoughtCategory)).Length;
        readonly ThoughtSettings settings;
        readonly float[] strength = new float[Categories];
        readonly float[] displayed = new float[Categories];
        readonly float[] surge = new float[Categories];
        float sustained;
        public ThoughtMomentum(ThoughtSettings configuration) => settings = configuration;
        public float Of(ThoughtCategory category) => displayed[(int)category];
        public float SurgeOf(ThoughtCategory category) => surge[(int)category];
        public float Rival(ThoughtCategory category)
        {
            float strongest = 0;
            for (int i = 0; i < Categories; i++) if (i != (int)category) strongest = Mathf.Max(strongest, displayed[i]);
            return strongest * (1 - Of(category));
        }
        public float Cadence(ThoughtCategory category) =>
            Mathf.Max(.2f, 1 + Of(category) * settings.momentumCadence - Rival(category) * settings.rivalSlowdown);
        public float Likelihood(ThoughtCategory category) => 1 - Rival(category) * settings.rivalSuppression;
        public float FlightSpeed(ThoughtCategory category) => 1 + Of(category) * settings.momentumFlight;
        public float Resistance(ThoughtCategory category) => Of(category) * settings.momentumResistance;
        public float Expansion(ThoughtCategory category) => 1 + Of(category) * settings.momentumExpansion;
        public void Reinforce(ThoughtCategory category)
        {
            for (int i = 0; i < Categories; i++)
                strength[i] = Mathf.Clamp01(strength[i] + (i == (int)category ? settings.momentumPerUse : -settings.rivalLossPerUse));
            surge[(int)category] = 1;
            sustained = settings.momentumHold;
        }
        public void Tick(float delta)
        {
            sustained -= delta;
            for (int i = 0; i < Categories; i++)
            {
                if (sustained <= 0) strength[i] = Mathf.MoveTowards(strength[i], 0, settings.momentumDecay * delta);
                displayed[i] = Mathf.MoveTowards(displayed[i], strength[i], delta * .7f);
                surge[i] = Mathf.MoveTowards(surge[i], 0, delta / Mathf.Max(.1f, settings.surgeDuration));
            }
        }
        public void Clear()
        {
            Array.Clear(strength, 0, Categories);
            Array.Clear(displayed, 0, Categories);
            Array.Clear(surge, 0, Categories);
        }
    }
}
