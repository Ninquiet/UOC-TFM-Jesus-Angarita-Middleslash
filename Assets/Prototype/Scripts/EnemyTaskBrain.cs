using UnityEngine;

namespace Aberracion
{
    public enum EnemyTaskPhase { Idle, Windup, Punching, Exhausted, Staggered, Recovering, Defeated, Jumping, Patrolling, Turning, AttackPause }

    [RequireComponent(typeof(CapsuleCollider))]
    [DefaultExecutionOrder(10)]
    public sealed class EnemyTaskBrain : MonoBehaviour, IEnemyActivity
    {
        public DamageableActor actor;
        public EnemyTaskPunch punch;
        public Collider patrolFloor;
        [Min(0)] public float patrolRadius = 5f;
        [Min(0)] public float activationRange = 10f;
        [Min(0)] public float punchStartRange = 4.65f;
        [Min(.01f)] public float jumpInterval = 3f;
        [Range(0, 4)] public float jumpDistance = 4f;
        [Min(.01f)] public float jumpDuration = .72f;
        [Min(0)] public float jumpHeight = .85f;
        [Min(1)] public int punchesPerBurst = 4;
        [Min(.01f)] public float windupDuration = .45f;
        [Min(.01f)] public float punchDuration = .56f;
        [Min(.01f)] public float exhaustedDuration = 4.25f;
        [HideInInspector] public float recoveryAfterHit = 3f;
        [Min(.01f)] public float recoveryDuration = .58f;

        public EnemyTaskPhase Phase { get; private set; }
        public bool IsAirborne => Phase == EnemyTaskPhase.Jumping;
        public void SetSimulationEnabled(bool active) => enabled = active;
        public int PunchIndex { get; private set; }
        public float Elapsed { get; private set; }
        public float SimulationDelta => Time.deltaTime * (playerActions ? playerActions.EncounterTimeScale : 1f);

        [Range(0, .45f)] public float punchAimFraction = .30f;

        bool impactResolved;
        EnemyTaskJump jump;
        EnemyPatrolRoute patrol;
        float jumpCooldown;
        bool patrolJump;
        CharacterActionStateMachine playerActions;
        EnemyHitReaction hitReaction;
        EnemyGroundAwareness ground;

        float PunchRange => Mathf.Min(punchStartRange, activationRange);

        void Awake()
        {
            jump = new EnemyTaskJump(GetComponent<CapsuleCollider>());
            hitReaction = GetComponentInChildren<EnemyHitReaction>(true);
            ground=GetComponentInChildren<EnemyGroundAwareness>(true);
            patrol = new EnemyPatrolRoute(transform.position,ground);
            jumpCooldown = jumpInterval;
            if (punch.target)
                playerActions = punch.target.GetComponent<CharacterActionStateMachine>();
        }

        void OnEnable()
        {
            if(actor.IsAlive) ResetBurst();
            if (hitReaction) hitReaction.StaggerStarted += OnStagger;
            actor.Damaged += OnHit;
            actor.Restored += ResetBurst;
        }

        void OnDisable()
        {
            if (hitReaction) hitReaction.StaggerStarted -= OnStagger;
            actor.Damaged -= OnHit;
            actor.Restored -= ResetBurst;
            if (Phase == EnemyTaskPhase.Jumping)
                ResetBurst();
        }

        void Update() => Tick(SimulationDelta);

        public void Tick(float deltaTime)
        {
            if (actor.IsAlive && hitReaction && hitReaction.IsStaggered && Phase != EnemyTaskPhase.Staggered)
                Enter(EnemyTaskPhase.Staggered);
            Elapsed += deltaTime;
            jumpCooldown = Mathf.Max(0, jumpCooldown - deltaTime);
            bool canEscape=Phase==EnemyTaskPhase.Idle || Phase==EnemyTaskPhase.Patrolling ||
                Phase==EnemyTaskPhase.Turning || Phase==EnemyTaskPhase.AttackPause;
            float reserve=punch.TargetInRange(PunchRange)?windupDuration+punchDuration*punchesPerBurst+exhaustedDuration+recoveryDuration:0;
            if(canEscape && ground && ground.TryEscape(transform.position,jumpDistance,jumpDuration,out var escape,reserve))
            {
                StartJump(escape,true);
                return;
            }
            switch (Phase)
            {
                case EnemyTaskPhase.Idle:
                case EnemyTaskPhase.Patrolling:
                    ChooseNextAction();
                    break;
                case EnemyTaskPhase.Jumping:
                    AdvanceJump(deltaTime);
                    break;
                case EnemyTaskPhase.Turning:
                    if (!punch.TargetInRange(activationRange))
                        Enter(EnemyTaskPhase.Idle);
                    else
                    {
                        punch.TurnTowardTarget(deltaTime);
                        if (punch.IsFacingTarget) Enter(EnemyTaskPhase.AttackPause);
                    }
                    break;
                case EnemyTaskPhase.AttackPause:
                    if (!punch.TargetInRange(activationRange))
                        Enter(EnemyTaskPhase.Idle);
                    else if (Elapsed >= punch.turnPauseDuration)
                        Enter(EnemyTaskPhase.Windup);
                    break;
                case EnemyTaskPhase.Windup:
                    if (!punch.TargetInRange(activationRange))
                    {
                        Enter(EnemyTaskPhase.Idle);
                        break;
                    }
                    if (Elapsed >= windupDuration)
                        StartPunch();
                    break;
                case EnemyTaskPhase.Punching:
                    AdvancePunch(deltaTime);
                    break;
                case EnemyTaskPhase.Exhausted:
                    if (Elapsed >= exhaustedDuration)
                        Enter(EnemyTaskPhase.Recovering);
                    break;
                case EnemyTaskPhase.Staggered:
                    if (hitReaction ? !hitReaction.IsStaggered : Elapsed >= recoveryAfterHit)
                        Enter(hitReaction ? EnemyTaskPhase.Idle : EnemyTaskPhase.Recovering);
                    break;
                case EnemyTaskPhase.Recovering:
                    if (Elapsed >= recoveryDuration)
                        Enter(EnemyTaskPhase.Idle);
                    break;
            }
        }

        void ChooseNextAction()
        {
            if (punch.TargetInRange(PunchRange))
            {
                patrol.Clear();
                PunchIndex = 0;
                Enter(EnemyTaskPhase.Turning);
                return;
            }

            bool pursuing = punch.TargetInRange(activationRange);
            var waitingPhase = pursuing ? EnemyTaskPhase.Idle : EnemyTaskPhase.Patrolling;
            if (Phase != waitingPhase)
                Enter(waitingPhase);
            if (jumpCooldown > 0 || jumpDistance <= 0)
                return;

            if (pursuing)
            {
                patrol.Clear();
                Vector3 offset = punch.TargetOffset();
                float distance = Mathf.Clamp(offset.magnitude - PunchRange * .9f, 0, jumpDistance);
                StartJump(offset.normalized * distance, false);
            }
            else if (patrolRadius > 0)
            {
                Vector3 offset = patrol.OffsetFrom(transform.position, patrolRadius, patrolFloor);
                StartJump(Vector3.ClampMagnitude(offset, jumpDistance), true);
            }
        }

        void AdvancePunch(float deltaTime)
        {
            float aimTimeRemaining = punchDuration * punchAimFraction - (Elapsed - deltaTime);
            punch.TurnTowardTarget(Mathf.Min(deltaTime, aimTimeRemaining));

            if (!impactResolved && Elapsed >= punchDuration * punch.ImpactFraction)
            {
                impactResolved = true;
                if (punch.TargetInRange(activationRange))
                    punch.ResolveImpact(PunchIndex);
            }

            if (Elapsed < punchDuration)
                return;

            PunchIndex++;
            if (PunchIndex < punchesPerBurst && punch.TargetInRange(activationRange))
                StartPunch();
            else
                Enter(EnemyTaskPhase.Exhausted);
        }

        void StartJump(Vector3 displacement, bool isPatrolJump)
        {
            if (displacement.sqrMagnitude < .001f)
            {
                patrol.Clear();
                return;
            }
            jump.Begin(displacement,jumpDuration);
            patrolJump = isPatrolJump;
            jumpCooldown = jumpInterval;
            Enter(EnemyTaskPhase.Jumping);
        }

        void AdvanceJump(float deltaTime)
        {
            float duration = Mathf.Max(.01f, jumpDuration);
            jump.TurnTowardHeading(punch.turnSpeed * deltaTime);
            jump.Advance((Elapsed - deltaTime) / duration, Elapsed / duration, jumpHeight);
            if (Elapsed >= jumpDuration)
            {
                if (patrolJump && jump.WasBlocked)
                    patrol.Clear();
                Enter(patrolJump ? EnemyTaskPhase.Patrolling : EnemyTaskPhase.Idle);
            }
        }

        void StartPunch()
        {
            impactResolved = false;
            Enter(EnemyTaskPhase.Punching);
        }

        void OnStagger() => Enter(EnemyTaskPhase.Staggered);

        void OnHit(float damage)
        {
            if (!actor.IsAlive) Enter(EnemyTaskPhase.Defeated);
            else if (!hitReaction) OnStagger();
        }

        void ResetBurst()
        {
            PunchIndex = 0;
            impactResolved=false;
            patrolJump=false;
            patrol.Clear();
            if(ground) ground.ResetPlan();
            jumpCooldown = jumpInterval;
            Enter(EnemyTaskPhase.Idle);
        }

        void Enter(EnemyTaskPhase phase)
        {
            if (Phase == EnemyTaskPhase.Jumping)
                jump.Land();
            Phase = phase;
            Elapsed = 0;
        }

        void OnDrawGizmosSelected()
        {
            const int segments = 48;
            Vector3 center = transform.position;
            if (TryGetComponent(out CapsuleCollider capsule))
                center.y = capsule.bounds.min.y + .03f;
            Gizmos.color = new Color(1f, .65f, .2f);
            Vector3 previous = center + Vector3.right * activationRange;
            for (int i = 1; i <= segments; i++)
            {
                float angle = i * 2 * Mathf.PI / segments;
                Vector3 next = center + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * activationRange;
                Gizmos.DrawLine(previous, next);
                previous = next;
            }
        }
    }
}
