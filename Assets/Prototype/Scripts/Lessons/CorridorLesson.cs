using UnityEngine;

namespace Aberracion
{
    public sealed class CorridorLesson : MonoBehaviour
    {
        public DamageableActor[] blockers;
        public FragileTileRun[] sections;
        bool mastered;
        public bool IsComplete
        {
            get
            {
                if (mastered) return true;
                foreach (var enemy in blockers) if (enemy.IsAlive) return false;
                foreach (var section in sections) if (!section.IsComplete) return false;
                return true;
            }
        }

        public DamageableActor NearbyBlocker(Vector3 point)
        {
            foreach (var enemy in blockers)
                if (enemy.IsAlive && Vector3.Distance(enemy.transform.position, point) < 5) return enemy;
            return null;
        }

        public void BeginAttempt(bool completed)
        {
            mastered = completed;
            foreach (var enemy in blockers) enemy.gameObject.SetActive(!completed);
            foreach (var section in sections) section.ResetRun(completed);
        }
    }
}
