using System;
using UnityEngine;

namespace Aberracion
{
    public sealed class PlayerJumpAnimation : MonoBehaviour
    {
        public CharacterActionStateMachine actions;
        public PlayerJump jump;
        AnimationClip[] clips;
        void Awake() => clips = Resources.LoadAll<AnimationClip>("PlayerJump");
        public float Progress => Mathf.Clamp01(jump.VerticalSpeed >= 0 ?
            1 - jump.VerticalSpeed / Mathf.Max(.01f, jump.LaunchSpeed) :
            -jump.VerticalSpeed / Mathf.Max(.01f, jump.LaunchSpeed));
        public AnimationClip SelectClip()
        {
            string stage = actions.Phase == CharacterActionPhase.Landing ? "Land" : jump.VerticalSpeed > 0 ? "Rise" : "Fall";
            string name = "Jump" + stage + (jump.WithWeaponDrawn ? "Drawn" : "Sheathed");
            return Array.Find(clips, clip => clip.name == name || clip.name.EndsWith("|" + name, StringComparison.Ordinal));
        }
    }
}
