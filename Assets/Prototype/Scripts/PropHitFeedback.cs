using UnityEngine;
namespace Aberracion
{
    public sealed class PropHitFeedback : MonoBehaviour
    {
        public DamageableActor actor;
        public Transform intactVisual;
        [Range(0,8)] public float shakeAngle=3.5f;
        Quaternion resting;
        Transform player;
        float age=1;
        Vector3 axis;
        void Awake()
        {
            resting=intactVisual.localRotation;
            var actions=FindFirstObjectByType<CharacterActionStateMachine>();
            if(actions)player=actions.transform;
        }
        void OnEnable(){actor.Damaged+=OnDamage;actor.Restored+=ResetPose;}
        void OnDisable(){actor.Damaged-=OnDamage;actor.Restored-=ResetPose;ResetPose();}
        void OnDamage(float amount)
        {
            Vector3 source=player?player.position+Vector3.up:actor.transform.position+Vector3.forward;
            Vector3 point=actor.GetComponent<Collider>().ClosestPoint(source);
            Vector3 direction=Vector3.ProjectOnPlane(point-actor.transform.position,Vector3.up).normalized;
            ImpactBurst.Play(point,direction,new Color(.72f,.6f,.8f),actor.IsAlive ? 1f : 1.4f);
            if(!actor.IsAlive)return;
            ResetPose();axis=intactVisual.InverseTransformDirection(player?player.right:Vector3.right);age=0;
        }
        void LateUpdate()
        {
            if(age>=.35f)return;
            age+=Time.deltaTime;
            intactVisual.localRotation=resting*Quaternion.AngleAxis(Mathf.Sin(age*45)*Mathf.Exp(-age*12)*shakeAngle,axis);
            if(age>=.35f)ResetPose();
        }
        void ResetPose(){age=1;if(intactVisual)intactVisual.localRotation=resting;}
    }
}
