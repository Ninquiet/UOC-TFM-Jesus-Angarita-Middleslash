using UnityEngine;

namespace Aberracion.Thoughts
{
    [DefaultExecutionOrder(-500)]
    public sealed class ThoughtSceneBindings : MonoBehaviour
    {
        public PrototypePlayer player;
        public StageProgression progression;
        public ThoughtSession session;
        public ThoughtActionExecutor executor;
        public ThoughtObservation observation;
        public ThoughtInteraction interaction;
        public SessionTelemetry telemetry;
        public PauseMenu pause;
        void Awake() => Configure();
        public void Configure()
        {
            var actions = player.GetComponent<CharacterActionStateMachine>();
            session.input = player;
            session.actions = actions;
            session.actor = player.GetComponent<DamageableActor>();
            session.calm = player.GetComponentInChildren<Calm>(true);
            session.focus = player.GetComponentInChildren<FocusState>(true);
            session.progression = progression;
            session.telemetry = telemetry;
            executor.actions = actions;
            executor.motor = player.GetComponent<CharacterMotor>();
            executor.dodge = player.GetComponentInChildren<CharacterDodge>(true);
            executor.sprint = player.GetComponentInChildren<CharacterSprint>(true);
            observation.session = session;
            interaction.pause = pause;
            interaction.view = player.viewCamera;
        }
    }
}
