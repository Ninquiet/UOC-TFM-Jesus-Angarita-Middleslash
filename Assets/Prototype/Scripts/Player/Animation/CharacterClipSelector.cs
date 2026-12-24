using UnityEngine;

namespace Aberracion
{
    internal sealed class CharacterClipSelector
    {
        const float ComboBranchProgress = .2f;
        const float MovingSpeed = .12f;
        readonly CharacterRigAnimation clips;
        readonly CharacterActionStateMachine actions;
        readonly PlayerJumpAnimation jump;
        readonly PlayerFallAnimation fall;

        public CharacterClipSelector(CharacterRigAnimation library)
        {
            clips = library;
            actions = library.actions;
            jump = library.GetComponentInChildren<PlayerJumpAnimation>(true);
            fall = library.GetComponentInChildren<PlayerFallAnimation>(true);
        }

        public AnimationClip Select(float speed)
        {
            bool moving = speed > MovingSpeed;
            switch (actions.Phase)
            {
                case CharacterActionPhase.Sheathed: return moving ? clips.defensiveRun : clips.defensiveIdle;
                case CharacterActionPhase.Drawn: return moving ? clips.offensiveWalk : clips.offensiveIdle;
                case CharacterActionPhase.Dodging: return actions.IsDodgingWithWeaponDrawn ? clips.offensiveIdle : clips.defensiveIdle;
                case CharacterActionPhase.Falling:
                case CharacterActionPhase.Dying: return fall ? fall.Clip : clips.defensiveIdle;
                case CharacterActionPhase.Knockdown: return actions.RecoverWithWeaponDrawn ? clips.offensiveFall : clips.defensiveFall;
                case CharacterActionPhase.GetUp: return actions.RecoverWithWeaponDrawn ? clips.offensiveRise : clips.defensiveRise;
                case CharacterActionPhase.Sheathing: return moving ? clips.sheatheWalk : clips.sheathe;
                case CharacterActionPhase.Jumping when jump:
                case CharacterActionPhase.Landing when jump: return jump.SelectClip();
                default: return AttackClip();
            }
        }

        AnimationClip AttackClip()
        {
            if (actions.Phase == CharacterActionPhase.Windup && actions.IsDrawAttack) return clips.drawWindup;
            if (clips.attacks == null || actions.MoveIndex >= clips.attacks.Length) return clips.offensiveIdle;
            var move = clips.attacks[actions.MoveIndex];
            return actions.Phase switch
            {
                CharacterActionPhase.Windup => move.windup,
                CharacterActionPhase.Strike => move.strike,
                _ => move.recovery
            };
        }

        public float ActionProgress()
        {
            float progress = actions.PhaseProgress;
            switch (actions.Phase)
            {
                case CharacterActionPhase.Falling when fall:
                case CharacterActionPhase.Dying when fall: return fall.Progress;
                case CharacterActionPhase.Jumping when jump: return jump.Progress;
                case CharacterActionPhase.Strike: return AttackMotion.Progress(progress);
                case CharacterActionPhase.AttackLink when actions.LinkDelay > 0: return progress * ComboBranchProgress;
                case CharacterActionPhase.Recovery when actions.LinkDelay > 0: return Mathf.Lerp(ComboBranchProgress, 1, progress);
                default: return progress;
            }
        }

        public float LocomotionRate(AnimationClip clip, float speed)
        {
            if (clip == clips.defensiveRun || clip == clips.defensiveWalk) return speed * clip.length / clips.defensiveCycleDistance;
            return clip == clips.offensiveWalk ? speed * clip.length / clips.offensiveCycleDistance : 1;
        }
    }
}
