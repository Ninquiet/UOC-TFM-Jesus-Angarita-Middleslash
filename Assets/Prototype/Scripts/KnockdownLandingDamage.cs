using UnityEngine;

namespace Aberracion
{
    internal sealed class KnockdownLandingDamage
    {
        readonly CharacterActionStateMachine player;
        readonly CollapsingArena arena;
        readonly PlayerCombatVitals vitals;
        bool wasKnockedDown;

        public KnockdownLandingDamage(CharacterActionStateMachine player, CollapsingArena arena)
        {
            this.player = player;
            this.arena = arena;
            vitals = player.GetComponent<PlayerCombatVitals>();
        }

        public void Tick()
        {
            bool landed = wasKnockedDown && player.Phase == CharacterActionPhase.GetUp;
            wasKnockedDown = player.Phase == CharacterActionPhase.Knockdown;
            if (landed) arena.DamageLanding(player.transform.position, vitals.LastAttacker);
        }

        public void Reset() => wasKnockedDown = false;
    }
}
