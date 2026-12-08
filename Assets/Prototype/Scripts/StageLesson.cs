using System;
using UnityEngine;

namespace Aberracion
{
    public enum StageLessonKind { Traversal, Keys, Timing, Focus, Calm, StoneRunner, Combination, SheatheAndRun, CorridorTraversal }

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
        public event Action AttemptStarted;
        public event Action Completed;
        public bool IsComplete { get; private set; }
        public bool HasBegun { get; private set; }
        public bool IsActive => HasBegun && stage.progression.stages[stage.progression.CurrentStage] == stage &&
            !stage.progression.IsTransitioning && !stage.progression.Completed;
        bool jumped;
        bool traversalMastered;
        bool practiceStarted;
        PlayerJump jump;
        EnemyHitReaction[] reactions;
        EnemyWeaknessWindow[] weaknesses;
        StageProgression Level => stage.progression;
        bool IsRouteLesson => kind == StageLessonKind.Traversal || kind == StageLessonKind.SheatheAndRun || kind == StageLessonKind.CorridorTraversal;

        void Awake()
        {
            jump = Level.player.GetComponentInChildren<PlayerJump>(true);
            reactions = new EnemyHitReaction[stage.enemies.Length];
            weaknesses = new EnemyWeaknessWindow[stage.enemies.Length];
            for (int i = 0; i < stage.enemies.Length; i++)
            {
                reactions[i] = stage.enemies[i].GetComponentInChildren<EnemyHitReaction>(true);
                weaknesses[i] = stage.enemies[i].GetComponentInChildren<EnemyWeaknessWindow>(true);
            }
        }

        void OnEnable()
        {
            Level.chaos.Dissipated += OnCalmRestored;
            jump.Started += OnJumpStarted;
            jump.Landed += OnJumpLanded;
        }

        void OnDisable()
        {
            Level.chaos.Dissipated -= OnCalmRestored;
            jump.Started -= OnJumpStarted;
            jump.Landed -= OnJumpLanded;
        }

        public void BeginAttempt()
        {
            HasBegun = true;
            jumped = false;
            practiceStarted = false;
            IsComplete = IsRouteLesson && traversalMastered;
            Level.arena.CollapsePaused = pauseCollapseUntilComplete && !IsComplete;
            Level.chaos.calm.SetAvailable(Level.CalmIntroduced || kind == StageLessonKind.Calm);
            Level.chaos.AccumulationPaused = suppressChaos || !Level.CalmIntroduced;
            if (!Level.CalmIntroduced) Level.chaos.ResetProgress();
            if (kind != StageLessonKind.Calm) Level.chaos.RaiseTo(initialChaos);
            stage.gate.SetLessonLock(!IsComplete && (IsRouteLesson || kind == StageLessonKind.Calm));
            if (sheathingTrial) sheathingTrial.BeginAttempt(IsComplete);
            if (corridor) corridor.BeginAttempt(IsComplete);
            if (waves) waves.BeginAttempt();
            AttemptStarted?.Invoke();
        }

        void Update()
        {
            if (!IsActive || IsComplete) return;
            switch (kind)
            {
                case StageLessonKind.CorridorTraversal:
                    if (corridor.IsComplete) Complete();
                    break;
                case StageLessonKind.SheatheAndRun:
                    if (sheathingTrial.IsComplete) Complete();
                    break;
                case StageLessonKind.Calm:
                    if (!practiceStarted && practiceArea.Contains(Level.player.transform.position))
                    {
                        practiceStarted = true;
                        Level.chaos.RaiseTo(initialChaos);
                    }
                    if (practiceStarted && Level.chaos.calm.ChargeProgress >= .999f && Level.chaos.Progress <= .001f) Complete();
                    break;
                case StageLessonKind.Traversal:
                    jumped |= Level.player.Jump && Level.player.Jump.IsAirborne;
                    if (jumped && landingArea.Contains(Level.player.transform.position) && !Level.player.Jump.IsAirborne)
                        Complete();
                    break;
                case StageLessonKind.Timing:
                    for (int i = 0; i < reactions.Length; i++)
                    {
                        var reaction = reactions[i];
                        var weakness = weaknesses[i];
                        if (reaction && weakness && reaction.IsStaggered && reaction.ActiveStaggerDuration >= weakness.stunDuration)
                        {
                            Complete();
                            break;
                        }
                    }
                    if (stage.gate.IsOpen) Complete();
                    break;
                case StageLessonKind.Focus:
                    if (Level.focus.IsEngaged(3) && Array.IndexOf(stage.enemies, Level.focus.Target) >= 0) Complete();
                    if (stage.gate.IsOpen) Complete();
                    break;
                case StageLessonKind.Keys:
                case StageLessonKind.StoneRunner:
                case StageLessonKind.Combination:
                    if (stage.gate.IsOpen) Complete();
                    break;
            }
        }

        void OnCalmRestored()
        {
            if (IsActive && kind == StageLessonKind.Calm && practiceStarted && practiceArea.Contains(Level.player.transform.position)) Complete();
        }

        void OnJumpStarted() { if (IsActive && kind == StageLessonKind.Traversal) jumped = true; }
        void OnJumpLanded()
        {
            if (IsActive && kind == StageLessonKind.Traversal && jumped && landingArea.Contains(Level.player.transform.position)) Complete();
        }

        void Complete()
        {
            if (IsComplete) return;
            IsComplete = true;
            if (kind == StageLessonKind.Calm)
            {
                Level.IntroduceCalm();
                Level.chaos.AccumulationPaused = suppressChaos;
            }
            if (pauseCollapseUntilComplete)
            {
                Level.arena.CollapsePaused = false;
                Level.arena.ActivateArea(stage.collapseArea);
            }
            stage.gate.SetLessonLock(false);
            if (IsRouteLesson && landingCheckpoint)
            {
                traversalMastered = true;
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
