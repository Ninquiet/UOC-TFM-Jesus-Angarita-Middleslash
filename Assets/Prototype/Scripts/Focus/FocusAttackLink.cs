using UnityEngine;

namespace Aberracion
{
    public sealed class FocusAttackLink : MonoBehaviour
    {
        public MeleeAttack attack;
        public FocusState focus;
        public bool applyDamageBonus = true;

        void OnEnable()
        {
            attack.DamageMultiplier = applyDamageBonus ? focus.DamageFor : null;
            attack.PreferredTarget = GetFocusTarget;
            attack.PrimaryHit += AddFocus;
        }

        void OnDisable()
        {
            attack.DamageMultiplier = null;
            attack.PreferredTarget = null;
            attack.PrimaryHit -= AddFocus;
        }

        DamageableActor GetFocusTarget() => focus.isActiveAndEnabled && !focus.IsExiting && focus.Progress > 0
            ? focus.Target : null;

        void AddFocus(DamageableActor target)
        {
            if(target.team==CombatTeam.Enemy) focus.Hit(target,Random.value);
        }
    }
}
