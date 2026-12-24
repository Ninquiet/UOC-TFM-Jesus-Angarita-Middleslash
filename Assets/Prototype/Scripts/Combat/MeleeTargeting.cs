using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aberracion
{
    internal sealed class MeleeTargeting
    {
        readonly MeleeAttack attack;
        readonly Transform origin;
        readonly Collider[] nearby = new Collider[32];
        readonly List<DamageableActor> targets = new List<DamageableActor>(32);
        readonly List<DamageableActor> blocked = new List<DamageableActor>(8);

        public MeleeTargeting(MeleeAttack owner)
        {
            attack = owner;
            origin = owner.transform;
        }

        public IReadOnlyList<DamageableActor> Targets => targets;
        public IReadOnlyList<DamageableActor> Blocked => blocked;

        public void CollectSwept(List<Collider> contacts, HashSet<DamageableActor> struck)
        {
            targets.Clear();
            foreach (var contact in contacts)
            {
                var target = contact.GetComponentInParent<DamageableActor>();
                if (!target || !CanTarget(target) || !target.IsAlive || struck.Contains(target) ||
                    !target.CanBeHitFrom(origin.position) || targets.Contains(target))
                    continue;
                targets.Add(target);
            }
        }

        public void CollectInArc(float arc)
        {
            targets.Clear();
            blocked.Clear();
            Physics.SyncTransforms();
            Vector3 center = origin.position + Vector3.up;
            int count = Physics.OverlapSphereNonAlloc(center, attack.reach, nearby, Physics.AllLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                var actor = nearby[i].GetComponentInParent<DamageableActor>();
                if (!actor || actor.transform == origin || !CanTarget(actor) || !actor.IsAlive || !InArc(nearby[i], center, arc)) continue;
                var candidates = actor.CanBeHitFrom(origin.position) ? targets : blocked;
                if (!candidates.Contains(actor)) candidates.Add(actor);
            }
        }

        bool InArc(Collider body, Vector3 center, float arc)
        {
            float forward = Mathf.Clamp(Vector3.Dot(body.bounds.center - center, origin.forward), 0, attack.reach);
            Vector3 contact = body.ClosestPoint(center + origin.forward * forward) - center;
            contact.y = 0;
            return Vector3.Angle(origin.forward, contact) <= arc * .5f;
        }

        public DamageableActor Primary(DamageableActor preferred, bool favorFront)
        {
            if (preferred && targets.Contains(preferred) && IsInFront(preferred)) return preferred;
            bool ignoresProps = targets.Exists(target => target.team != CombatTeam.Prop);
            bool IsCandidate(DamageableActor target) => !ignoresProps || target.team != CombatTeam.Prop;
            var front = favorFront ? Closest(target => IsCandidate(target) && IsInFront(target)) : null;
            return front ? front : Closest(IsCandidate);
        }

        DamageableActor Closest(Predicate<DamageableActor> accepts)
        {
            DamageableActor closest = null;
            float shortest = float.PositiveInfinity;
            foreach (var target in targets)
            {
                float distance = OffsetTo(target).sqrMagnitude;
                if (distance >= shortest || !accepts(target)) continue;
                closest = target;
                shortest = distance;
            }
            return closest;
        }

        bool IsInFront(DamageableActor target) => Vector3.Angle(origin.forward, OffsetTo(target)) <= attack.arc * .5f;

        bool CanTarget(DamageableActor actor) => actor.team == attack.targetTeam ||
            (attack.targetTeam == CombatTeam.Enemy && actor.team == CombatTeam.Prop);

        Vector3 OffsetTo(DamageableActor target) => Vector3.ProjectOnPlane(target.transform.position - origin.position, Vector3.up);
    }
}
