using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtCharge
    {
        readonly ThoughtSettings settings;
        float held;
        public ThoughtToken Token { get; private set; }
        public int Capacity => Token != null && Token.Definition.chargeable ? Token.UsesRemaining : 0;
        public bool IsAvailable => Capacity > 1;
        float Loading => held / settings.chargeInterval;
        public int Loaded => IsAvailable ? Mathf.Min(Capacity, Mathf.FloorToInt(Loading)) : 0;
        public bool IsFull => IsAvailable && Loaded == Capacity;
        public float NextProgress => IsFull ? 0 : Mathf.Repeat(Loading, 1);
        public float SinceLoaded => Loaded == 0 ? float.PositiveInfinity : held - Loaded * settings.chargeInterval;
        public int Hits => Mathf.Max(1, Loaded);

        public ThoughtCharge(ThoughtSettings configuration) => settings = configuration;

        public void Tick(ThoughtToken selected, float delta)
        {
            if (selected != Token) held = 0;
            Token = selected;
            if (IsAvailable) held += delta;
        }

        public void Clear()
        {
            Token = null;
            held = 0;
        }
    }
}
