using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtEnergy
    {
        readonly ThoughtGrowth growth;
        public int Maximum => growth.energyCapacity;
        public int Current { get; private set; }
        public ThoughtEnergy(ThoughtGrowth capacity, int initial)
        {
            growth = capacity;
            Reset(initial);
        }
        public bool TrySpend(int amount)
        {
            if (amount < 0 || Current < amount) return false;
            Current -= amount;
            return true;
        }
        public int Grant(int amount)
        {
            int accepted = Mathf.Clamp(amount, 0, Mathf.Max(0, Maximum - Current));
            Current += accepted;
            return accepted;
        }
        public void Reset(int initial) => Current = Mathf.Clamp(initial, 0, Maximum);
    }
}
