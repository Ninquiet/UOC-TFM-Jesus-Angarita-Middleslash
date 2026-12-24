using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtEnergyReward : MonoBehaviour
    {
        public ThoughtSession session;
        public DamageableActor actor;
        public ArenaFall fall;
        [Min(0)] public int amount = 1;
        bool rewarded;
        void OnEnable() { actor.Damaged += Reward; actor.Restored += ResetReward; }
        void OnDisable() { actor.Damaged -= Reward; actor.Restored -= ResetReward; }
        void ResetReward() => rewarded = false;
        void Reward(float damage)
        {
            if (rewarded || actor.IsAlive || (fall && fall.IsFalling)) return;
            rewarded = true;
            session.ReleaseEnergy(amount, actor.transform.position + Vector3.up, "Enemigo derrotado");
        }
    }
}
