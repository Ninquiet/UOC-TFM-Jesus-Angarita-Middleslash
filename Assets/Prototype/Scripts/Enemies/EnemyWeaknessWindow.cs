using UnityEngine;

namespace Aberracion
{
    public sealed class EnemyWeaknessWindow : MonoBehaviour
    {
        public DamageableActor actor;
        public EnemyHitReaction reaction;
        public EnemyTaskBrain resistant;
        public StoneRunner runner;
        [Min(0)] public float beforeAttackWindow = .2f;
        [Min(0)] public float recoveryWindow = .4f;
        [Min(.01f)] public float stunDuration = 3f;
        [Min(0)] public float hitGraceDuration = .12f;
        float graceRemaining;
        public bool CanStun => IsOpen || graceRemaining > 0;
        void Update() => Tick(Time.deltaTime * (reaction.player ? reaction.player.EncounterTimeScale : 1f));
        public void Tick(float delta) => graceRemaining = IsOpen ? hitGraceDuration : Mathf.Max(0, graceRemaining - delta);
        public void ConsumeWindow() => graceRemaining = 0;
        void OnEnable() => actor.Restored += ConsumeWindow;
        void OnDisable()
        {
            actor.Restored -= ConsumeWindow;
            graceRemaining = 0;
        }

        public bool IsOpen
        {
            get
            {
                if (!actor.IsAlive) return false;
                if (reaction.IsStaggered)
                    return reaction.RemainingStagger <= recoveryWindow;
                if (resistant)
                {
                    switch (resistant.Phase)
                    {
                        case EnemyTaskPhase.Windup:
                            return Before(resistant.Elapsed, resistant.windupDuration);
                        case EnemyTaskPhase.Exhausted:
                            return true;
                        case EnemyTaskPhase.Recovering:
                            return Recovering(resistant.Elapsed, resistant.recoveryDuration);
                    }
                }
                if (runner)
                {
                    if (runner.CurrentPhase == StoneRunner.Phase.Aiming)
                        return Before(runner.PhaseTime, runner.aimDuration * runner.releaseFraction);
                    if (runner.CurrentPhase == StoneRunner.Phase.Recovering)
                        return Recovering(runner.PhaseTime, runner.recoveryDuration);
                }
                return false;
            }
        }
        bool Before(float time, float attackTime) => beforeAttackWindow > 0 &&
            time >= Mathf.Max(0, attackTime - beforeAttackWindow) && time < attackTime;
        bool Recovering(float time, float duration) => recoveryWindow > 0 &&
            (time <= recoveryWindow || time >= duration - recoveryWindow);
    }
}
