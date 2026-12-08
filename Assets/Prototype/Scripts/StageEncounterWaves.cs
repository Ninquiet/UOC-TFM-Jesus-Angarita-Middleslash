using UnityEngine;

namespace Aberracion
{
    public sealed class StageEncounterWaves : MonoBehaviour
    {
        public StageLesson lesson;
        public DamageableActor[] opening = new DamageableActor[0];
        public DamageableActor[] reinforcement = new DamageableActor[0];
        public bool ReinforcementsReleased { get; private set; }

        public void BeginAttempt()
        {
            ReinforcementsReleased = false;
            foreach (var enemy in opening) enemy.gameObject.SetActive(true);
            foreach (var enemy in reinforcement) enemy.gameObject.SetActive(false);
        }

        void Update()
        {
            if (!lesson.IsActive || ReinforcementsReleased) return;
            foreach (var enemy in opening) if (enemy.IsAlive) return;
            ReinforcementsReleased = true;
            foreach (var enemy in reinforcement)
            {
                enemy.gameObject.SetActive(true);
                FallBurst.Play(enemy.transform.position + Vector3.up * .5f);
            }
        }
    }
}
