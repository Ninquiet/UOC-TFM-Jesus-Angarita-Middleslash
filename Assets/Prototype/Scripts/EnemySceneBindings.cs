using UnityEngine;

namespace Aberracion
{
    [DefaultExecutionOrder(-100)]
    public sealed class EnemySceneBindings : MonoBehaviour
    {
        void Awake()
        {
            var stage = GetComponentInParent<LevelStage>();
            if (!stage || !stage.progression)
                throw new System.InvalidOperationException("Enemy prefabs require a configured LevelStage parent.");
            Configure(stage);
        }

        public void Configure(LevelStage stage)
        {
            var level = stage.progression;
            var fall = GetComponent<ArenaFall>();
            fall.actor = GetComponent<DamageableActor>();
            fall.arena = level.arena;
            fall.progression = level;
            var reaction = GetComponentInChildren<EnemyHitReaction>(true);
            if (reaction) reaction.player = level.player;
            var punch = GetComponent<EnemyTaskPunch>();
            if (punch) punch.target = level.player.GetComponent<DamageableActor>();
            var brain = GetComponent<EnemyTaskBrain>();
            if (brain) brain.patrolFloor = stage.patrolFloor;
            var runner = GetComponent<StoneRunner>();
            if (runner)
            {
                runner.player = level.player;
                runner.arenaFloor = stage.patrolFloor;
            }
            var feedback = GetComponentInChildren<TargetHitVisual>(true);
            if (feedback) feedback.focus = level.focus;
            var numbers = GetComponentInChildren<FloatingDamageNumbers>(true);
            if (numbers) numbers.viewCamera = level.transition.view;
            var key = GetComponentInChildren<EnemyKey>(true);
            if (key)
            {
                key.gate = stage.gate;
                key.progression = level;
            }
        }
    }
}

