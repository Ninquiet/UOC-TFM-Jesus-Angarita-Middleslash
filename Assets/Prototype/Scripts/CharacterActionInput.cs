using UnityEngine;

namespace Aberracion
{
    public readonly struct CharacterActionInput
    {
        public readonly Vector3 Movement;
        public readonly Vector3 Aim;
        public readonly bool AttackPressed;
        public readonly bool SheathePressed;
        public readonly bool JumpPressed;
        public readonly bool JumpHeld;

        public CharacterActionInput(Vector3 movement, Vector3 aim, bool attackPressed, bool sheathePressed,
            bool jumpPressed = false, bool jumpHeld = false)
        {
            Movement = movement;
            Aim = aim;
            AttackPressed = attackPressed;
            SheathePressed = sheathePressed;
            JumpPressed = jumpPressed;
            JumpHeld = jumpHeld;
        }
    }
}
