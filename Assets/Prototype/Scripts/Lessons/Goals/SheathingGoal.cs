namespace Aberracion
{
    internal sealed class SheathingGoal : LessonGoal
    {
        public SheathingGoal(StageLesson lesson) : base(lesson) { }
        public override bool IsMet => Lesson.sheathingTrial.IsComplete;
        public override bool LocksGate => true;
        public override bool RemembersMastery => true;
        public override void Begin(bool mastered) => Lesson.sheathingTrial.BeginAttempt(mastered);
    }
}
