using UnityEngine;

namespace Aberracion
{
    public sealed class EnemyGroundAwareness : MonoBehaviour
    {
        public CollapsingArena arena;
        [Min(0)] public float safetySeconds = 2.5f;
        CapsuleCollider body;
        Vector3? escapePoint;
        float nextSearch;
        public void ResetPlan() { escapePoint=null;nextSearch=0; }
        float Margin => body.radius*Mathf.Max(Mathf.Abs(body.transform.lossyScale.x),Mathf.Abs(body.transform.lossyScale.z))*.8f;
        void Awake()
        {
            body=GetComponentInParent<CapsuleCollider>();
            if(!arena) arena=FindFirstObjectByType<CollapsingArena>();
        }
        public bool IsSafe(Vector3 position,float arrival=0) => !arena || arena.SupportsFor(position,safetySeconds+arrival,Margin);
        public bool AllowsStep(Vector3 from,Vector3 to,float arrival=0)
        {
            if(!arena) return true;
            if(!arena.Supports(to,Margin)) return false;
            if(IsSafe(to,arrival)) return true;
            float origin=arena.TimeUntilCollapse(from),next=arena.TimeUntilCollapse(to);
            return !IsSafe(from,arrival) && next>=origin && next>arrival+.15f;
        }
        public bool CanReach(Vector3 from,Vector3 to,float travelTime,float dwell=0)
        {
            if(!IsSafe(to,travelTime+dwell)) return false;
            int count=Mathf.Max(1,Mathf.CeilToInt(Vector3.Distance(from,to)/.25f));
            Vector3 previous=from;
            for(int i=1;i<=count;i++)
            {
                float progress=(float)i/count;
                Vector3 next=Vector3.Lerp(from,to,progress);
                if(!AllowsStep(previous,next,travelTime*progress)) return false;
                previous=next;
            }
            return true;
        }
        public bool TryEscape(Vector3 origin,float distance,float travelTime,out Vector3 offset,float reserve=0)
        {
            offset=Vector3.zero;
            if(IsSafe(origin,reserve)){escapePoint=null;return false;}
            if(!escapePoint.HasValue && Time.time<nextSearch)return false;
            if(escapePoint.HasValue && Time.time<nextSearch && IsSafe(escapePoint.Value,travelTime+reserve))
            {
                offset=Vector3.ProjectOnPlane(escapePoint.Value-origin,Vector3.up);
                return offset.sqrMagnitude>.01f;
            }
            nextSearch=Time.time+.15f;
            escapePoint=null;
            float best=float.NegativeInfinity;
            for(int ring=1;ring<=3;ring++) for(int i=0;i<16;i++)
            {
                float angle=i*Mathf.PI/8;
                Vector3 candidate=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*distance*ring/3;
                if(!CanReach(origin,origin+candidate,travelTime*ring/3,reserve)) continue;
                float lifetime=arena?Mathf.Min(20,arena.TimeUntilCollapse(origin+candidate)):20;
                float score=lifetime-candidate.magnitude;
                if(score>best){best=score;offset=candidate;}
            }
            if(offset.sqrMagnitude<=.001f)return false;
            escapePoint=origin+offset;
            return true;
        }
    }
}
