using UnityEngine;

namespace Aberracion
{
    [DefaultExecutionOrder(50)]
    public sealed class ArenaFall : MonoBehaviour
    {
        public event System.Action Fallen;
        public bool IsFalling { get; private set; }
        public StageProgression progression;
        public CollapsingArena arena;
        public CharacterActionStateMachine player;
        public DamageableActor actor;
        ArenaActorLifecycle lifecycle;
        KnockdownLandingDamage landingDamage;
        float velocity;
        bool vanished;
        float fallAge;
        public void SetSpawn(Vector3 point) => lifecycle.SetSpawn(point);

        void Awake()
        {
            lifecycle = new ArenaActorLifecycle(transform, player);
            if (player) landingDamage = new KnockdownLandingDamage(player, arena);
        }

        void OnEnable() => actor.Restored += Restore;
        void OnDisable() => actor.Restored -= Restore;

        void LateUpdate()
        {
            if (player && progression && progression.Completed) return;
            if (IsFalling)
            {
                AdvanceFall();
                return;
            }
            bool missedLanding = player && player.Jump && player.Jump.HasPassedBelow(arena.SurfaceHeight);
            bool airborne = lifecycle.IsEnemyAirborne ||
                (player && player.Jump && player.Jump.IsAirborne && !missedLanding);
            if (!airborne && (missedLanding || !IsHeld()))
            {
                BeginFall();
                return;
            }
            landingDamage?.Tick();
        }

        bool IsHeld() => player ? arena.HoldsFeet(transform.position) : arena.Supports(transform.position);

        void BeginFall()
        {
            IsFalling = true;
            Fallen?.Invoke();
            actor.Defeat();
            if (player && player.Jump) velocity = Mathf.Max(0, -player.Jump.VerticalSpeed);
            lifecycle.BeginFall();
            if (player && progression) progression.PlayerFell();
        }

        void AdvanceFall()
        {
            fallAge += Time.deltaTime;
            if (!player && !vanished && fallAge > .7f)
            {
                vanished = true;
                lifecycle.Disappear();
            }
            if (transform.position.y < -25f) return;
            float delta = Time.deltaTime * (player ? 1f : arena.player.EncounterTimeScale);
            velocity += 15f * delta;
            transform.position += Vector3.down * velocity * delta;
        }

        void Restore()
        {
            IsFalling = false;
            vanished = false;
            fallAge = velocity = 0;
            landingDamage?.Reset();
            lifecycle.Restore();
        }
    }
}
