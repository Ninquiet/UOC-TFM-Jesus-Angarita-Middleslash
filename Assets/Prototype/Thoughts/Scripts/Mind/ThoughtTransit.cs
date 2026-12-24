using UnityEngine;

namespace Aberracion.Thoughts
{
    internal sealed class ThoughtTransit
    {
        const float ContentionStart = .55f;
        const float SteeringSpeed = 60;
        readonly ThoughtSettings settings;
        readonly ThoughtMomentum momentum;
        readonly ThoughtWheel wheel;

        public ThoughtTransit(ThoughtSettings configuration, ThoughtMomentum families, ThoughtWheel destination)
        {
            settings = configuration;
            momentum = families;
            wheel = destination;
        }

        public bool Fly(ThoughtToken token, float delta)
        {
            token.Flight += delta * momentum.FlightSpeed(token.Definition.category) / FlightDuration(token.Definition);
            token.Contender = ContenderFor(token);
            return token.Flight >= 1;
        }

        public bool Drift(ThoughtToken token, float delta)
        {
            if (token.Held) return false;
            token.Distance -= settings.driftSpeed * delta;
            token.Contender = ContenderFor(token);
            if (token.Contender != null) token.Angle = Mathf.MoveTowardsAngle(token.Angle, token.Contender.Angle, SteeringSpeed * delta);
            return token.Distance <= 1;
        }

        public ThoughtToken RivalOf(ThoughtToken token, float angle) =>
            token.Contender != null && token.Contender.Location == ThoughtLocation.Wheel ? token.Contender : wheel.Contested(angle);

        float FlightDuration(ThoughtActionDefinition definition) =>
            Mathf.Max(.1f, definition.flightDuration > 0 ? definition.flightDuration : settings.flightDuration);

        ThoughtToken ContenderFor(ThoughtToken token) =>
            token.Approach < ContentionStart || !wheel.IsFull ? null : RivalOf(token, token.Angle);
    }
}
