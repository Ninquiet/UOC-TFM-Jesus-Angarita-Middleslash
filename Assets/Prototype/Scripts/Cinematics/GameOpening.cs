using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aberracion
{
    [DefaultExecutionOrder(-450)]
    public sealed class GameOpening : MonoBehaviour
    {
        const int SettlingFrames = 3;
        enum Stage { Preparing, Playing, Leaving, Finished }

        public StageProgression level;
        public IsometricCamera follow;
        public OpeningCinematic cinematic;
        public CinematicFrame frame;
        public Behaviour[] hiddenInterfaces;

        static bool skipNext;
        Stage stage;
        OpeningSuspension suspension;
        OpeningCamera lens;

        public bool IsRunning => isActiveAndEnabled && stage != Stage.Finished;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetSession() => skipNext = false;
        public static void SkipNext() => skipNext = true;

        void Awake()
        {
            if (skipNext)
            {
                skipNext = false;
                gameObject.SetActive(false);
                return;
            }
            frame.Fade = 1;
            suspension = new OpeningSuspension(level, hiddenInterfaces);
        }

        IEnumerator Start()
        {
            Transform hero = level.player.transform;
            lens = new OpeningCamera(follow);
            cinematic.performer.enabled = true;
            cinematic.Prepare(hero, lens);
            cinematic.summoning.Prepare(hero, lens.View);
            for (int i = 0; i < SettlingFrames; i++) yield return null;
            suspension.HoldEnemies();
            stage = Stage.Playing;
            frame.ShowBars(true);
            StartCoroutine(frame.FadeTo(0, .35f));
            yield return cinematic.Play();
            Finish();
        }

        void Update()
        {
            if (stage != Stage.Playing) return;
            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame ||
                keyboard.escapeKey.wasPressedThisFrame)) StartCoroutine(Leave());
        }

        IEnumerator Leave()
        {
            stage = Stage.Leaving;
            frame.ShowBars(false);
            yield return frame.FadeTo(1, .25f);
            Finish();
        }

        public void Finish()
        {
            if (stage == Stage.Finished) return;
            stage = Stage.Finished;
            StopAllCoroutines();
            frame.ShowBars(false);
            cinematic.Finish();
            cinematic.performer.enabled = false;
            lens.Release();
            suspension.Release();
            StartCoroutine(frame.FadeTo(0, .35f));
        }
    }
}
