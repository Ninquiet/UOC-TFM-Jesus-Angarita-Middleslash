using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtSounds : MonoBehaviour
    {
        const float Semitone = 1.0594631f;
        static readonly int[] Scale = { 0, 3, 5, 7, 10, 12, 15, 17, 19, 22, 24 };
        public SoundPlayer sounds;
        public ThoughtSession session;
        public ThoughtInteraction interaction;
        ThoughtToken highlighted;
        int loaded;
        bool reviewing;

        void OnEnable()
        {
            session.Unleashed += OnUnleashed;
            session.EnergyReleased += OnEnergy;
            interaction.MergeRefused += OnRefused;
        }
        void OnDisable()
        {
            session.Unleashed -= OnUnleashed;
            session.EnergyReleased -= OnEnergy;
            interaction.MergeRefused -= OnRefused;
        }
        void Start()
        {
            session.Inventory.Combined += OnCombined;
            session.Inventory.Stored += OnStored;
            session.Inventory.Clashed += OnClashed;
            session.Inventory.Recorded += OnRecorded;
            session.Distilled += OnDistilled;
        }
        void OnDestroy()
        {
            if (!session || session.Inventory == null) return;
            session.Inventory.Combined -= OnCombined;
            session.Inventory.Stored -= OnStored;
            session.Inventory.Clashed -= OnClashed;
            session.Inventory.Recorded -= OnRecorded;
            session.Distilled -= OnDistilled;
        }

        void OnUnleashed(ThoughtToken token, int hits) { if (hits > 1) sounds.Play(GameSound.Unleash); }
        void OnEnergy(Vector3 origin, int released, int stored) { if (stored > 0) sounds.Play(GameSound.Energy); }
        void OnRefused(ThoughtToken target, ThoughtToken source, Vector2 position) => sounds.Play(GameSound.Refuse);
        void OnCombined(ThoughtToken token) => sounds.Play(GameSound.Combine);
        void OnStored(ThoughtToken token) => sounds.Play(GameSound.Store);
        void OnClashed(ThoughtToken arriving, ThoughtToken rival, bool replaced) => sounds.Play(GameSound.Clash, replaced ? .8f : 1.1f);
        void OnRecorded(ThoughtToken token, string kind) { if (token.Kicked && kind == "accion_pateada") sounds.Play(GameSound.Kick); }
        void OnDistilled() => sounds.Play(GameSound.Dissolve);

        void Update()
        {
            FollowReview();
            FollowHighlight();
            FollowCharge();
        }

        void FollowReview()
        {
            if (interaction.Reviewing == reviewing) return;
            reviewing = interaction.Reviewing;
            sounds.Play(reviewing ? GameSound.MindEnter : GameSound.MindExit);
        }

        void FollowHighlight()
        {
            var current = interaction.Selected ?? interaction.Hovered;
            if (current == highlighted) return;
            highlighted = current;
            if (current != null) sounds.Play(GameSound.Focus, current.Definition.shape == ThoughtShape.Sharp ? 1 : .75f);
        }

        void FollowCharge()
        {
            int current = interaction.Charge.Loaded;
            if (current > loaded)
                sounds.Play(interaction.Charge.IsFull ? GameSound.ChargeFull : GameSound.Charge,
                    interaction.Charge.IsFull ? 1 : Mathf.Pow(Semitone, Scale[Mathf.Min(current - 1, Scale.Length - 1)]));
            loaded = current;
        }
    }
}
