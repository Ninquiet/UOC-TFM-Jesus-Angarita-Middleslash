using UnityEngine;

namespace Aberracion
{
    internal sealed class AttackFlurry
    {
        const int HitsBeforeFinisher = 2;
        int pending;
        bool closesWithFinisher;
        public bool IsActive { get; private set; }
        public bool HasPending => pending > 0;

        public void Load(int hits)
        {
            pending = hits;
            IsActive = hits > 1;
            closesWithFinisher = hits > HitsBeforeFinisher;
        }

        public void Clear() => Load(0);

        public void BeginHit() => pending = Mathf.Max(0, pending - 1);

        public int MoveAfter(int current, int finisher)
        {
            BeginHit();
            if (!IsActive) return current + 1;
            if (pending == 0 && closesWithFinisher) return finisher;
            return current == 0 ? 1 : 0;
        }
    }
}
