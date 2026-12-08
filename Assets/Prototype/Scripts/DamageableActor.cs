using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Aberracion
{
    public enum CombatTeam { Player, Enemy, Prop }

    public sealed class DamageableActor : MonoBehaviour
    {
        [FormerlySerializedAs("enemyId")] public string actorId = "enemy";
        public CombatTeam team = CombatTeam.Enemy;
        [Min(1)] public float maxHealth = 1800f;

        public float Health { get; private set; }
        public bool IsAlive => Health > 0;
        public Func<Vector3, bool> HitAllowed { private get; set; }
        public bool CanBeHitFrom(Vector3 source) => IsAlive && (HitAllowed?.Invoke(source) ?? true);
        public event Action<float> Damaged;
        public event Action<float> ImpactReceived;
        public Func<float, float> ResolveDamage { private get; set; }
        public event Action Restored;
        public event Action HitBlocked;

        internal void NotifyHitBlocked() => HitBlocked?.Invoke();

        void Awake() => Health = maxHealth;

        public float ApplyDamage(float amount)
        {
            if (amount <= 0 || !IsAlive) return 0;
            return CommitDamage(ResolveDamage?.Invoke(amount) ?? amount, amount);
        }

        public void Defeat() => CommitDamage(Health, 0);

        float CommitDamage(float amount, float impact)
        {
            float applied = Mathf.Clamp(amount, 0, Health);
            if (applied <= 0)
                return 0;

            Health -= applied;
            Damaged?.Invoke(applied);
            if (impact > 0) ImpactReceived?.Invoke(impact);
            return applied;
        }

        public void RestoreHealth()
        {
            Health = maxHealth;
            Restored?.Invoke();
        }
    }
}
