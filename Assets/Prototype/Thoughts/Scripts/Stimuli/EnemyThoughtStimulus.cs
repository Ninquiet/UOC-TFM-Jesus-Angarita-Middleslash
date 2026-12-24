using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class EnemyThoughtStimulus : MonoBehaviour
    {
        public DamageableActor actor;
        public ThoughtSession observer;
        public ThoughtEmitter[] emitters;
        public Camera view;
        [Min(.1f)] public float awarenessRange = 12;
        public bool requireLineOfSight = true;
        [Min(.1f)] public float scanInterval = 1.8f;
        [Range(0, 1)] public float attackProbability = .8f;
        float nextScan;
        void Update()
        {
            if (Time.time < nextScan || observer.Blocked || !actor.IsAlive) return;
            nextScan = Time.time + scanInterval;
            if (Vector3.Distance(actor.transform.position, observer.actions.transform.position) > awarenessRange) return;
            Vector3 point = view.WorldToViewportPoint(actor.transform.position + Vector3.up);
            if (point.z <= 0 || point.x < 0 || point.x > 1 || point.y < 0 || point.y > 1) return;
            Vector3 from = observer.actions.transform.position + Vector3.up;
            if (requireLineOfSight && Physics.Linecast(from, actor.transform.position + Vector3.up,
                out var hit, Physics.AllLayers, QueryTriggerInteraction.Ignore) && !hit.transform.IsChildOf(actor.transform)) return;
            if (emitters == null || emitters.Length == 0) return;
            int index = emitters.Length == 1 || Random.value < attackProbability ? 0 : 1;
            emitters[index].TryEmit();
        }
    }
}
