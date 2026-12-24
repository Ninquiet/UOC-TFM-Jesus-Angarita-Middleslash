using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtGateReward : MonoBehaviour
    {
        public ThoughtSession session;
        public KeyGate gate;
        [Tooltip("Opcional: solo recompensa mientras este escenario sea el actual.")]
        public LevelStage stage;
        public Bounds crossing;
        [Min(0)] public int objectiveAmount = 1;
        [Min(0)] public int amount = 2;
        bool objectiveRewarded;
        bool crossingRewarded;
        void Update()
        {
            if (stage && session.progression.stages[session.progression.CurrentStage] != stage) return;
            if (!gate.IsOpen) { objectiveRewarded = crossingRewarded = false; return; }
            Vector3 origin = gate.transform.position + Vector3.up;
            if (!objectiveRewarded)
            {
                objectiveRewarded = true;
                session.ReleaseEnergy(objectiveAmount, origin, "Objetivo completado");
            }
            if (crossingRewarded || !crossing.Contains(session.actions.transform.position)) return;
            crossingRewarded = true;
            session.ReleaseEnergy(amount, origin, "Paso completado");
        }
        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(crossing.center, crossing.size);
        }
    }
}
