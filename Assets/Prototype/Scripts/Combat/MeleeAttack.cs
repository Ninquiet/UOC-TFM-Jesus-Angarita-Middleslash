using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aberracion
{
    [DisallowMultipleComponent]
    public sealed class MeleeAttack : MonoBehaviour
    {
        public CombatTeam targetTeam = CombatTeam.Enemy;
        [Min(.1f)] public float reach = 3f;
        [Min(0)] public float slashExtension = .7f;
        [Range(10, 180)] public float arc = 55f;
        [Min(0)] public float baseDamage = 25f;
        public float AimReach => reach + slashExtension;

        public Func<DamageableActor, float> DamageMultiplier { private get; set; }
        public Func<DamageableActor> PreferredTarget { private get; set; }
        public event Action Started;
        public event Action Finished;
        public event Action<DamageableActor, float> Hit;
        public event Action<DamageableActor> PrimaryHit;

        readonly HashSet<DamageableActor> struck = new HashSet<DamageableActor>();
        readonly List<Collider> sweptContacts = new List<Collider>();
        SwordHitSweep sweep;
        MeleeTargeting targeting;
        MeleeTargeting Targeting => targeting ??= new MeleeTargeting(this);
        bool focusHitReported;

        internal bool HasAnimatedBlade
        {
            get
            {
                sweep ??= new SwordHitSweep(GetComponentInParent<CharacterActionStateMachine>());
                return sweep.IsAvailable;
            }
        }

        internal void NotifyStarted()
        {
            struck.Clear();
            focusHitReported = false;
            if (HasAnimatedBlade) sweep.PrepareArc(slashExtension);
            Started?.Invoke();
        }
        internal SlashArc CurrentArc => sweep?.CurrentArc;
        void OnDestroy() => sweep?.Release();
        internal void NotifyFinished() => Finished?.Invoke();

        internal void ResolveBladeSweep(float from, float to, Vector3 startingPosition, float damageScale)
        {
            sweep.Collect(from, to, startingPosition, sweptContacts);
            Targeting.CollectSwept(sweptContacts, struck);
            DamageableActor primary = Targeting.Primary(PreferredTarget?.Invoke(), true);
            if (primary)
                ApplySweptHit(primary, damageScale);
            foreach (var target in Targeting.Targets)
                if (target != primary)
                    ApplySweptHit(target, damageScale);
        }

        void ApplySweptHit(DamageableActor target, float damageScale)
        {
            struck.Add(target);
            if (ApplyHit(target, damageScale) > 0 && !focusHitReported && target.team != CombatTeam.Prop)
            {
                focusHitReported = true;
                PrimaryHit?.Invoke(target);
            }
        }

        public DamageableActor ResolveImpact(float damageScale = 1f, float? attackArc = null, bool hitMultiple = false, bool reportBlocked = true)
        {
            if (!isActiveAndEnabled)
                return null;

            Targeting.CollectInArc(attackArc ?? arc);
            DamageableActor primary = Targeting.Primary(PreferredTarget?.Invoke(), hitMultiple);
            if (!primary)
            {
                if (reportBlocked)
                {
                    foreach (var blocked in Targeting.Blocked)
                        blocked.NotifyHitBlocked();
                }
                return null;
            }

            float primaryDamage = ApplyHit(primary, damageScale);
            if (hitMultiple)
            {
                foreach (var target in Targeting.Targets)
                {
                    if (target != primary)
                        ApplyHit(target, damageScale);
                }
            }

            if (primaryDamage > 0 && primary.team != CombatTeam.Prop)
                PrimaryHit?.Invoke(primary);

            return primary;
        }

        float ApplyHit(DamageableActor target, float damageScale)
        {
            float multiplier = target.team==CombatTeam.Prop?1f:DamageMultiplier?.Invoke(target) ?? 1f;
            float damage = target.ApplyDamage(baseDamage * damageScale * multiplier);
            if (damage > 0)
            {
                target.GetComponent<EnemyKnockback>()?.PushFrom(transform.position);
                Hit?.Invoke(target, damage);
            }
            return damage;
        }
    }
}
