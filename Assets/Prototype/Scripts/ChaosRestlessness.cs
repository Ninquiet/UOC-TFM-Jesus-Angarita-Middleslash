using UnityEngine;

namespace Aberracion
{
    [DefaultExecutionOrder(110)]
    public sealed class ChaosRestlessness : MonoBehaviour
    {
        public ChaosBreathing breathing;
        public CharacterMotor motor;
        public Transform pelvis;
        [Range(0,.06f)] public float weightShift = .04f;
        [Range(0,8)] public float bodyRoll = 4;
        [Min(.1f)] public float movementFrequency = .7f;
        [Min(.1f)] public float settlingSpeed = 1.5f;
        Vector3 originalPosition;
        Quaternion originalRotation;
        float amount;
        float phase;
        bool applied;

        void Update() => RemoveOffset();
        void LateUpdate()
        {
            if(!pelvis) return;
            var state=breathing.actions.Phase;
            bool idle=(state==CharacterActionPhase.Sheathed||state==CharacterActionPhase.Drawn)&&motor.PlanarSpeed<.1f;
            amount=Mathf.MoveTowards(amount,idle?breathing.Agitation:0,Time.deltaTime*settlingSpeed);
            if(!idle) return;
            phase+=Time.deltaTime*movementFrequency;
            float sway=Mathf.Sin(phase*Mathf.PI*2+Mathf.Sin(phase*.8f)*.5f)*.7f+
                (Mathf.PerlinNoise(phase,5)-.5f)*.6f;
            originalPosition=pelvis.localPosition;
            originalRotation=pelvis.localRotation;
            Vector3 shift=breathing.actions.transform.right*(sway*weightShift*amount);
            pelvis.localPosition+=pelvis.parent?pelvis.parent.InverseTransformVector(shift):shift;
            pelvis.rotation=Quaternion.AngleAxis(-sway*bodyRoll*amount,breathing.actions.transform.forward)*pelvis.rotation;
            applied=true;
        }
        void RemoveOffset()
        {
            if(!applied||!pelvis) return;
            pelvis.localPosition=originalPosition;
            pelvis.localRotation=originalRotation;
            applied=false;
        }
        void OnDisable() => RemoveOffset();
    }
}
