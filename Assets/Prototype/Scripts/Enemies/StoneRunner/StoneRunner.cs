using UnityEngine;

namespace Aberracion
{
    [RequireComponent(typeof(DamageableActor), typeof(CapsuleCollider))]
    [DefaultExecutionOrder(10)]
    public sealed class StoneRunner : MonoBehaviour, IEnemyActivity
    {
        public CharacterActionStateMachine player;
        public Collider arenaFloor;
        public Transform visual;

        public enum Phase { Running, Aiming, Recovering, Fleeing, Hit }
        const float FleeDistance = 3.5f;
        const float ThrowRange = 12f;
        [Min(.01f)] public float aimDuration = 1.033333f;
        [Min(.01f)] public float recoveryDuration = 1.5f;
        [Min(.01f)] public float hitDuration = .633333f;
        [Range(0, 1)] public float releaseFraction = .65f;
        [Min(0)] public float turnSpeed = 720f;
        public Phase CurrentPhase => phase;
        public bool IsAirborne => false;
        public void SetSimulationEnabled(bool active) => enabled = active;
        public float PhaseTime => elapsed;
        public float MovementSpeed => steps.Speed;
        public float HitReactionDuration => hitReaction ? hitReaction.ActiveStaggerDuration : hitDuration;

        DamageableActor actor;
        RunnerSteps steps;
        EnemyPatrolRoute route;
        StoneProjectile stone;
        Vector3 home;
        Quaternion spawnRotation;
        Phase phase;
        float elapsed;
        bool released;
        EnemyHitReaction hitReaction;
        EnemyGroundAwareness ground;

        void Awake()
        {
            actor = GetComponent<DamageableActor>();
            hitReaction = GetComponentInChildren<EnemyHitReaction>(true);
            steps = new RunnerSteps(GetComponent<CapsuleCollider>(), turnSpeed);
            home = transform.position;
            spawnRotation = transform.rotation;
            ground=GetComponentInChildren<EnemyGroundAwareness>(true);
            route = new EnemyPatrolRoute(home,ground);
        }

        void OnEnable()
        {
            if(actor.IsAlive) ResetRunner();
            if (hitReaction) hitReaction.StaggerStarted += OnStagger;
            actor.Restored += ResetRunner;
            actor.Damaged += OnHit;
        }

        void OnDisable()
        {
            if (hitReaction) hitReaction.StaggerStarted -= OnStagger;
            actor.Restored -= ResetRunner;
            actor.Damaged -= OnHit;
            ClearStone();
        }

        void Update()
        {
            if (!player || !actor.IsAlive) return;

            float deltaTime = Time.deltaTime * player.EncounterTimeScale;
            if (hitReaction && hitReaction.IsStaggered && phase != Phase.Hit) Enter(Phase.Hit);
            steps.Rest();
            elapsed += deltaTime;
            if(phase!=Phase.Hit && ground && ground.TryEscape(transform.position,4,4/Mathf.Max(.1f,RunSpeed),out var escape))
            {
                if(phase!=Phase.Running) Enter(Phase.Running);
                route.Clear();
                steps.Advance(escape.normalized, Mathf.Min(escape.magnitude, RunSpeed * deltaTime), RunSpeed, deltaTime);
                return;
            }
            Vector3 toPlayer = Vector3.ProjectOnPlane(player.transform.position - transform.position, Vector3.up);
            float distance = toPlayer.magnitude;
            if (distance < FleeDistance && phase != Phase.Fleeing && phase != Phase.Hit)
                Enter(Phase.Fleeing);
            else if (phase == Phase.Fleeing && distance > FleeDistance + .75f)
                Enter(Phase.Running);

            switch (phase)
            {
                case Phase.Fleeing:
                    steps.Flee(toPlayer, RunSpeed * deltaTime, deltaTime);
                    break;
                case Phase.Running:
                    RunToWaypoint(distance, deltaTime);
                    break;
                case Phase.Aiming:
                    steps.Face(toPlayer, deltaTime);
                    if (!released && elapsed >= aimDuration * releaseFraction)
                    {
                        released = true;
                        if (distance <= ThrowRange)
                            ThrowStone();
                    }
                    if (elapsed >= aimDuration)
                    {
                        Enter(Phase.Recovering);
                    }
                    break;
                case Phase.Recovering:
                    if (elapsed >= recoveryDuration)
                        Enter(Phase.Running);
                    break;
                case Phase.Hit:
                    if (hitReaction ? !hitReaction.IsStaggered : elapsed >= hitDuration)
                        Enter(Phase.Running);
                    break;
            }
        }

        void RunToWaypoint(float playerDistance, float deltaTime)
        {
            Vector3 offset = route.OffsetFrom(transform.position, 11f, arenaFloor,RunSpeed,aimDuration+recoveryDuration);
            float distance = offset.magnitude;
            if (distance <= .45f)
            {
                route.Clear();
                if (playerDistance <= ThrowRange)
                    Enter(Phase.Aiming);
                return;
            }

            float step = Mathf.Min(distance - .42f, RunSpeed * deltaTime);
            if (steps.Advance(offset.normalized, step, RunSpeed, deltaTime) < step * .2f)
                route.Clear();
        }

        float RunSpeed => player.Motor.speed * player.sheathedSpeedFactor * .8f;

        void ThrowStone()
        {
            ClearStone();
            Vector3 origin = transform.position + Vector3.up * .8f + transform.forward * .4f;
            Vector3 aim = player.transform.position + Vector3.up * .9f;
            stone = StoneProjectile.Launch(origin, aim, transform, player);
        }

        void ClearStone()
        {
            if (stone)
                Destroy(stone.gameObject);
        }

        void ResetRunner()
        {
            ClearStone();
            if(ground) ground.ResetPlan();
            transform.SetPositionAndRotation(home, spawnRotation);
            Enter(Phase.Running);
        }

        void Enter(Phase next)
        {
            phase = next;
            elapsed = 0;
            released = false;
            if (next == Phase.Running)
                route.Clear();
        }

        void OnStagger() => Enter(Phase.Hit);
        void OnHit(float damage)
        {
            if (!hitReaction) OnStagger();
        }
    }
}
