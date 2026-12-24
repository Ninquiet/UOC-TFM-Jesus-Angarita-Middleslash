using UnityEngine;

namespace Aberracion
{
    public sealed class CharacterDodge : MonoBehaviour
    {
        public CharacterActionStateMachine actions;
        public CharacterMotor motor;
        [Min(.05f)] public float duration = .3f;
        [Min(0)] public float distance = 2.3f;
        [Min(0)] public float cooldown = .6f;
        [Range(0, 1)] public float protectedFraction = .75f;
        public bool IsReady => Time.time >= readyAt;
        float readyAt;
        public bool TryStart(Vector3 direction) => actions.RequestDodge(this, direction);
        internal void StartCooldown() => readyAt = Time.time + duration + cooldown;
        void OnEnable() => readyAt = 0;
    }
}
