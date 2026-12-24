using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtGrowth : MonoBehaviour
    {
        [Tooltip("Acciones iguales que caben en una sola. 1: sin combinaciones.")]
        [Min(1)] public int combinationLimit = 3;
        [Min(1)] public int energyCapacity = 4;
        [Min(1)] public int notebookCapacity = 2;
        public void IncreaseCombinations(int amount) => combinationLimit += Mathf.Max(0, amount);
        public void IncreaseEnergy(int amount) => energyCapacity += Mathf.Max(0, amount);
        public void IncreaseNotebook(int amount) => notebookCapacity += Mathf.Max(0, amount);
    }
}
