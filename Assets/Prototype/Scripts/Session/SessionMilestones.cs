using UnityEngine;

namespace Aberracion
{
    public sealed class SessionMilestones : MonoBehaviour
    {
        public StageProgression progression;
        public SessionTelemetry telemetry;
        int stage = -1;
        bool completed;
        bool repeating;
        bool knockedDown;

        void Update()
        {
            if (stage != progression.CurrentStage)
            {
                if (stage >= 0) Record("isla_superada", stage);
                stage = progression.CurrentStage;
                Record("isla_iniciada", stage);
            }
            if (Began(ref repeating, progression.transition.IsRunning)) Record("isla_repetida", stage);
            if (Began(ref knockedDown, progression.player.IsKnockedDown)) Record("derribo", stage);
            if (Began(ref completed, progression.Completed))
            {
                Record("isla_superada", stage);
                Record("campana_completada", stage);
            }
        }

        static bool Began(ref bool previous, bool current)
        {
            bool began = current && !previous;
            previous = current;
            return began;
        }

        void Record(string kind, int index) => telemetry.Record(kind, "isla_" + (index + 1));
    }
}
