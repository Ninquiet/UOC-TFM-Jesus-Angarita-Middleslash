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
        public float MovementSpeed { get; private set; }
        public float HitReactionDuration => hitReaction ? hitReaction.ActiveStaggerDuration : hitDuration;

        DamageableActor actor;
        CapsuleTravel travel;
        EnemyPatrolRoute route;
        StoneProjectile stone;
        Vector3 home;
        Quaternion spawnRotation;
        Phase phase;
        float elapsed;
        bool released;
        StoneRunnerRig rig;
        EnemyHitReaction hitReaction;
        EnemyGroundAwareness ground;

        void Awake()
        {
            actor = GetComponent<DamageableActor>();
            hitReaction = GetComponentInChildren<EnemyHitReaction>(true);
            travel = new CapsuleTravel(GetComponent<CapsuleCollider>());
            home = transform.position;
            spawnRotation = transform.rotation;
            ground=GetComponentInChildren<EnemyGroundAwareness>(true);
            route = new EnemyPatrolRoute(home,ground);
            rig = GetComponent<StoneRunnerRig>();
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
            if (!player || !actor.IsAlive)
            {
                SetPose(0, actor.IsAlive ? 1f : .45f);
                return;
            }

            float deltaTime = Time.deltaTime * player.EncounterTimeScale;
            if (hitReaction && hitReaction.IsStaggered && phase != Phase.Hit) Enter(Phase.Hit);
            MovementSpeed = 0;
            elapsed += deltaTime;
            if(phase!=Phase.Hit && ground && ground.TryEscape(transform.position,4,4/Mathf.Max(.1f,RunSpeed),out var escape))
            {
                if(phase!=Phase.Running) Enter(Phase.Running);
                route.Clear();
                Move(escape.normalized,Mathf.Min(escape.magnitude,RunSpeed*deltaTime));
                SetPose(12,1);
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
                    Flee(toPlayer, deltaTime);
                    break;
                case Phase.Running:
                    RunToWaypoint(distance, deltaTime);
                    break;
                case Phase.Aiming:
                    Face(toPlayer);
                    SetPose(-24f * Mathf.Clamp01(elapsed / aimDuration), 1f);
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
                    float remaining = 1f - Mathf.Clamp01(elapsed / recoveryDuration);
                    SetPose(28f * remaining, 1f - .2f * remaining);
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
            if (Move(offset.normalized, step) < step * .2f)
                route.Clear();
            SetPose(12f, 1f + .08f * Mathf.Sin(elapsed * 24f));
        }

        float RunSpeed => player.Motor.speed * player.sheathedSpeedFactor * .8f;

        void Flee(Vector3 toPlayer, float deltaTime)
        {
            Vector3 away = toPlayer.sqrMagnitude > .001f ? -toPlayer.normalized : transform.forward;
            float step = RunSpeed * deltaTime;
            Vector3 direction = away;
            float allowed = travel.Limit(transform.position, direction, step);
            if (allowed < step)
            {
                Vector3 side = Vector3.Cross(Vector3.up, away);
                float left = travel.Limit(transform.position, side, step);
                float right = travel.Limit(transform.position, -side, step);
                if (Mathf.Max(left, right) > allowed)
                {
                    direction = left >= right ? side : -side;
                    allowed = Mathf.Max(left, right);
                }
            }
            transform.position += direction * allowed;
            MovementSpeed = deltaTime > 0 ? allowed / deltaTime : 0;
            Face(direction);
            SetPose(16f, 1f + .1f * Mathf.Sin(elapsed * 27f));
        }

        float Move(Vector3 direction, float step)
        {
            float allowed = travel.Limit(transform.position, direction, step);
            transform.position += direction * allowed;
            MovementSpeed = step > 0 ? RunSpeed * allowed / step : 0;
            Face(direction);
            return allowed;
        }

        void Face(Vector3 direction)
        {
            if (direction.sqrMagnitude > .001f)
            {
                float delta = Time.deltaTime * (player ? player.EncounterTimeScale : 1f);
                transform.rotation = Quaternion.RotateTowards(transform.rotation,
                    Quaternion.LookRotation(direction), turnSpeed * delta);
            }
        }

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
            SetPose(0, 1f);
        }

        void Enter(Phase next)
        {
            phase = next;
            elapsed = 0;
            released = false;
            if (next == Phase.Running)
                route.Clear();
        }

        void SetPose(float pitch, float height)
        {
            if (rig || !visual)
                return;
            visual.localRotation = Quaternion.Euler(pitch, 0, 0);
            visual.localScale = new Vector3(.55f, .55f * height, .55f);
            visual.localPosition = Vector3.up * (.55f * height);
        }

        void OnStagger() => Enter(Phase.Hit);
        void OnHit(float damage)
        {
            if (!hitReaction) OnStagger();
        }
    }
}
