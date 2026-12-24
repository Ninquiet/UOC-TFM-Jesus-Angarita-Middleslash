using UnityEngine;

namespace Aberracion.Thoughts
{
    public enum MindLessonStep { Act, Open, Combine, Return, Finish }

    [DefaultExecutionOrder(-40)]
    public sealed class MindLesson : MonoBehaviour
    {
        public StageLesson lesson;
        public ThoughtSession session;
        public ThoughtInteraction interaction;
        public ThoughtActionDefinition practised;
        public DamageableActor target;
        [Range(0, 1)] public float arrivalHeadStart = .45f;
        bool acted, combined;

        public bool IsActive => lesson.IsActive && !lesson.IsComplete;
        public MindLessonStep Step => !acted ? MindLessonStep.Act
            : !combined ? interaction.Reviewing ? MindLessonStep.Combine : MindLessonStep.Open
            : interaction.Reviewing ? MindLessonStep.Return : MindLessonStep.Finish;
        int RequiredActions => acted && !combined ? 2 : 1;

        void OnEnable() => session.Used += OnUsed;
        void Start() => session.Inventory.Combined += OnCombined;
        void OnDisable()
        {
            session.Used -= OnUsed;
            session.Guided = false;
        }
        void OnDestroy() { if (session && session.Inventory != null) session.Inventory.Combined -= OnCombined; }

        void OnUsed(ThoughtToken token) => acted |= IsActive && token.Definition == practised;
        void OnCombined(ThoughtToken token) => combined |= IsActive;

        void Update()
        {
            session.Guided = IsActive;
            if (!IsActive || session.Blocked) return;
            if (Step == MindLessonStep.Finish && !target.IsAlive)
            {
                lesson.Achieve();
                return;
            }
            int available = 0;
            foreach (var token in session.Inventory.Tokens) if (IsPractisable(token)) available++;
            if (available < RequiredActions) Offer(available);
        }

        void Offer(int available)
        {
            Vector3 origin = (target.IsAlive ? target.transform.position : session.actions.transform.position) + Vector3.up * 1.2f;
            var token = session.Inventory.SpawnFromWorld(practised, origin, 90 + 120 * available);
            if (token != null) token.Flight = arrivalHeadStart;
        }

        bool IsPractisable(ThoughtToken token) => token.Definition == practised &&
            (token.Location == ThoughtLocation.Traveling || token.Location == ThoughtLocation.Wheel || token.Drifting);

        public bool FindPair(out ThoughtToken destination, out ThoughtToken source)
        {
            destination = source = null;
            foreach (var token in session.Inventory.Tokens)
            {
                if (token.Definition != practised || token.Location != ThoughtLocation.Wheel) continue;
                if (destination == null) destination = token;
                else source ??= token;
            }
            return source != null;
        }
    }
}
