using UnityEngine;

namespace Aberracion
{
    internal abstract class LessonGoal
    {
        protected readonly StageLesson Lesson;
        protected StageProgression Level => Lesson.stage.progression;
        protected Vector3 PlayerPosition => Level.player.transform.position;

        protected LessonGoal(StageLesson lesson) => Lesson = lesson;

        public abstract bool IsMet { get; }
        public virtual bool LocksGate => false;
        public virtual bool RemembersMastery => false;
        public virtual bool TeachesCalm => false;
        public virtual void Attach() { }
        public virtual void Detach() { }
        public virtual void Begin(bool mastered) { }

        public static LessonGoal For(StageLesson lesson) => lesson.kind switch
        {
            StageLessonKind.Mind => new MindGoal(lesson),
            StageLessonKind.Calm => new CalmGoal(lesson),
            StageLessonKind.Traversal => new TraversalGoal(lesson),
            StageLessonKind.SheatheAndRun => new SheathingGoal(lesson),
            StageLessonKind.CorridorTraversal => new CorridorGoal(lesson),
            StageLessonKind.Timing => new TimingGoal(lesson),
            StageLessonKind.Focus => new FocusGoal(lesson),
            _ => new GateGoal(lesson)
        };
    }
}
