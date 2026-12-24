using UnityEngine;

namespace Aberracion
{
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class CharacterActionStateMachine : MonoBehaviour
    {
        [Min(0)] public float sheathedSpeedFactor = 1.4f;
        [Range(0, 1)] public float drawnSpeedFactor = .6f;
        [Min(.01f)] public float sheathingDuration = 1.5f;
        [Min(.01f)] public float drawWindupDuration = .18f;
        [Min(0)] public float aimCorrectionWindow = .20f;
        [Range(0, 90)] public float maxAimCorrection = 20f;

        [Min(1)] public float flurrySpeed = 2.6f;
        [Min(0)] public float flurryLinkDelay = .06f;

        [Min(0)] public float knockdownDistance = .75f;
        [Min(.01f)] public float fallDuration = .36f;
        [Min(.01f)] public float getUpDuration = .75f;

        [SerializeField] GreatswordMove[] combo =
        {
            new GreatswordMove("Vertical Cut", .35f, .08f, .65f, .30f, .25f, 55, .56f, false,
                new Vector3(-105, 0, 0), new Vector3(62, 0, 0)),
            new GreatswordMove("Rising Sweep", .23f, .13f, .72f, .30f, .32f, 150, .72f, true,
                new Vector3(32, -75, 0), new Vector3(-72, 68, 0)),
            new GreatswordMove("Heavy Finisher", .82f, .17f, .92f, 0, .42f, 65, 3.2f, false,
                new Vector3(-115, 0, 0), new Vector3(75, 0, 0))
        };

        internal readonly SheathedState Sheathed = new SheathedState();
        internal readonly DrawnState Drawn = new DrawnState();
        internal readonly WindupState Windup = new WindupState();
        internal readonly StrikeState Strike = new StrikeState();
        internal readonly AttackLinkState Link = new AttackLinkState();
        internal readonly RecoveryState Recovery = new RecoveryState();
        internal readonly SheathingState Sheathing = new SheathingState();

        internal readonly KnockdownState Knockdown = new KnockdownState();
        internal readonly GetUpState GetUp = new GetUpState();
        readonly FallingState falling = new FallingState();
        readonly DyingState dying = new DyingState();
        readonly JumpingState jumping = new JumpingState();
        readonly DodgeState dodging = new DodgeState();
        internal readonly LandingState Landing = new LandingState();
        public PlayerJump Jump { get; private set; }

        public void BeginFalling() => BeginFall(falling);
        public void BeginDying() => BeginFall(dying);
        void BeginFall(CharacterActionState state)
        {
            if (Jump) Jump.Cancel();
            Attack.NotifyFinished();
            if (calm) calm.ResetProgress();
            Combo.ClearQueue();
            ChangeState(state);
        }

        public void ResetAtCheckpoint()
        {
            if (Jump) Jump.Cancel();
            ChangeState(Sheathed);
        }

        CharacterActionState current;
        FocusFacing focusFacing;
        AttackAimAssist aimAssist;
        FocusAttackTempo attackTempo;
        AttackCombo sequence;
        AttackCombo Combo => sequence ??= new AttackCombo(combo);
        public float AttackSpeedMultiplier => Mathf.Max(attackTempo ? attackTempo.Multiplier : 1, Combo.IsFlurry ? flurrySpeed : 1);
        float elapsed;
        [SerializeField] Calm calm;
        [SerializeField] MeleeAttack attack;
        public float EncounterTimeScale => calm ? calm.Scale : 1f;
        public bool WeaponIsSheathed => current == Sheathed ||
            (current == dodging && !dodging.WithWeaponDrawn) ||
            ((current == jumping || current == Landing) && Jump && !Jump.WithWeaponDrawn);

        public GreatswordMove CurrentMove => Combo.Current;
        public int MoveIndex => Combo.Index;
        public bool IsKnockedDown => current == Knockdown || current == GetUp;
        public bool IsGetUpProtected => current == GetUp && elapsed < GetUp.Duration(this) * .5f;
        public bool IsInvulnerable => current == dying || current == falling || current == Knockdown || IsGetUpProtected ||
            (current == dodging && dodging.IsProtected(PhaseProgress));
        bool IsAttacking => current == Windup || current == Strike || current == Link || current == Recovery;
        public bool IsUnleashingFlurry => Combo.IsFlurry && (Combo.HasPendingHits || current == Windup || current == Strike);
        public bool CanUseFreeAction => current == Sheathed || current == Drawn;
        public bool IsDodgingWithWeaponDrawn => current == dodging && dodging.WithWeaponDrawn;

        public bool RequestAttack(int hits = 1)
        {
            bool canQueue = HasFollowUp && !AttackQueued && IsAttacking;
            if (!isActiveAndEnabled || (!CanUseFreeAction && !canQueue)) return false;
            Combo.Load(hits);
            if (canQueue) return true;
            Tick(new CharacterActionInput(Vector3.zero, transform.forward, true, false), 0);
            if (current != Windup) Combo.ClearFlurry();
            return current == Windup;
        }

        public bool RequestDodge(CharacterDodge ability, Vector3 direction)
        {
            if (!isActiveAndEnabled || !CanUseFreeAction || !ability || !ability.isActiveAndEnabled || !ability.IsReady) return false;
            dodging.Configure(ability, direction, current == Drawn);
            ChangeState(dodging);
            return true;
        }
        public bool RequestJump(Vector3 direction)
        {
            if (!isActiveAndEnabled || !CanUseFreeAction || !Jump || !Jump.isActiveAndEnabled || !Motor.IsGrounded) return false;
            Jump.Begin(direction, current == Drawn, true);
            ChangeState(jumping);
            return true;
        }
        public bool RequestSheathe()
        {
            if (!isActiveAndEnabled || current != Drawn) return false;
            ChangeState(Sheathing);
            return true;
        }
        public bool RecoverWithWeaponDrawn { get; private set; }
        public bool IsDrawAttack => Combo.IsDrawAttack;
        public float WindupDuration => Combo.WindupDuration(drawWindupDuration);
        public bool HasFollowUp => Combo.HasFollowUp;
        internal bool AttackQueued => Combo.IsQueued;
        public float LinkDelay => Combo.LinkDelay(flurryLinkDelay);

        internal CharacterMotor Motor { get; private set; }
        internal MeleeAttack Attack { get; private set; }
        internal Transform Facing => transform;
        internal float Elapsed => elapsed;

        public CharacterActionPhase Phase => current?.Phase ?? CharacterActionPhase.Sheathed;
        public float PhaseProgress => current != null && current.Duration(this) > 0
            ? Mathf.Clamp01(elapsed / current.Duration(this))
            : 0;

        void Awake()
        {
            Motor = GetComponent<CharacterMotor>();
            focusFacing = GetComponentInChildren<FocusFacing>(true);
            aimAssist=GetComponentInChildren<AttackAimAssist>(true);
            attackTempo=GetComponentInChildren<FocusAttackTempo>(true);
            Jump = GetComponentInChildren<PlayerJump>(true);
            Attack = attack;
            if (!Attack)
            {
                Transform combat = transform.Find("Combat");
                Attack = combat ? combat.GetComponent<MeleeAttack>() : GetComponent<MeleeAttack>();
            }
            if (!calm)
                calm = GetComponentInChildren<Calm>();
        }

        void OnEnable() => ChangeState(Sheathed);

        void OnDisable()
        {
            if (Jump) Jump.Cancel();
            if (calm)
                calm.ResetProgress();
            if (IsAttacking)
                Attack.NotifyFinished();
        }

        public void Tick(CharacterActionInput input, float deltaTime)
        {
            if (!isActiveAndEnabled)
                return;

            if (Jump)
            {
                Jump.ReadInput(input, deltaTime);
                if ((current == Sheathed || current == Drawn) && Jump.CanStart)
                {
                    Jump.Begin(input.Movement, current == Drawn);
                    ChangeState(jumping);
                }
            }

            float previousTime = elapsed;
            bool attackMotion=current==Windup || current==Strike || current==Recovery;
            float stateDelta=deltaTime*(attackMotion?AttackSpeedMultiplier:1);
            elapsed += stateDelta;
            var next = current.Tick(this, input, previousTime, stateDelta);
            if (next != null)
                ChangeState(next);

            if (calm && calm.isActiveAndEnabled)
            {
                bool resting = (current == Sheathed || current == Drawn) &&
                    !input.AttackPressed && !input.SheathePressed &&
                    input.Movement.sqrMagnitude <= .01f && Motor.PlanarSpeed < .1f;
                calm.Tick(resting, deltaTime);
            }
        }

        public void KnockDownFrom(Vector3 source, bool survives)
        {
            if (!isActiveAndEnabled || IsInvulnerable)
                return;

            if (calm)
                calm.BreakOnHit();

            if (IsAttacking)
                Attack.NotifyFinished();

            if (current != GetUp)
                RecoverWithWeaponDrawn = !WeaponIsSheathed;
            Combo.ClearQueue();

            Vector3 away = Vector3.ProjectOnPlane(transform.position - source, Vector3.up);
            Vector3 direction = away.sqrMagnitude > .001f ? away.normalized : -transform.forward;
            Motor.Face(-direction);
            Knockdown.Configure(direction, survives);
            if (Jump) Jump.Cancel();
            ChangeState(Knockdown);
        }

        public void ResetKnockdown()
        {
            if (IsKnockedDown)
                ChangeState(Sheathed);
        }

        internal CharacterActionState StartAttack(Vector3 aim)
        {
            if (Combo.IsEmpty || !Attack || !Attack.isActiveAndEnabled)
                return null;

            Combo.Begin(WeaponIsSheathed);
            return AimAndSwing(aim);
        }

        internal void QueueAttack(CharacterActionInput input)
        {
            if (input.AttackPressed) Combo.Queue();
        }

        internal CharacterActionState ContinueAttack()
        {
            Combo.Advance();
            return AimAndSwing(Facing.forward);
        }

        CharacterActionState AimAndSwing(Vector3 aim)
        {
            Vector3 direction = focusFacing ? focusFacing.DirectionFor(aim) : aim;
            Motor.Face(aimAssist ? aimAssist.DirectionFor(direction) : direction);
            Attack.NotifyStarted();
            return Windup;
        }

        internal void Move(Vector3 direction, float deltaTime, float speedFactor)
        {
            Motor.Move(direction, deltaTime, speedFactor);
            FaceMovement(direction);
        }

        internal void FaceMovement(Vector3 direction) => Motor.Face(focusFacing ? focusFacing.DirectionFor(direction) : direction);

        void ChangeState(CharacterActionState next)
        {
            current?.Exit(this);
            current = next;
            elapsed = 0;
            if (!IsAttacking) Combo.ClearFlurry();
            current.Enter(this);
        }
    }
}

