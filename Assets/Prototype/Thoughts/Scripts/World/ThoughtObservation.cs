using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtObservation : MonoBehaviour
    {
        public ThoughtSession session;
        [Min(0)] public float cooldown = .7f;
        float readyAt;
        public bool TryPerform(ThoughtActionKind action)
        {
            if (Time.time < readyAt) return false;
            var target = Closest(action);
            if (!target || !target.Perform(session.actions)) return false;
            readyAt = Time.time + cooldown;
            return true;
        }
        ThoughtTarget Closest(ThoughtActionKind action)
        {
            ThoughtTarget closest = null;
            float nearest = float.PositiveInfinity;
            foreach (var target in session.Targets)
            {
                if (target.action != action || !target.Available) continue;
                float distance = Vector3.Distance(session.actions.transform.position + Vector3.up, target.Point);
                if (distance > target.reach || distance >= nearest || !Visible(target)) continue;
                closest = target;
                nearest = distance;
            }
            return closest;
        }
        bool Visible(ThoughtTarget target) =>
            !Physics.Linecast(session.actions.transform.position + Vector3.up, target.Point, out var hit, Physics.AllLayers,
                QueryTriggerInteraction.Ignore) || hit.transform.IsChildOf(session.actions.transform) ||
            hit.transform.IsChildOf(target.transform) || target.transform.IsChildOf(hit.transform);
    }
}
