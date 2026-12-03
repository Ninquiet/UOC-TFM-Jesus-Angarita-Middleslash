namespace Aberracion
{
    internal sealed class FallingState : CharacterActionState
    {
        public override CharacterActionPhase Phase => CharacterActionPhase.Falling;
        public override CharacterActionState Tick(CharacterActionStateMachine actor,
            CharacterActionInput input, float previousTime, float deltaTime) => null;
    }
}
