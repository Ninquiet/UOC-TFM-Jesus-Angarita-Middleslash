namespace Aberracion
{
    internal sealed class LandingState : CharacterActionState
    {
        public override CharacterActionPhase Phase => CharacterActionPhase.Landing;
        public override float Duration(CharacterActionStateMachine actor) => actor.Jump.landingDuration;
        public override CharacterActionState Tick(CharacterActionStateMachine actor, CharacterActionInput input,
            float previousTime, float deltaTime)
        {
            actor.Move(input.Movement, deltaTime, .5f * (actor.Jump.WithWeaponDrawn ? actor.drawnSpeedFactor : actor.sheathedSpeedFactor));
            return actor.Elapsed >= Duration(actor) ? (actor.Jump.WithWeaponDrawn ? actor.Drawn : actor.Sheathed) : null;
        }
    }
}
