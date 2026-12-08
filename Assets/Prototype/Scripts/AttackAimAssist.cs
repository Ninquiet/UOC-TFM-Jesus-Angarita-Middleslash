using UnityEngine;

namespace Aberracion
{
    public sealed class AttackAimAssist : MonoBehaviour
    {
        public CharacterActionStateMachine actions;
        public MeleeAttack attack;
        [Range(0,60)] public float maximumAngle = 30;
        readonly Collider[] candidates = new Collider[64];
        readonly RaycastHit[] obstacles = new RaycastHit[32];

        public Vector3 DirectionFor(Vector3 intended)
        {
            Vector3 forward=Vector3.ProjectOnPlane(intended,Vector3.up).normalized;
            if(forward.sqrMagnitude<.001f)forward=actions.transform.forward;
            Vector3 origin=actions.transform.position;
            int count=Physics.OverlapSphereNonAlloc(origin+Vector3.up,attack.reach,candidates,
                Physics.AllLayers,QueryTriggerInteraction.Ignore);
            float best=float.PositiveInfinity;
            Vector3 result=forward;
            for(int i=0;i<count;i++)
            {
                var target=candidates[i].GetComponentInParent<DamageableActor>();
                if(!target || target.team!=CombatTeam.Enemy || !target.IsAlive)continue;
                Vector3 offset=Vector3.ProjectOnPlane(target.transform.position-origin,Vector3.up);
                float distance=offset.magnitude;
                float angle=Vector3.Angle(forward,offset);
                if(distance>attack.reach || distance<.01f || angle>maximumAngle+.001f)continue;
                if(!Visible(origin+Vector3.up,candidates[i].bounds.center,target))continue;
                float score=angle/Mathf.Max(1,maximumAngle)+distance/attack.reach*.35f;
                if(score<best){best=score;result=offset.normalized;}
            }
            return result;
        }
        bool Visible(Vector3 from,Vector3 to,DamageableActor target)
        {
            Vector3 direction=to-from;
            int count=Physics.RaycastNonAlloc(from,direction.normalized,obstacles,direction.magnitude,
                Physics.AllLayers,QueryTriggerInteraction.Ignore);
            float nearest=float.PositiveInfinity;
            Collider first=null;
            for(int i=0;i<count;i++)
            {
                var hit=obstacles[i];
                if(hit.collider.transform.IsChildOf(actions.transform)||hit.distance>=nearest)continue;
                first=hit.collider;nearest=hit.distance;
            }
            return !first || first.GetComponentInParent<DamageableActor>()==target;
        }
    }
}
