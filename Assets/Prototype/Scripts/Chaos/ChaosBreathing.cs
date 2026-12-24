using UnityEngine;
namespace Aberracion
{
    [DefaultExecutionOrder(100)]
    public sealed class ChaosBreathing : MonoBehaviour
    {
        public Chaos chaos;
        public CharacterActionStateMachine actions;
        public Transform chest;
        public Transform head;
        public Transform leftShoulder;
        public Transform rightShoulder;
        public Transform hand;
        public Transform heldSword;
        [Min(.1f)] public float restingBreathsPerMinute = 14;
        [Min(.1f)] public float stressedBreathsPerMinute = 56;
        [Range(0,10)] public float chestAngle = 7;
        [Tooltip("Desplazamiento máximo del pecho en metros de mundo, independiente de la escala del rig.")]
        [Range(0,.04f)] public float chestLift = .018f;
        [Range(0,.04f)] public float deepBreathLift = .025f;
        [Range(0,12)] public float forwardTension = 6;
        [Range(0,.04f)] public float shoulderLift = .022f;
        [Range(0,10)] public float nervousHeadAngle = 5;
        public float Agitation => agitation;
        Transform[] bones;
        Quaternion[] rotations;
        Vector3[] positions;
        bool applied;
        float phase;
        float intensity;
        float agitation;
        float recovery;
        void Awake()
        {
            bones = new[]{chest,head,leftShoulder,rightShoulder,heldSword};
            rotations = new Quaternion[bones.Length];
            positions = new Vector3[bones.Length];
        }
        void Update() => RemoveOffsets();
        void LateUpdate()
        {
            bool fallen = actions.Phase == CharacterActionPhase.Falling ||
                actions.Phase == CharacterActionPhase.Dying ||
                actions.Phase == CharacterActionPhase.Knockdown ||
                actions.Phase == CharacterActionPhase.GetUp;
            if (fallen) { intensity = 0; return; }
            bool free = actions.Phase == CharacterActionPhase.Sheathed || actions.Phase == CharacterActionPhase.Drawn;
            float charge = chaos.calm.ChargeProgress;
            agitation = Mathf.MoveTowards(agitation,chaos.Progress*(1-charge),Time.deltaTime*.7f);
            recovery = Mathf.MoveTowards(recovery,chaos.calm.IsCharging && charge < .999f ? 1 : 0,Time.deltaTime);
            float target = (.12f + Mathf.Max(agitation,recovery*.6f)*.88f) * (free ? 1 : .18f);
            intensity = Mathf.MoveTowards(intensity,target,Time.deltaTime*2);
            float rate = Mathf.Lerp(Mathf.Lerp(restingBreathsPerMinute,8,recovery),stressedBreathsPerMinute,agitation);
            phase += Time.deltaTime * rate/60*Mathf.PI*2;
            float breath = Mathf.Sin(phase);
            for(int i=0;i<bones.Length;i++) if(bones[i])
            {
                rotations[i]=bones[i].localRotation;
                positions[i]=bones[i].localPosition;
            }
            Transform carrier=actions.WeaponIsSheathed?chest:hand;
            Vector3 carrierPosition=carrier.position;
            Quaternion carrierRotation=carrier.rotation;
            if(chest)
            {
                float lean = (agitation*forwardTension + breath*chestAngle*intensity)*(free?1:.18f);
                chest.rotation = Quaternion.AngleAxis(lean,actions.transform.right)*chest.rotation;
                float amplitude = Mathf.Lerp(chestLift,deepBreathLift,recovery);
                Offset(chest,Vector3.up*((breath+1)*.5f*amplitude*intensity));
            }
            float nervous = (Mathf.PerlinNoise(Time.time*1.7f,3)-.5f)*2*agitation*(free?1:.1f);
            if(head) head.rotation = Quaternion.AngleAxis(nervous*nervousHeadAngle,actions.transform.up)*
                Quaternion.AngleAxis(-breath*chestAngle*.35f*intensity,actions.transform.right)*head.rotation;
            Vector3 shoulders = Vector3.up*(agitation*shoulderLift*(free?1:.18f));
            Offset(leftShoulder,shoulders);
            Offset(rightShoulder,shoulders);
            CarrySword(carrier,carrierPosition,carrierRotation);
            applied=true;
        }
        void CarrySword(Transform carrier,Vector3 previousPosition,Quaternion previousRotation)
        {
            Quaternion turn=carrier.rotation*Quaternion.Inverse(previousRotation);
            heldSword.SetPositionAndRotation(carrier.position+turn*(heldSword.position-previousPosition),turn*heldSword.rotation);
        }
        static void Offset(Transform bone,Vector3 worldOffset)
        {
            if(bone) bone.localPosition += bone.parent ? bone.parent.InverseTransformVector(worldOffset) : worldOffset;
        }
        void RemoveOffsets()
        {
            if(!applied) return;
            for(int i=0;i<bones.Length;i++) if(bones[i])
            {
                bones[i].localRotation=rotations[i];
                bones[i].localPosition=positions[i];
            }
            applied=false;
        }
        void OnDisable() => RemoveOffsets();
    }
}
