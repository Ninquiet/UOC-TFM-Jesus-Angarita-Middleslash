using UnityEngine;

namespace Aberracion
{
    [DisallowMultipleComponent]
    public sealed class HitCountDurability : MonoBehaviour
    {
        public DamageableActor actor;
        [Min(1)] public int requiredHits = 2;
        public int HitsReceived { get; private set; }

        void OnEnable()
        {
            HitsReceived = 0;
            actor.ResolveDamage = Resolve;
            actor.Restored += ResetHits;
        }

        void OnDisable()
        {
            actor.ResolveDamage = null;
            actor.Restored -= ResetHits;
        }

        float Resolve(float incoming)
        {
            HitsReceived++;
            return HitsReceived >= requiredHits ? actor.Health : actor.Health / (requiredHits - HitsReceived + 1);
        }

        void ResetHits() => HitsReceived = 0;
    }
}
