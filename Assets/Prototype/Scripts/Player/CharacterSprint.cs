using UnityEngine;

namespace Aberracion
{
    public sealed class CharacterSprint : MonoBehaviour
    {
        public CharacterActionStateMachine actions;
        public CharacterMotor motor;
        public TrailRenderer trail;
        [Min(.1f)] public float duration = 2.8f;
        [Min(1)] public float multiplier = 1.35f;
        [Min(.1f)] public float easing = 6;
        float remaining;
        public bool IsRunning => remaining > 0;
        public bool TryStart()
        {
            if (!isActiveAndEnabled || IsRunning || !actions.CanUseFreeAction || !actions.WeaponIsSheathed) return false;
            remaining = duration;
            return true;
        }
        void Update()
        {
            remaining = actions.WeaponIsSheathed ? Mathf.Max(0, remaining - Time.deltaTime) : 0;
            motor.Boost = Mathf.MoveTowards(motor.Boost, IsRunning ? multiplier : 1, easing * Time.deltaTime);
            if (trail) trail.emitting = IsRunning;
        }
        void OnDisable()
        {
            remaining = 0;
            motor.Boost = 1;
        }
    }
}
