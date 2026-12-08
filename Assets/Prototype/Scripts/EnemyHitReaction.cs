using System;
using UnityEngine;

namespace Aberracion
{
    [DefaultExecutionOrder(-50)]
    public sealed class EnemyHitReaction : MonoBehaviour
    {
        public DamageableActor actor;
        public CharacterActionStateMachine player;
        [Min(0)] public float staggerDuration = 1f;
        [Min(0)] public float resistanceDuration = 2f;
        public bool IsStaggered => remainingStagger > 0;
        public bool IsResistant => !IsStaggered && remainingResistance > 0;
        public float RemainingStagger => remainingStagger;
        public float ActiveStaggerDuration { get; private set; }
        public event Action StaggerStarted;
        float remainingStagger;
        float remainingResistance;
        EnemyWeaknessWindow weakness;

        void Awake() => weakness = GetComponent<EnemyWeaknessWindow>();

        void OnEnable()
        {
            actor.Damaged += OnDamage;
            actor.Restored += ResetReaction;
        }
        void OnDisable()
        {
            actor.Damaged -= OnDamage;
            actor.Restored -= ResetReaction;
            ResetReaction();
        }
        void Update() => Tick(Time.deltaTime * (player ? player.EncounterTimeScale : 1f));

        public void Tick(float delta)
        {
            float staggerTime = Mathf.Min(remainingStagger, delta);
            remainingStagger -= staggerTime;
            remainingResistance = Mathf.Max(0, remainingResistance - (delta - staggerTime));
        }
        void OnDamage(float damage)
        {
            if (!actor.IsAlive)
                return;
            bool preciseHit = weakness && weakness.CanStun;
            if (!preciseHit && (IsStaggered || IsResistant)) return;
            ActiveStaggerDuration = preciseHit ? weakness.stunDuration : staggerDuration;
            remainingStagger = preciseHit ? remainingStagger + ActiveStaggerDuration : ActiveStaggerDuration;
            ActiveStaggerDuration = remainingStagger;
            if (preciseHit) weakness.ConsumeWindow();
            remainingResistance = resistanceDuration;
            if (IsStaggered) StaggerStarted?.Invoke();
        }
        void ResetReaction()
        {
            remainingStagger = 0;
            remainingResistance = 0;
            ActiveStaggerDuration = 0;
        }
    }
}
