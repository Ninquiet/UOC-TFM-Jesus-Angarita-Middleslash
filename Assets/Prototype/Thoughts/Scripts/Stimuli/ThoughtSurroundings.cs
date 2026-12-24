using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtSurroundings
    {
        public static bool EnemyNearby(Vector3 position, float distance)
        {
            foreach (var candidate in Physics.OverlapSphere(position, distance, Physics.AllLayers, QueryTriggerInteraction.Ignore))
            {
                var target = candidate.GetComponentInParent<DamageableActor>();
                if (target && target.team == CombatTeam.Enemy && target.IsAlive) return true;
            }
            return false;
        }
    }
}
