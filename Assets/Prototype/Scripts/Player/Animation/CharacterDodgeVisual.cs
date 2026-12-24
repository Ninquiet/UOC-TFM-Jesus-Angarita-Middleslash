using UnityEngine;

namespace Aberracion
{
    [DefaultExecutionOrder(90)]
    public sealed class CharacterDodgeVisual : MonoBehaviour
    {
        public CharacterActionStateMachine actions;
        public Transform visual;
        Quaternion originalRotation;
        Vector3 originalPosition;
        bool applied;
        void Update() => RemovePose();
        void LateUpdate()
        {
            if (actions.Phase != CharacterActionPhase.Dodging) return;
            originalRotation = visual.localRotation;
            originalPosition = visual.localPosition;
            float weight = Mathf.Sin(actions.PhaseProgress * Mathf.PI);
            visual.localRotation *= Quaternion.Euler(22 * weight, 0, 0);
            visual.localPosition += Vector3.down * (.24f * weight);
            applied = true;
        }
        void OnDisable() => RemovePose();
        void RemovePose()
        {
            if (!applied || !visual) return;
            visual.localRotation = originalRotation;
            visual.localPosition = originalPosition;
            applied = false;
        }
    }
}
