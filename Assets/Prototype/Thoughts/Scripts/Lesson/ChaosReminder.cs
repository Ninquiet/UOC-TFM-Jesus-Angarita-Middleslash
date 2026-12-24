using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ChaosReminder : MonoBehaviour
    {
        public ThoughtSession session;
        [Range(0, 1)] public float chaosThreshold = .55f;
        [Min(1)] public float interval = 7;
        [Min(0)] public float settleTime = .5f;
        Chaos chaos;
        bool learned, wasPracticing;
        float next;

        void Start()
        {
            chaos = session.progression.chaos;
            if (chaos) chaos.Dissipated += Learn;
        }
        void OnDestroy() { if (chaos) chaos.Dissipated -= Learn; }
        void Learn() => learned |= chaos.Progress <= 0 && next > 0;

        void Update()
        {
            if (!chaos || session.Blocked) return;
            var lesson = session.progression.stages[session.progression.CurrentStage].lesson;
            bool practicing = lesson && lesson.kind == StageLessonKind.Calm && lesson.IsActive && !lesson.IsComplete;
            if (practicing && !wasPracticing) next = Time.time + settleTime;
            wasPracticing = practicing;
            if (Time.time < next || Time.unscaledTime < session.MessageUntil) return;
            if (!practicing && (learned || chaos.Progress < chaosThreshold)) return;
            next = Time.time + interval;
            session.Notify(practicing ? "Párate en el círculo de luz y quédate quieto" : "Quédate quieto para calmar el caos");
        }
    }
}
