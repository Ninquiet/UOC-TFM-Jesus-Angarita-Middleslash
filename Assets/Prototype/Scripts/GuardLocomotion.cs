using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Aberracion
{
    public sealed class GuardLocomotion : MonoBehaviour
    {
        public CharacterActionStateMachine actions;
        public CharacterMotor motor;
        public FocusFacing facing;
        [Min(.1f)] public float cycleDistance = 1.2f;
        [Min(0)] public float directionSmoothing = 14;
        public Vector2 LocalDirection { get; private set; }
        public bool IsActive => actions.Phase == CharacterActionPhase.Drawn && facing.TrackedTarget && motor.PlanarSpeed > .12f;

        readonly AnimationClipPlayable[] inputs = new AnimationClipPlayable[4];
        readonly AnimationClip[] clips = new AnimationClip[4];
        AnimationMixerPlayable mixer;
        float phase;

        public AnimationMixerPlayable Create(PlayableGraph graph, AnimationClip forward)
        {
            var available = Resources.LoadAll<AnimationClip>("GuardLocomotion");
            AnimationClip Find(string name) => Array.Find(available, c => c.name == name ||
                c.name.EndsWith("|" + name, StringComparison.Ordinal));
            clips[0] = forward;
            clips[1] = Find("GuardBackward");
            clips[2] = Find("GuardLeft");
            clips[3] = Find("GuardRight");
            mixer = AnimationMixerPlayable.Create(graph, 4);
            for (int i = 0; i < clips.Length; i++)
            {
                if (!clips[i]) throw new InvalidOperationException("Guard locomotion requires four directional clips.");
                inputs[i] = AnimationClipPlayable.Create(graph, clips[i]);
                inputs[i].SetSpeed(0);
                inputs[i].SetApplyFootIK(false);
                graph.Connect(inputs[i], 0, mixer, i);
            }
            phase = 0;
            LocalDirection = Vector2.up;
            mixer.SetInputWeight(0, 1);
            return mixer;
        }

        public void Evaluate(float delta)
        {
            Vector3 velocity = motor.transform.InverseTransformDirection(motor.PlanarVelocity);
            Vector2 desired = new Vector2(velocity.x, velocity.z).normalized;
            LocalDirection = Vector2.Lerp(LocalDirection, desired, 1 - Mathf.Exp(-directionSmoothing * delta));
            float total = Mathf.Abs(LocalDirection.x) + Mathf.Abs(LocalDirection.y);
            float denominator = Mathf.Max(.001f, total);
            mixer.SetInputWeight(0, Mathf.Max(0, LocalDirection.y) / denominator);
            mixer.SetInputWeight(1, Mathf.Max(0, -LocalDirection.y) / denominator);
            mixer.SetInputWeight(2, Mathf.Max(0, -LocalDirection.x) / denominator);
            mixer.SetInputWeight(3, Mathf.Max(0, LocalDirection.x) / denominator);
            phase = Mathf.Repeat(phase + motor.PlanarSpeed * delta / cycleDistance, 1);
            for (int i = 0; i < inputs.Length; i++) inputs[i].SetTime(phase * clips[i].length);
        }
    }
}
