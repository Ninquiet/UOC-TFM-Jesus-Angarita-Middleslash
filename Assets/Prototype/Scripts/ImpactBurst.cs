using UnityEngine;
namespace Aberracion
{
    public sealed class ImpactBurst : MonoBehaviour
    {
        public ParticleSystem chunks;
        public ParticleSystem dust;
        public LineRenderer shockwave;
        Color tint;
        float age;
        float strength;
        Vector3 horizontal,vertical;
        public static ImpactBurst Play(Vector3 position,Vector3 outward,Color color,float strength=1)
        {
            var prefab=Resources.Load<ImpactBurst>("ImpactBurst");
            if(!prefab)return null;
            var effect=Instantiate(prefab,position,Quaternion.LookRotation((Vector3.up*.8f+outward*.4f).normalized));
            effect.Initialize(color,strength);
            return effect;
        }
        void Initialize(Color color,float amount)
        {
            tint=color;strength=amount;
            var main=chunks.main;main.startColor=new ParticleSystem.MinMaxGradient(color*.65f,color);
            main.startSpeed=new ParticleSystem.MinMaxCurve(2*amount,4*amount);
            main.startSize=new ParticleSystem.MinMaxCurve(.045f*amount,.13f*amount);
            var d=dust.main;d.startColor=new Color(color.r,color.g,color.b,.35f);
            var camera=Camera.main;
            horizontal=camera?camera.transform.right:Vector3.right;
            vertical=camera?camera.transform.up:Vector3.up;
            chunks.Play();dust.Play();Destroy(gameObject,2.2f);
        }
        void Update()
        {
            age+=Time.deltaTime;
            float alpha=Mathf.Clamp01(1-age/.32f);
            shockwave.enabled=alpha>0;
            if(alpha<=0)return;
            shockwave.startColor=shockwave.endColor=new Color(tint.r,tint.g,tint.b,alpha*.65f);
            float radius=Mathf.Lerp(.08f,.85f*strength,age/.32f);
            for(int i=0;i<shockwave.positionCount;i++)
            {
                float angle=i*Mathf.PI*2/(shockwave.positionCount-1);
                shockwave.SetPosition(i,transform.position+(horizontal*Mathf.Cos(angle)+vertical*Mathf.Sin(angle))*radius);
            }
        }
    }
}
