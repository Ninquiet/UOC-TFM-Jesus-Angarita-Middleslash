namespace Aberracion
{
    internal sealed class JumpingState : CharacterActionState
    {
        public override CharacterActionPhase Phase => CharacterActionPhase.Jumping;
        public override CharacterActionState Tick(CharacterActionStateMachine actor, CharacterActionInput input,
            float previousTime, float deltaTime)
        {
            actor.FaceMovement(input.Movement);
            return actor.Jump.Advance(input, deltaTime) ? actor.Landing : null;
        }
    }
}
