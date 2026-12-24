using System;
using UnityEngine;

namespace Aberracion
{
    public sealed class PlayerJump : MonoBehaviour
    {
        public CharacterMotor motor;
        public CharacterActionStateMachine actions;
        [Min(.1f)] public float standingHeight = 1.5f;
        [Min(.1f)] public float runningHeight = 2.1f;
        [Min(1)] public float gravity = 30f;
        [Min(1)] public float fallingGravityMultiplier = 1.5f;
        [Min(0)] public float releasedRiseSpeed = 3.5f;
        [Min(0)] public float airAcceleration = 24f;
        [Min(0)] public float airBraking = 8f;
        [Min(0)] public float inputBufferDuration = .12f;
        [Min(.01f)] public float landingDuration = .1f;
        public bool IsAirborne { get; private set; }
        public bool WithWeaponDrawn { get; private set; }
        public float VerticalSpeed { get; private set; }
        public float LaunchSpeed { get; private set; }
        public event Action Started;
        public event Action Landed;
        public bool HasPassedBelow(float surfaceHeight) =>
            IsAirborne && VerticalSpeed < 0 && motor.transform.position.y < surfaceHeight - .5f;
        public bool CanStart => bufferedInput > 0 && motor.IsGrounded;
        bool committed;
        float bufferedInput;
        float horizontalSpeed;
        Vector3 velocity;

        public void ReadInput(CharacterActionInput input, float delta)
        {
            bufferedInput = input.JumpPressed ? inputBufferDuration : Mathf.Max(0, bufferedInput - delta);
        }
        public void Begin(Vector3 direction, bool armed, bool fullRise = false)
        {
            committed = fullRise;
            bufferedInput = 0;
            WithWeaponDrawn = armed;
            IsAirborne = true;
            horizontalSpeed = motor.speed * (armed && !committed ? actions.drawnSpeedFactor : actions.sheathedSpeedFactor) * motor.Boost;
            float running = Mathf.Clamp01(motor.PlanarSpeed / Mathf.Max(.01f, motor.speed * actions.sheathedSpeedFactor));
            LaunchSpeed = Mathf.Sqrt(2 * gravity * Mathf.Lerp(standingHeight, runningHeight, running));
            VerticalSpeed = LaunchSpeed;
            velocity = Vector3.ClampMagnitude(direction, 1) * horizontalSpeed;
            Started?.Invoke();
        }
        public bool Advance(CharacterActionInput input, float delta)
        {
            Vector3 desired = Vector3.ClampMagnitude(input.Movement, 1) * horizontalSpeed;
            velocity = Vector3.MoveTowards(velocity, desired,
                (input.Movement.sqrMagnitude > .01f ? airAcceleration : airBraking) * delta);
            if (!input.JumpHeld && !committed && VerticalSpeed > releasedRiseSpeed) VerticalSpeed = releasedRiseSpeed;
            float acceleration = gravity * (VerticalSpeed <= 0 ? fallingGravityMultiplier : 1);
            float nextSpeed = VerticalSpeed - acceleration * delta;
            var collision = motor.MoveAir(velocity * delta + Vector3.up * ((VerticalSpeed + nextSpeed) * .5f * delta));
            VerticalSpeed = nextSpeed;
            if ((collision & CollisionFlags.Above) != 0 && VerticalSpeed > 0) VerticalSpeed = 0;
            bool landed = VerticalSpeed <= 0 && (collision & CollisionFlags.Below) != 0;
            if (landed) { IsAirborne = false; VerticalSpeed = 0; Landed?.Invoke(); }
            return landed;
        }
        public void Cancel()
        {
            IsAirborne = false;
            VerticalSpeed = 0;
            bufferedInput = 0;
        }
    }
}
