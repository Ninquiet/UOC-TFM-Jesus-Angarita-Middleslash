using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Aberracion
{
    [DefaultExecutionOrder(-400)]
    public sealed class PauseMenu : MonoBehaviour
    {
        public bool IsOpen { get; private set; }

        void OnDisable() => SetOpen(false);

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) SetOpen(!IsOpen);
        }

        void SetOpen(bool open)
        {
            IsOpen = open;
            Time.timeScale = open ? 0 : 1;
            AudioListener.pause = open;
        }

        public void RestartLevel()
        {
            SetOpen(false);
            GameOpening.SkipNext();
            string level = SceneManager.GetActiveScene().path;
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(level, new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadScene(level);
#endif
        }

        public void ExitGame() => Quit();

        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
