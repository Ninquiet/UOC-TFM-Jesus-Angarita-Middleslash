using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtPointerAssist
    {
        const float LandingPause = .1f;
        readonly ThoughtSession session;
        readonly ThoughtUiLayout layout;
        ThoughtToken anchor;
        Vector2 pull;
        float landedAt;

        public ThoughtPointerAssist(ThoughtSession owner, ThoughtUiLayout positions)
        {
            session = owner;
            layout = positions;
        }

        public void Release() => anchor = null;

        public Vector2 Guide(Vector2 pointer, Vector2 step, ThoughtToken dragged)
        {
            if (anchor != null && !Attracts(anchor, dragged)) Release();
            if (anchor != null) return Hold(step);
            if (step == Vector2.zero) return pointer;
            var target = Ahead(pointer, step, dragged);
            if (target == null) return pointer + step;
            Vector2 destination = layout.Position(target);
            if (Vector2.Distance(pointer, destination) > step.magnitude) return Vector2.MoveTowards(pointer, destination, step.magnitude);
            anchor = target;
            pull = Vector2.zero;
            landedAt = Time.unscaledTime;
            return destination;
        }

        Vector2 Hold(Vector2 step)
        {
            Vector2 position = layout.Position(anchor);
            if (Time.unscaledTime - landedAt < LandingPause) return position;
            pull += step;
            if (pull.magnitude < session.settings.assistRelease * layout.Scale) return position;
            Release();
            return position + pull;
        }

        ThoughtToken Ahead(Vector2 pointer, Vector2 step, ThoughtToken dragged)
        {
            ThoughtToken nearest = null;
            float shortest = session.settings.assistRange * layout.Scale;
            foreach (var token in session.Inventory.Tokens)
            {
                if (!Attracts(token, dragged)) continue;
                Vector2 path = layout.Position(token) - pointer;
                if (path.magnitude >= shortest || Vector2.Angle(step, path) > session.settings.assistAngle) continue;
                nearest = token;
                shortest = path.magnitude;
            }
            return nearest;
        }

        bool Attracts(ThoughtToken token, ThoughtToken dragged)
        {
            if (dragged != null) return session.Inventory.Evaluate(token, dragged) == ThoughtMerge.Allowed;
            return !token.Kicked && !token.Dissolving && token.Location != ThoughtLocation.Gone && token.Location != ThoughtLocation.Traveling;
        }
    }
}
