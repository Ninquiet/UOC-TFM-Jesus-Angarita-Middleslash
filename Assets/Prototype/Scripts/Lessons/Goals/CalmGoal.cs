namespace Aberracion
{
    internal sealed class CalmGoal : LessonGoal
    {
        bool practiceStarted;
        bool calmRestored;

        public CalmGoal(StageLesson lesson) : base(lesson) { }
        public override bool LocksGate => true;
        public override bool TeachesCalm => true;
        public override void Attach() => Level.chaos.Dissipated += OnCalmRestored;
        public override void Detach() => Level.chaos.Dissipated -= OnCalmRestored;
        public override void Begin(bool mastered) => practiceStarted = calmRestored = false;

        public override bool IsMet
        {
            get
            {
                if (!practiceStarted && Lesson.stage.collapseArea.Contains(PlayerPosition))
                {
                    practiceStarted = true;
                    Level.chaos.RaiseTo(Lesson.initialChaos);
                }
                return calmRestored || (Practicing && Level.chaos.calm.ChargeProgress >= .999f && Level.chaos.Progress <= .001f);
            }
        }

        bool Practicing => practiceStarted && (Lesson.sanctuary
            ? Lesson.sanctuary.Contains(PlayerPosition) : Lesson.practiceArea.Contains(PlayerPosition));

        void OnCalmRestored() => calmRestored |= Lesson.IsActive && Practicing;
    }
}
