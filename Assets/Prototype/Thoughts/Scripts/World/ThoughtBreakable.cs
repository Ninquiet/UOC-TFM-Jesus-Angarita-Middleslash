namespace Aberracion.Thoughts
{
    public sealed class ThoughtBreakable : ThoughtTarget
    {
        public DamageableActor actor;
        public override bool Available => actor.IsAlive;
        public override bool Perform(CharacterActionStateMachine performer)
        {
            Face(performer, transform.position);
            return performer.RequestAttack();
        }
    }
}
