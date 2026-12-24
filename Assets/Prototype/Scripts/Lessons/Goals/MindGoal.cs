namespace Aberracion
{
    internal sealed class MindGoal : LessonGoal
    {
        public MindGoal(StageLesson lesson) : base(lesson) { }
        public override bool IsMet => false;
        public override bool LocksGate => true;
    }
}
