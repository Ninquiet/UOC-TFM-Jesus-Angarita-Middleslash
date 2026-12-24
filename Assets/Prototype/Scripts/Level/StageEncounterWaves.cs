using System.Collections;
using UnityEngine;

namespace Aberracion
{
    public sealed class StageEncounterWaves : MonoBehaviour
    {
        public StageLesson lesson;
        public DamageableActor[] opening = new DamageableActor[0];
        public DamageableActor[] reinforcement = new DamageableActor[0];
        [Min(1)] public float arrivalHeight = 28;
        [Min(.1f)] public float arrivalDuration = .9f;
        [Tooltip("Respiro antes de que caiga cada refuerzo.")]
        [Min(0)] public float respite = 3;
        int released;
        float rest;
        public bool ReinforcementsReleased => released >= reinforcement.Length;

        public void HoldReinforcements()
        {
            foreach (var enemy in reinforcement) enemy.gameObject.SetActive(false);
        }

        public void BeginAttempt()
        {
            StopAllCoroutines();
            released = 0;
            rest = 0;
            foreach (var enemy in opening) enemy.gameObject.SetActive(true);
            HoldReinforcements();
        }

        void Update()
        {
            if (!lesson.IsActive || ReinforcementsReleased) return;
            if (AnyoneStanding()) { rest = 0; return; }
            rest += Time.deltaTime;
            if (rest < respite) return;
            rest = 0;
            StartCoroutine(FallFromSky(reinforcement[released++]));
        }

        bool AnyoneStanding()
        {
            foreach (var enemy in opening) if (enemy.IsAlive) return true;
            for (int i = 0; i < released; i++) if (reinforcement[i].IsAlive) return true;
            return false;
        }

        IEnumerator FallFromSky(DamageableActor enemy)
        {
            Vector3 ground = enemy.transform.position;
            enemy.transform.position = ground + Vector3.up * arrivalHeight;
            enemy.gameObject.SetActive(true);
            var activities = new EnemyActivities(enemy.gameObject);
            activities.SetEnabled(false);
            for (float time = 0; time < arrivalDuration; time += Time.deltaTime)
            {
                float progress = time / arrivalDuration;
                enemy.transform.position = ground + Vector3.up * (arrivalHeight * (1 - progress * progress));
                yield return null;
            }
            enemy.transform.position = ground;
            FallBurst.Play(ground + Vector3.up * .3f);
            activities.SetEnabled(true);
        }
    }
}
