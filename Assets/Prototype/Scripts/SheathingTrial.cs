using UnityEngine;

namespace Aberracion
{
    public sealed class SheathingTrial : MonoBehaviour
    {
        public DamageableActor enemy;
        public FragileTileRun crossing;
        bool mastered;
        public bool NeedsCombat => !mastered && enemy.IsAlive;
        public bool IsComplete => mastered || (!enemy.IsAlive && crossing.IsComplete);

        public void BeginAttempt(bool completed)
        {
            mastered = completed;
            crossing.ResetRun(completed);
            enemy.gameObject.SetActive(!completed);
        }
    }
}
