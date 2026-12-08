using UnityEngine;

namespace Aberracion
{
    public sealed class PlayerDeath : MonoBehaviour
    {
        public DamageableActor actor;
        public CharacterActionStateMachine actions;
        public ArenaFall falling;
        public StageProgression progression;
        bool requested;
        void OnEnable()
        {
            actor.Damaged += CheckDeath;
            actor.Restored += ResetDeath;
        }
        void OnDisable()
        {
            actor.Damaged -= CheckDeath;
            actor.Restored -= ResetDeath;
        }
        void CheckDeath(float damage)
        {
            if (actor.IsAlive || falling.IsFalling || requested) return;
            requested = true;
            actions.BeginDying();
            progression.focus.ResetState();
            actions.GetComponent<PrototypePlayer>().AcceptInput = false;
            progression.PlayerDied();
        }
        void ResetDeath() => requested = false;
    }
}
