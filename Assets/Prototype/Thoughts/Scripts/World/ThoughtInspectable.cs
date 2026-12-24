using System;
using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtInspectable : ThoughtTarget
    {
        public string label = "Observado";
        public ThoughtEmitter inspiration;
        public ThoughtObservationMarker indicator;
        [Min(0)] public int energyReward = 1;
        [Min(.1f)] public float highlightSeconds = 2;
        [Min(0)] public float interestReturnsAfter;
        public event Action Observed;
        DamageableActor actor;
        bool rewarded;
        float highlightedUntil;
        float interestingAt;
        bool Present => !actor || actor.IsAlive;
        public override bool Available => Present && Time.time >= interestingAt;
        protected override void Awake()
        {
            base.Awake();
            actor = GetComponentInParent<DamageableActor>();
        }
        protected override void OnEnable()
        {
            base.OnEnable();
            if (session) session.Reset += ResetObservation;
        }
        protected override void OnDisable()
        {
            base.OnDisable();
            if (session) session.Reset -= ResetObservation;
        }
        public override bool Perform(CharacterActionStateMachine performer)
        {
            Face(performer, transform.position);
            highlightedUntil = Time.time + highlightSeconds;
            interestingAt = Time.time + interestReturnsAfter;
            Observed?.Invoke();
            if (inspiration) inspiration.TryEmit();
            if (!rewarded && energyReward > 0)
            {
                rewarded = true;
                session.ReleaseEnergy(energyReward, Point, label);
            }
            else session.Notify(label);
            return true;
        }
        void Update()
        {
            if (indicator) indicator.Opacity = !Present ? 0 : Time.time < highlightedUntil ? 1 : .12f;
        }
        void ResetObservation()
        {
            rewarded = false;
            highlightedUntil = interestingAt = 0;
        }
    }
}
