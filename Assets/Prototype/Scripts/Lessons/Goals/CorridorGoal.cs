namespace Aberracion
{
    internal sealed class CorridorGoal : LessonGoal
    {
        public CorridorGoal(StageLesson lesson) : base(lesson) { }
        public override bool IsMet => Lesson.corridor.IsComplete;
        public override bool LocksGate => true;
        public override bool RemembersMastery => true;
        public override void Begin(bool mastered) => Lesson.corridor.BeginAttempt(mastered);
    }
}
