using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtEmitter : MonoBehaviour
    {
        const float RetryDelay = .8f;
        public ThoughtSession session;
        public ThoughtActionDefinition definition;
        [Min(.1f)] public float cooldown = 4;
        [Min(1)] public int maximumOwned = 3;
        [Range(0, 360)] public float ownThoughtAngle = 180;
        [Tooltip("Una acción esencial no pierde probabilidad aunque domine otra familia.")]
        public bool essential;
        float waiting;
        void Awake() { if (!session) session = FindFirstObjectByType<ThoughtSession>(); }
        void OnEnable() => waiting = essential ? 0 : cooldown;
        void Update()
        {
            if (session && !session.Meditating) waiting -= Time.deltaTime * session.Momentum.Cadence(definition.category);
        }
        public bool TryEmit() => TryEmit(transform);
        public bool TryEmit(Transform source) => TryEmit(source.position, source == session.actions.transform);
        public bool TryEmit(Vector3 source, bool own)
        {
            if (!session || session.Blocked || session.Guided || session.Meditating || waiting > 0 ||
                session.Inventory.Count(definition) >= maximumOwned ||
                (session.CalmReached && definition.category == ThoughtCategory.Distraction)) return false;
            var camera = session.input.viewCamera;
            Vector3 origin = source + Vector3.up * 1.2f;
            Vector3 screen = camera.WorldToViewportPoint(origin);
            if (screen.z <= 0 || screen.x < 0 || screen.x > 1 || screen.y < 0 || screen.y > 1) return false;
            if (!essential && Random.value > session.Momentum.Likelihood(definition.category)) { waiting = RetryDelay; return false; }
            Vector3 player = camera.WorldToScreenPoint(session.actions.transform.position + Vector3.up);
            Vector3 start = camera.WorldToScreenPoint(origin);
            float angle = own ? ownThoughtAngle : Mathf.Atan2(start.y - player.y, start.x - player.x) * Mathf.Rad2Deg;
            if (session.Inventory.SpawnFromWorld(definition, origin, angle) == null) return false;
            waiting = cooldown;
            return true;
        }
    }
}
