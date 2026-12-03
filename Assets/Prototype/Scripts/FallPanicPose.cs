using System;
using UnityEngine;

namespace Aberracion
{
    [DefaultExecutionOrder(90)]
    public sealed class FallPanicPose : MonoBehaviour
    {
        public CharacterActionStateMachine actions;
        public Transform leftArm;
        public Transform rightArm;
        public Transform chest;
        float age;

        void LateUpdate()
        {
            if (actions.Phase != CharacterActionPhase.Falling) { age = 0; return; }
            age += Time.deltaTime;
            float reach = Mathf.SmoothStep(0, 1, age / .15f);
            float wave = Mathf.Sin(age * 24) * 20;
            if (leftArm) leftArm.localRotation *= Quaternion.Euler(-65 * reach, 0, (65 + wave) * reach);
            if (rightArm) rightArm.localRotation *= Quaternion.Euler(-65 * reach, 0, (-65 + wave) * reach);
            if (chest) chest.localRotation *= Quaternion.Euler((-15 + Mathf.Sin(age * 15) * 8) * reach, 0, 0);
        }
    }
}
