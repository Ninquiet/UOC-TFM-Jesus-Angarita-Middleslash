using UnityEngine;

namespace Aberracion
{
    public sealed class MovementSounds : MonoBehaviour
    {
        public SoundPlayer sounds;
        public CharacterActionStateMachine actions;
        public DamageableActor health;
        public StageProgression progression;
        CharacterActionPhase previous;

        void OnEnable()
        {
            previous = actions.Phase;
            health.ImpactReceived += OnImpact;
            foreach (var stage in progression.stages) if (stage.lesson) stage.lesson.Completed += OnLessonCompleted;
        }

        void OnDisable()
        {
            health.ImpactReceived -= OnImpact;
            foreach (var stage in progression.stages) if (stage && stage.lesson) stage.lesson.Completed -= OnLessonCompleted;
        }

        void OnImpact(float damage) => sounds.Play(GameSound.Clash);
        void OnLessonCompleted() => sounds.Play(GameSound.Lesson);

        void Update()
        {
            if (actions.Phase == previous) return;
            previous = actions.Phase;
            switch (previous)
            {
                case CharacterActionPhase.Dodging: sounds.Play(GameSound.Dodge); break;
                case CharacterActionPhase.Jumping: sounds.Play(GameSound.Jump); break;
                case CharacterActionPhase.Landing: sounds.Play(GameSound.Land); break;
                case CharacterActionPhase.Sheathing: sounds.Play(GameSound.Sheathe); break;
                case CharacterActionPhase.Falling: sounds.Play(GameSound.Fall); break;
            }
        }
    }
}
