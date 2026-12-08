using System;
using UnityEngine;

namespace Aberracion
{
    public sealed class PlayerFallAnimation : MonoBehaviour
    {
        public CharacterActionStateMachine actions;
        public AnimationClip voidFall;
        public AnimationClip deathFall;
        CharacterActionPhase previous;
        float age;

        void Update()
        {
            SynchronizePhase();
            if (actions.Phase == CharacterActionPhase.Falling || actions.Phase == CharacterActionPhase.Dying)
                age += Time.deltaTime;
        }
        void SynchronizePhase()
        {
            if (previous == actions.Phase) return;
            previous = actions.Phase;
            age = 0;
        }
        public AnimationClip Clip => actions.Phase == CharacterActionPhase.Dying ? deathFall : voidFall;
        public float Progress
        {
            get
            {
                SynchronizePhase();
                return actions.Phase == CharacterActionPhase.Falling ?
                    Mathf.Repeat(age, Clip.length) / Clip.length : Mathf.Clamp01(age / Clip.length);
            }
        }
    }
}
