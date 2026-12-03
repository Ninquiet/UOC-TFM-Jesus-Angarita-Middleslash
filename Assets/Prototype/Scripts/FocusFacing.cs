using UnityEngine;

namespace Aberracion
{
    public sealed class FocusFacing : MonoBehaviour
    {
        public CharacterActionStateMachine actions;
        public FocusState focus;
        public MeleeAttack attack;
        [Min(1)] public int hitsToTrack = 2;
        public DamageableActor TrackedTarget { get; private set; }
        DamageableActor candidate;
        int hits;

        void OnEnable() => attack.PrimaryHit += OnHit;
        void OnDisable()
        {
            attack.PrimaryHit -= OnHit;
            Clear();
        }
        void LateUpdate()
        {
            if (ShouldRelease()) Clear();
        }
        bool ShouldRelease() => actions.Phase == CharacterActionPhase.Sheathing ||
            actions.Phase == CharacterActionPhase.Sheathed || actions.IsKnockedDown ||
            actions.Phase == CharacterActionPhase.Falling || actions.Phase == CharacterActionPhase.Dying || focus.Progress <= 0 ||
            (TrackedTarget && (!TrackedTarget.IsAlive || focus.Target != TrackedTarget));

        void OnHit(DamageableActor target)
        {
            hits = candidate == target ? hits + 1 : 1;
            candidate = target;
            if (hits >= hitsToTrack) TrackedTarget = target;
        }
        public Vector3 DirectionFor(Vector3 movement)
        {
            if (ShouldRelease()) Clear();
            return TrackedTarget ? TrackedTarget.transform.position - actions.transform.position : movement;
        }
        void Clear()
        {
            TrackedTarget = null;
            candidate = null;
            hits = 0;
        }
    }
}
