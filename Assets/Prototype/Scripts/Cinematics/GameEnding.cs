using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Aberracion
{
    public sealed class GameEnding : MonoBehaviour
    {
        public StageProgression level;
        public IsometricCamera follow;
        public EndingCinematic cinematic;
        public CinematicFrame frame;
        public Behaviour[] hiddenInterfaces;
        public string title = "Title";
        [Min(1)] public float rest = 30;
        bool playing, leaving;
        float age;

        void OnEnable() => level.Finished += Begin;
        void OnDisable() => level.Finished -= Begin;

        void Begin()
        {
            if (playing) return;
            playing = true;
            var suspension = new OpeningSuspension(level, hiddenInterfaces);
            suspension.HoldEnemies();
            level.focus.ResetState();
            level.chaos.ResetProgress();
            Transform hero = level.player.transform;
            cinematic.performer.enabled = true;
            cinematic.Prepare(hero, new OpeningCamera(follow), level.arena);
            frame.ShowBars(true);
            StartCoroutine(cinematic.Play(ClearIslands));
        }

        void ClearIslands()
        {
            foreach (var stage in level.stages) stage.gameObject.SetActive(false);
        }

        void Update()
        {
            if (!playing || leaving) return;
            age += Time.unscaledDeltaTime;
            if (cinematic.card.IsShown) frame.ShowBars(false);
            if (age > rest || (cinematic.card.IsReadable ? AnyInput() : SkipRequested())) StartCoroutine(Leave());
        }

        static bool SkipRequested() => Keyboard.current is { } keyboard && (keyboard.spaceKey.wasPressedThisFrame ||
            keyboard.enterKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame);
        static bool AnyInput() => Keyboard.current is { } keyboard && keyboard.anyKey.wasPressedThisFrame ||
            Mouse.current is { } mouse && mouse.leftButton.wasPressedThisFrame;

        IEnumerator Leave()
        {
            leaving = true;
            yield return frame.FadeTo(1, .8f);
            yield return SceneManager.LoadSceneAsync(title);
        }
    }
}
