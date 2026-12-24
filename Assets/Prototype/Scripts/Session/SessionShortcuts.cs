using UnityEngine;
using UnityEngine.InputSystem;

namespace Aberracion
{
    public sealed class SessionShortcuts : MonoBehaviour
    {
        public FocusState focus;
        public DamageableActor playerHealth;
        public DamageableActor[] enemies;
        public SessionTelemetry telemetry;
        public FocusCorridor corridor;
        public CollapsingArena arena;
        public StageProgression progression;

        public PauseMenu pause;

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || (pause && pause.IsOpen))
                return;

            if (keyboard.f2Key.wasPressedThisFrame)
                telemetry.recording = !telemetry.recording;
            if (keyboard.f3Key.wasPressedThisFrame)
                corridor.Visible = !corridor.Visible;
            if (keyboard.f4Key.wasPressedThisFrame)
                AudioListener.volume = AudioListener.volume > 0 ? 0 : 1;
        }
    }
}
