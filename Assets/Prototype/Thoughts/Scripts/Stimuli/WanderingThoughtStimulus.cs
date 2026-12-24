using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class WanderingThoughtStimulus : MonoBehaviour
    {
        public ThoughtSession session;
        public ThoughtEmitter emitter;
        [Min(1)] public float minimumInterval = 18;
        [Min(1)] public float maximumInterval = 34;
        [Min(.1f)] public float safeDistance = 7;
        float remaining;
        void OnEnable() => Rest();
        void Rest() => remaining = Random.Range(minimumInterval, Mathf.Max(minimumInterval, maximumInterval));
        void Update()
        {
            if (session.Blocked || session.Meditating) return;
            remaining -= Time.deltaTime;
            if (remaining > 0) return;
            Rest();
            if (!ThoughtSurroundings.EnemyNearby(session.actions.transform.position, safeDistance))
                emitter.TryEmit(session.actions.transform);
        }
    }
}
