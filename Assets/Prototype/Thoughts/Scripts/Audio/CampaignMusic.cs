using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class CampaignMusic : MonoBehaviour
    {
        const float DangerCheckInterval = .25f;
        public MusicLoop music;
        public ThoughtSession session;
        public ThoughtInteraction interaction;
        public PauseMenu pause;
        [Min(1)] public float dangerDistance = 13;
        [Range(0, 1)] public float pausedVolume = .35f;
        [Range(0, 1)] public float beatDuringCalm = .25f;
        float nextCheck;
        bool inDanger;

        void Update()
        {
            if (Time.unscaledTime >= nextCheck)
            {
                nextCheck = Time.unscaledTime + DangerCheckInterval;
                inDanger = FindDanger();
            }
            float serenity = interaction.Reviewing ? 1 : session.calm.ChargeProgress;
            music.Blend(MusicLayer.Mind, serenity);
            music.Blend(MusicLayer.Beat, Mathf.Lerp(1, beatDuringCalm, serenity));
            music.Blend(MusicLayer.Fight, inDanger ? 1 - serenity : 0);
            music.Attenuation = pause && pause.IsOpen ? pausedVolume : 1;
        }

        bool FindDanger()
        {
            var level = session.progression;
            if (!level || session.Blocked) return false;
            Vector3 hero = session.actions.transform.position;
            foreach (var enemy in level.stages[level.CurrentStage].enemies)
                if (enemy.isActiveAndEnabled && enemy.IsAlive && Vector3.Distance(enemy.transform.position, hero) < dangerDistance &&
                    (enemy.TryGetComponent<EnemyTaskBrain>(out _) || enemy.TryGetComponent<StoneRunner>(out _))) return true;
            return false;
        }
    }
}
