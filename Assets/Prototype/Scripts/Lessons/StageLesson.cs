using System;
using UnityEngine;

namespace Aberracion
{
    public enum StageLessonKind { Traversal, Keys, Timing, Focus, Calm, StoneRunner, Combination, SheatheAndRun, CorridorTraversal, Mind }

    public sealed class StageLesson : MonoBehaviour
    {
        public LevelStage stage;
        public StageLessonKind kind;
        public Bounds practiceArea;
        public Bounds landingArea;
        public Transform landingCheckpoint;
        public bool pauseCollapseUntilComplete = true;
        public bool suppressChaos;
        [Range(0, 1)] public float initialChaos;
        public StageEncounterWaves waves;
        public SheathingTrial sheathingTrial;
        public CorridorLesson corridor;
        public CalmLessonGuidance sanctuary;
        public event Action AttemptStarted;
        public event Action Completed;
        public bool IsComplete { get; private set; }
        public bool HasBegun { get; private set; }
        public bool IsActive => HasBegun && stage.progression.stages[stage.progression.CurrentStage] == stage &&
            !stage.progression.IsTransitioning && !stage.progression.Completed;
        bool mastered;
        LessonGoal goal;
        LessonGoal Goal => goal ??= LessonGoal.For(this);
        StageProgression Level => stage.progression;

        void OnEnable() => Goal.Attach();
        void OnDisable() => Goal.Detach();

        public void BeginAttempt()
        {
            HasBegun = true;
            IsComplete = Goal.RemembersMastery && mastered;
            Level.arena.CollapsePaused = pauseCollapseUntilComplete && !IsComplete;
            Level.chaos.calm.SetAvailable(Level.CalmIntroduced || Goal.TeachesCalm);
            Level.chaos.AccumulationPaused = suppressChaos || !Level.CalmIntroduced;
            if (!Level.CalmIntroduced) Level.chaos.ResetProgress();
            if (!Goal.TeachesCalm) Level.chaos.RaiseTo(initialChaos);
            stage.gate.SetLessonLock(!IsComplete && Goal.LocksGate);
            Goal.Begin(IsComplete);
            if (waves) waves.BeginAttempt();
            AttemptStarted?.Invoke();
        }

        void Update()
        {
            if (IsActive && !IsComplete && Goal.IsMet) Complete();
        }

        public void Achieve() { if (IsActive) Complete(); }

        void Complete()
        {
            if (IsComplete) return;
            IsComplete = true;
            if (Goal.TeachesCalm)
            {
                Level.IntroduceCalm();
                Level.chaos.AccumulationPaused = suppressChaos;
            }
            if (pauseCollapseUntilComplete)
            {
                Level.arena.CollapsePaused = false;
                Level.arena.ActivateArea(stage.collapseArea, stage.collapseInterval);
            }
            stage.gate.SetLessonLock(false);
            if (Goal.RemembersMastery && landingCheckpoint)
            {
                mastered = true;
                Level.player.GetComponent<ArenaFall>().SetSpawn(landingCheckpoint.position);
            }
            Completed?.Invoke();
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(practiceArea.center, practiceArea.size);
            if (kind != StageLessonKind.Traversal) return;
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(landingArea.center, landingArea.size);
        }
    }
}
