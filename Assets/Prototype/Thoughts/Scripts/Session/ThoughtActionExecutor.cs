using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtActionExecutor : MonoBehaviour
    {
        public CharacterActionStateMachine actions;
        public CharacterMotor motor;
        public CharacterDodge dodge;
        public CharacterSprint sprint;
        public ThoughtObservation observation;
        public bool TryExecute(ThoughtActionKind action, int hits = 1)
        {
            if (action == ThoughtActionKind.Attack) return actions.RequestAttack(hits);
            if (!actions.CanUseFreeAction) return false;
            return action switch
            {
                ThoughtActionKind.Sheathe => actions.RequestSheathe(),
                ThoughtActionKind.Dodge => dodge.TryStart(Heading()),
                ThoughtActionKind.Jump => actions.RequestJump(Heading()),
                ThoughtActionKind.Run => sprint.TryStart(),
                _ => observation.TryPerform(action)
            };
        }
        public string Refusal(ThoughtActionDefinition definition) =>
            definition.action == ThoughtActionKind.Run && !actions.WeaponIsSheathed
                ? "Enfunda la espada para correr" : definition.unavailableMessage;
        Vector3 Heading()
        {
            Vector3 direction = motor.PlanarVelocity;
            return direction.sqrMagnitude < .01f ? actions.transform.forward : direction.normalized;
        }
    }
}
