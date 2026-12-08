namespace Aberracion
{
    internal sealed class DyingState : CharacterActionState
    {
        public override CharacterActionPhase Phase => CharacterActionPhase.Dying;
        public override CharacterActionState Tick(CharacterActionStateMachine actor,
            CharacterActionInput input, float previousTime, float deltaTime) => null;
    }
}
