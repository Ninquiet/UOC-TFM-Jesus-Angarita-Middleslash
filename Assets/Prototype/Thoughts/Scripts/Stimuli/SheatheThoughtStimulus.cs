using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class SheatheThoughtStimulus : MonoBehaviour
    {
        public ThoughtSession session;
        public ThoughtEmitter emitter;
        [Min(.1f)] public float recurrence = 2;
        [Min(.1f)] public float safeDistance = 6;
        [Min(.1f)] public float checkInterval = 1.2f;
        [Range(0, 1)] public float probability = .7f;
        float elapsed;
        float nextCheck;
        CharacterActionPhase Phase => session.actions.Phase;
        bool AlreadyAtHand
        {
            get
            {
                foreach (var token in session.Inventory.Tokens)
                    if (token.Definition == emitter.definition &&
                        (token.Location == ThoughtLocation.Wheel || token.Location == ThoughtLocation.Traveling)) return true;
                return false;
            }
        }
        void OnEnable() => session.MeditationStarting += Inspire;
        void OnDisable() => session.MeditationStarting -= Inspire;
        void Update()
        {
            if (session.Meditating) return;
            if (Phase == CharacterActionPhase.Sheathed || Phase == CharacterActionPhase.Sheathing || AlreadyAtHand) elapsed = 0;
            else elapsed += Time.deltaTime;
            if (elapsed >= recurrence || RetreatInspires()) Inspire();
        }
        void Inspire()
        {
            if (Phase == CharacterActionPhase.Drawn && !AlreadyAtHand && emitter.TryEmit(session.actions.transform)) elapsed = 0;
        }
        bool RetreatInspires()
        {
            if (Phase != CharacterActionPhase.Drawn || Time.time < nextCheck) return false;
            nextCheck = Time.time + checkInterval;
            return Random.value < probability && !ThoughtSurroundings.EnemyNearby(session.actions.transform.position, safeDistance);
        }
    }
}
