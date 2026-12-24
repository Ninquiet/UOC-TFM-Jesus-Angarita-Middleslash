namespace Aberracion
{
    internal sealed class GateGoal : LessonGoal
    {
        public GateGoal(StageLesson lesson) : base(lesson) { }
        public override bool IsMet => Lesson.stage.gate.IsOpen;
    }
}
