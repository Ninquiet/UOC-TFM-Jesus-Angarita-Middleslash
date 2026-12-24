using UnityEngine;

namespace Aberracion
{
    internal sealed class DodgeState : CharacterActionState
    {
        CharacterDodge ability;
        Vector3 direction;
        public bool WithWeaponDrawn { get; private set; }
        public override CharacterActionPhase Phase => CharacterActionPhase.Dodging;
        public override float Duration(CharacterActionStateMachine actor) => Mathf.Max(.05f, ability.duration);
        public bool IsProtected(float progress) => ability && progress < ability.protectedFraction;
        public void Configure(CharacterDodge dodge, Vector3 intended, bool drawn)
        {
            ability = dodge;
            direction = Vector3.ProjectOnPlane(intended, Vector3.up).normalized;
            if (direction.sqrMagnitude < .01f) direction = dodge.actions.transform.forward;
            WithWeaponDrawn = drawn;
        }
        public override void Enter(CharacterActionStateMachine actor) => ability.StartCooldown();
        public override CharacterActionState Tick(CharacterActionStateMachine actor, CharacterActionInput input, float previousTime, float deltaTime)
        {
            float previous = Mathf.Clamp01(previousTime / Duration(actor));
            float step = Mathf.SmoothStep(0, 1, actor.PhaseProgress) - Mathf.SmoothStep(0, 1, previous);
            ability.motor.MoveBy(direction * ability.distance * step, deltaTime);
            if (actor.PhaseProgress < 1) return null;
            return WithWeaponDrawn ? (CharacterActionState)actor.Drawn : actor.Sheathed;
        }
    }
}
