using UnityEngine;

namespace Aberracion
{
    public sealed class PlayerCombatVitals : MonoBehaviour
    {
        public DamageableActor actor;
        public CharacterActionStateMachine actions;
        public bool IsInvulnerable => actions.IsInvulnerable;
        public float HitPulse { get; private set; }
        public Collider LastAttacker { get; private set; }
        FocusState focus;

        void Awake() => focus = GetComponentInChildren<FocusState>();

        void OnEnable()
        {
            actor.Damaged += OnHit;
            actor.Restored += OnRestored;
        }

        void OnDisable()
        {
            actor.Damaged -= OnHit;
            actor.Restored -= OnRestored;
        }

        void Update() => HitPulse = Mathf.MoveTowards(HitPulse, 0, Time.deltaTime * 3);

        public void ReceivePunch(float damage, Vector3 source, Collider attacker = null)
        {
            if (IsInvulnerable || !actor.IsAlive)
                return;

            HitPulse = 1;
            LastAttacker = attacker;
            if (focus) focus.ResetState();
            actions.KnockDownFrom(source, true);
        }

        void OnHit(float damage) => HitPulse = 1;

        void OnRestored()
        {
            HitPulse = 0;
            LastAttacker = null;
            actions.ResetKnockdown();
        }
    }
}
