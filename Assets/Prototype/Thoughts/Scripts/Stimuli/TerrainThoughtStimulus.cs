using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class TerrainThoughtStimulus : MonoBehaviour
    {
        const int Directions = 8;
        const float Step = .5f;
        public ThoughtSession session;
        public ThoughtEmitter jump;
        public ThoughtEmitter run;
        [Min(.1f)] public float scanInterval = .35f;
        [Min(1)] public float abyssSight = 6;
        [Tooltip("Anchura máxima de un abismo que se puede cruzar de un salto.")]
        [Min(.5f)] public float jumpableWidth = 4;
        [Min(.1f)] public float collapseWarning = 4;
        [Min(.1f)] public float fragileRunSight = 5;
        FragileTileRun[] fragileRuns;
        float nextScan;
        CollapsingArena Arena => session.progression.arena;
        void Start() => fragileRuns = FindObjectsByType<FragileTileRun>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        void Update()
        {
            if (session.Blocked || session.Meditating || Time.time < nextScan) return;
            nextScan = Time.time + scanInterval;
            Vector3 position = session.actions.transform.position;
            if (FindAbyss(position, out Vector3 abyss)) jump.TryEmit(abyss, false);
            if (GroundIsUnreliable(position)) run.TryEmit(session.actions.transform);
        }
        bool FindAbyss(Vector3 position, out Vector3 abyss)
        {
            abyss = default;
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < Directions; i++)
            {
                Vector3 direction = Quaternion.Euler(0, i * 360f / Directions, 0) * Vector3.forward;
                float edge = DistanceToEdge(position, direction);
                if (edge >= nearest || !HasFarSide(position + direction * edge, direction, out float width)) continue;
                nearest = edge;
                abyss = position + direction * (edge + width * .5f);
            }
            return nearest < float.PositiveInfinity;
        }
        float DistanceToEdge(Vector3 position, Vector3 direction)
        {
            for (float distance = Step; distance <= abyssSight; distance += Step)
                if (!Arena.Supports(position + direction * distance)) return distance;
            return float.PositiveInfinity;
        }
        bool HasFarSide(Vector3 edge, Vector3 direction, out float width)
        {
            for (width = Step; width <= jumpableWidth; width += Step)
                if (Arena.Supports(edge + direction * width)) return width > Step * 2;
            return false;
        }
        bool GroundIsUnreliable(Vector3 position)
        {
            if (Arena.TimeUntilCollapse(position) < collapseWarning && Arena.Supports(position)) return true;
            foreach (var section in fragileRuns)
                if (section.lesson.IsActive && !section.IsComplete && (!section.entryGate || section.entryGate.IsOpen) &&
                    Vector3.Distance(section.startLine, position) < fragileRunSight) return true;
            return false;
        }
    }
}
