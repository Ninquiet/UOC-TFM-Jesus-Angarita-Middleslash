using UnityEngine;

namespace Aberracion.Thoughts
{
    public abstract class ThoughtTarget : MonoBehaviour
    {
        public ThoughtSession session;
        public ThoughtActionKind action = ThoughtActionKind.Observe;
        [Min(.1f)] public float reach = 8;
        public abstract bool Available { get; }
        public virtual Vector3 Point => transform.position + Vector3.up;
        public abstract bool Perform(CharacterActionStateMachine performer);
        protected virtual void Awake() { if (!session) session = FindFirstObjectByType<ThoughtSession>(); }
        protected virtual void OnEnable() { if (session) session.Targets.Add(this); }
        protected virtual void OnDisable() { if (session) session.Targets.Remove(this); }
        protected static void Face(CharacterActionStateMachine performer, Vector3 point) =>
            performer.Motor.Face(point - performer.transform.position);
    }
}
