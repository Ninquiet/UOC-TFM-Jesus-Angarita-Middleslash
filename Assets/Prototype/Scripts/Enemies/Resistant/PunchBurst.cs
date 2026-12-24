using UnityEngine;

namespace Aberracion
{
    internal sealed class PunchBurst
    {
        readonly EnemyTaskPunch punch;
        bool impactResolved;
        public int Index { get; private set; }

        public PunchBurst(EnemyTaskPunch fists) => punch = fists;

        public void Restart()
        {
            Index = 0;
            impactResolved = false;
        }

        public void Next()
        {
            Index++;
            impactResolved = false;
        }

        public void Advance(float elapsed, float delta, float duration, float aimFraction, float range)
        {
            punch.TurnTowardTarget(Mathf.Min(delta, duration * aimFraction - (elapsed - delta)));
            if (impactResolved || elapsed < duration * punch.ImpactFraction) return;
            impactResolved = true;
            if (punch.TargetInRange(range)) punch.ResolveImpact(Index);
        }
    }
}
