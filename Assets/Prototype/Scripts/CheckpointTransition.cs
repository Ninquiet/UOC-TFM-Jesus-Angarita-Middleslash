using System.Collections;
using UnityEngine;

namespace Aberracion
{
    public sealed class CheckpointTransition : MonoBehaviour
    {
        public Camera view;
        public IsometricCamera follow;
        [Min(.1f)] public float fadeDuration = .55f;
        public bool IsRunning { get; private set; }
        readonly CheckpointOverlay overlay = new CheckpointOverlay();
        readonly EnemyPortrait portrait = new EnemyPortrait();

        public void ShowCompletion() => overlay.Message = "Nivel completado";
        public void ClearCompletion()
        {
            if (!IsRunning) overlay.Message = null;
        }

        public void Begin(StageProgression level, DamageableActor lostEnemy, bool playerFell)
        {
            if (IsRunning) return;
            IsRunning = true;
            if (lostEnemy)
            {
                portrait.Capture(lostEnemy);
                overlay.Message = "No hay llaves suficientes para continuar";
            }
            StartCoroutine(ReturnToCheckpoint(level, playerFell));
        }

        IEnumerator ReturnToCheckpoint(StageProgression level, bool playerFell)
        {
            var input = level.player.GetComponent<PrototypePlayer>();
            input.AcceptInput = false;
            foreach (var enemy in level.stages[level.CurrentStage].enemies)
                new EnemyActivities(enemy.gameObject).SetEnabled(false);
            var shot = new CheckpointCameraShot(view, follow);
            float delay = playerFell ? .9f : 2f;
            for (float t = 0; t < delay; t += Time.unscaledDeltaTime)
            {
                if (playerFell) shot.ZoomToward(level.player.transform, t / delay);
                yield return null;
            }
            yield return FadeTo(1);
            level.RestoreCheckpoint();
            input.AcceptInput = false;
            shot.RestoreAt(level.player.transform);
            overlay.Message = null;
            portrait.Dispose();
            yield return null;
            shot.ResumeFollowing();
            yield return FadeTo(0);
            input.AcceptInput = true;
            IsRunning = false;
        }

        IEnumerator FadeTo(float target)
        {
            float initial = overlay.Fade;
            for (float t = 0; t < fadeDuration; t += Time.unscaledDeltaTime)
            {
                overlay.Fade = Mathf.Lerp(initial, target, t / fadeDuration);
                yield return null;
            }
            overlay.Fade = target;
        }

        public void RenderOverlay() => overlay.Draw(portrait.Texture);
        void OnDestroy() => portrait.Dispose();
    }
}
