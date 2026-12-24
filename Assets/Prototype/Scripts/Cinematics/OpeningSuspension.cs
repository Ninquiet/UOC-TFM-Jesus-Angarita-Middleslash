using System.Collections.Generic;
using UnityEngine;

namespace Aberracion
{
    internal sealed class OpeningSuspension
    {
        readonly StageProgression level;
        readonly PrototypePlayer input;
        readonly List<Behaviour> paused = new List<Behaviour>();
        readonly List<EnemyActivities> enemies = new List<EnemyActivities>();

        public OpeningSuspension(StageProgression level, IEnumerable<Behaviour> interfaces)
        {
            this.level = level;
            input = level.player.GetComponent<PrototypePlayer>();
            input.AcceptInput = false;
            level.Suspended = true;
            foreach (var view in interfaces) Pause(view);
            Pause(level.arena);
        }

        void Pause(Behaviour behaviour)
        {
            if (!behaviour.enabled) return;
            behaviour.enabled = false;
            paused.Add(behaviour);
        }

        public void HoldEnemies()
        {
            foreach (var enemy in level.stages[level.CurrentStage].enemies)
            {
                var activities = new EnemyActivities(enemy.gameObject);
                activities.SetEnabled(false);
                enemies.Add(activities);
            }
        }

        public void Release()
        {
            foreach (var behaviour in paused) behaviour.enabled = true;
            foreach (var enemy in enemies) enemy.SetEnabled(true);
            level.Suspended = false;
            input.AcceptInput = true;
        }
    }
}
