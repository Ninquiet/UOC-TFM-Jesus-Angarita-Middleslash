using System;

namespace Aberracion
{
    internal sealed class FocusGoal : LessonGoal
    {
        const int RequiredHits = 3;
        public FocusGoal(StageLesson lesson) : base(lesson) { }
        public override bool IsMet => Lesson.stage.gate.IsOpen ||
            (Level.focus.IsEngaged(RequiredHits) && Array.IndexOf(Lesson.stage.enemies, Level.focus.Target) >= 0);
    }
}
