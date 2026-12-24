using System;
using UnityEngine;

namespace Aberracion
{
    public sealed class CharacterRigAnimation : MonoBehaviour
    {
        [Serializable]
        public struct AttackClips
        {
            public AnimationClip windup;
            public AnimationClip strike;
            public AnimationClip recovery;
        }

        public CharacterActionStateMachine actions;
        public CharacterMotor motor;
        public Animator animator;
        public AnimationClip defensiveIdle;
        public AnimationClip defensiveWalk;
        public AnimationClip defensiveRun;
        public AnimationClip offensiveIdle;
        public AnimationClip offensiveWalk;
        public AnimationClip drawWindup;
        public AnimationClip sheathe;
        public AnimationClip sheatheWalk;
        public AnimationClip defensiveFall;
        public AnimationClip defensiveRise;
        public AnimationClip offensiveFall;
        public AnimationClip offensiveRise;
        public AttackClips[] attacks;

        [Min(.01f)] public float transitionDuration = .06f;
        [Min(.1f)] public float defensiveCycleDistance = 2.25f;
        [Min(.1f)] public float offensiveCycleDistance = 1.55f;

        ClipCrossfade crossfade;
        CharacterClipSelector selector;
        GetUpBlink blink;
        GuardLocomotion guard;
        float timeInClip;
        float guardBlend;

        void OnEnable()
        {
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            guard = GetComponentInChildren<GuardLocomotion>(true);
            guardBlend = 0;
            blink = new GetUpBlink(motor);
            selector = new CharacterClipSelector(this);
            crossfade = new ClipCrossfade(animator, guard, offensiveWalk);
        }

        void OnDisable()
        {
            blink.Clear();
            crossfade.Release();
        }

        void LateUpdate()
        {
            blink.Tick(actions);
            float speed = motor.PlanarSpeed;
            AnimationClip clip = selector.Select(speed);
            if (!clip) return;

            if (clip != crossfade.Active)
            {
                crossfade.Change(clip);
                timeInClip = 0;
            }
            bool locomotion = actions.Phase == CharacterActionPhase.Sheathed || actions.Phase == CharacterActionPhase.Drawn;
            timeInClip = locomotion ? Mathf.Repeat(timeInClip + Time.deltaTime * selector.LocomotionRate(clip, speed), clip.length)
                : selector.ActionProgress() * clip.length;

            bool striking = actions.Phase == CharacterActionPhase.Strike;
            float step = Time.deltaTime / transitionDuration;
            BlendGuard(striking, step);
            crossfade.Evaluate(timeInClip, striking ? 1 : step, guardBlend);
        }

        void BlendGuard(bool striking, float step)
        {
            bool guarding = guard && guard.IsActive;
            guardBlend = striking ? 0 : Mathf.MoveTowards(guardBlend, guarding ? 1 : 0, step);
            if (guard && (guarding || guardBlend > 0)) guard.Evaluate(Time.deltaTime);
        }

        internal void SampleStrikePose(float progress)
        {
            AnimationClip clip = attacks[actions.MoveIndex].strike;
            clip.SampleAnimation(animator.gameObject, Mathf.Clamp01(progress) * clip.length);
        }
    }
}
