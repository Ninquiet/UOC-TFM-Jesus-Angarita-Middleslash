using UnityEngine;

namespace Aberracion.Thoughts
{
    public enum ThoughtMerge { Incompatible, LimitReached, Allowed }

    internal sealed class ThoughtFusion
    {
        readonly ThoughtGrowth growth;

        public ThoughtFusion(ThoughtGrowth capacities) => growth = capacities;

        public int Limit(ThoughtActionDefinition definition) =>
            Mathf.Max(1, Mathf.Min(definition.maximumRank, growth.combinationLimit));

        public ThoughtMerge Evaluate(ThoughtToken target, ThoughtToken source)
        {
            if (target == source || target.Location != ThoughtLocation.Wheel ||
                source.Location == ThoughtLocation.Traveling || target.Definition != source.Definition) return ThoughtMerge.Incompatible;
            int wasted = target.UsesWhenFused + source.UsesWhenFused - MaximumUses(target.Definition);
            return wasted >= ThoughtToken.UsesPerRank ? ThoughtMerge.LimitReached : ThoughtMerge.Allowed;
        }

        public void Combine(ThoughtToken target, ThoughtToken source)
        {
            target.Combine(source, MaximumUses(target.Definition));
            target.Organized = true;
            source.Location = ThoughtLocation.Gone;
        }

        int MaximumUses(ThoughtActionDefinition definition) => Limit(definition) * ThoughtToken.UsesPerRank;
    }
}
