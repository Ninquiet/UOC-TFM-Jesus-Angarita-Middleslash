using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ProximityThoughtStimulus : MonoBehaviour
    {
        public ThoughtEmitter emitter;
        [Tooltip("Vacío: el personaje de la sesión.")]
        public Transform observer;
        [Tooltip("Opcional: solo inspira mientras se pueda actuar sobre este objetivo.")]
        public ThoughtTarget target;
        [Min(.1f)] public float range = 6;
        public bool repeatWhileNearby = true;
        bool inside;
        void Start() { if (!observer && emitter.session) observer = emitter.session.actions.transform; }
        void Update()
        {
            if (!observer || (target && !target.Available)) { inside = false; return; }
            bool nearby = Vector3.Distance(transform.position, observer.position) <= range;
            if (nearby && (!inside || repeatWhileNearby)) emitter.TryEmit();
            inside = nearby;
        }
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}
