using UnityEngine;

namespace Aberracion
{
    [DefaultExecutionOrder(120)]
    public sealed class ChaosEarExpression : MonoBehaviour
    {
        public ChaosBreathing breathing;
        public SkinnedMeshRenderer head;
        [Range(0,100)] public float relaxedWeight = 100;
        [Range(0,100)] public float alertFlickWeight = 85;
        [Min(.1f)] public float relaxedFrequency = .15f;
        [Min(.1f)] public float alertFrequency = 2.2f;
        [Min(.1f)] public float transitionSeconds = .8f;
        int relaxLeft, relaxRight, flickLeft, flickRight;
        float tension;
        float phase;
        float[] previous;
        bool ready;

        void Awake()
        {
            if(!head || !head.sharedMesh) return;
            var mesh=head.sharedMesh;
            relaxLeft=mesh.GetBlendShapeIndex("EarRelaxLeft");
            relaxRight=mesh.GetBlendShapeIndex("EarRelaxRight");
            flickLeft=mesh.GetBlendShapeIndex("EarFlickLeft");
            flickRight=mesh.GetBlendShapeIndex("EarFlickRight");
            ready=relaxLeft>=0&&relaxRight>=0&&flickLeft>=0&&flickRight>=0;
            if(ready) previous=new[]{head.GetBlendShapeWeight(relaxLeft),head.GetBlendShapeWeight(relaxRight),
                head.GetBlendShapeWeight(flickLeft),head.GetBlendShapeWeight(flickRight)};
        }
        void LateUpdate()
        {
            if(!ready) return;
            var state=breathing.actions.Phase;
            bool fallen=state==CharacterActionPhase.Falling || state==CharacterActionPhase.Dying ||
                state==CharacterActionPhase.Knockdown || state==CharacterActionPhase.GetUp;
            float target=fallen?0:breathing.Agitation;
            tension=Mathf.MoveTowards(tension,target,Time.deltaTime/transitionSeconds);
            phase+=Time.deltaTime*Mathf.Lerp(relaxedFrequency,alertFrequency,tension);
            float left=Mathf.Max(0,Mathf.Sin(phase*Mathf.PI*2+Mathf.Sin(phase*.7f)*.4f));
            float right=Mathf.Max(0,Mathf.Sin(phase*Mathf.PI*2+1.9f+Mathf.Sin(phase*.9f)*.6f));
            head.SetBlendShapeWeight(relaxLeft,(1-tension)*relaxedWeight);
            head.SetBlendShapeWeight(relaxRight,(1-tension)*relaxedWeight);
            head.SetBlendShapeWeight(flickLeft,left*left*alertFlickWeight*tension);
            head.SetBlendShapeWeight(flickRight,right*right*alertFlickWeight*tension);
        }
        void OnDisable()
        {
            if(!ready) return;
            head.SetBlendShapeWeight(relaxLeft,previous[0]);
            head.SetBlendShapeWeight(relaxRight,previous[1]);
            head.SetBlendShapeWeight(flickLeft,previous[2]);
            head.SetBlendShapeWeight(flickRight,previous[3]);
        }
    }
}
