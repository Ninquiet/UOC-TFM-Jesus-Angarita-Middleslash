using UnityEngine;

namespace Aberracion
{
    public sealed class CombatAudio : MonoBehaviour
    {
        const float PitchVariation = .06f;
        const float FocusPitch = .25f;
        const float FinisherPitch = .75f;
        public SoundPlayer sounds;
        public MeleeAttack attack;
        public FocusState focus;
        public CharacterActionStateMachine actions;
        bool wasHyper;

        void OnEnable()
        {
            wasHyper = focus.IsHyper;
            attack.Started += PlaySlash;
            attack.Hit += PlayImpact;
        }

        void OnDisable()
        {
            attack.Started -= PlaySlash;
            attack.Hit -= PlayImpact;
        }

        void Update()
        {
            if (focus.IsHyper && !wasHyper) sounds.Play(GameSound.ChargeFull);
            wasHyper = focus.IsHyper;
        }

        float Weight => actions.HasFollowUp ? 1 : FinisherPitch;
        void PlaySlash() => sounds.Play(GameSound.Slash, Weight + Random.Range(-PitchVariation, PitchVariation));
        void PlayImpact(DamageableActor target, float damage) => sounds.Play(GameSound.Hit, Weight * (1 + focus.Progress * FocusPitch));
    }
}
