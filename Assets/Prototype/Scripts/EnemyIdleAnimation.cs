using UnityEngine;

namespace Aberracion
{
    public sealed class EnemyIdleAnimation : MonoBehaviour
    {
        public Animator animator;
        public DamageableActor actor;
        StageProgression level;

        void Awake() => level = GetComponentInParent<LevelStage>().progression;
        void Update() => animator.speed = actor.IsAlive ? level.player.EncounterTimeScale : 0;
        void OnEnable()
        {
            if (animator) animator.Play(0, 0, 0);
        }
    }
}
