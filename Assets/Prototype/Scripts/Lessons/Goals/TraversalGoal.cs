namespace Aberracion
{
    internal sealed class TraversalGoal : LessonGoal
    {
        bool jumped;
        public TraversalGoal(StageLesson lesson) : base(lesson) { }
        public override bool LocksGate => true;
        public override bool RemembersMastery => true;
        public override void Begin(bool mastered) => jumped = false;

        public override bool IsMet
        {
            get
            {
                bool airborne = Level.player.Jump && Level.player.Jump.IsAirborne;
                jumped |= airborne;
                return jumped && !airborne && Lesson.landingArea.Contains(PlayerPosition);
            }
        }
    }
}
