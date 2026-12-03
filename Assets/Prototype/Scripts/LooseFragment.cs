using UnityEngine;
namespace Aberracion
{
    public sealed class LooseFragment : MonoBehaviour
    {
        Vector3 velocity,spin,originalScale;
        float age;
        public void Launch(Vector3 speed)
        {
            velocity=speed;spin=Random.insideUnitSphere*260;originalScale=transform.localScale;
            Destroy(gameObject,1.6f);
        }
        void Update()
        {
            age+=Time.deltaTime;
            velocity+=Vector3.down*(12*Time.deltaTime);
            transform.position+=velocity*Time.deltaTime;
            transform.Rotate(spin*Time.deltaTime,Space.World);
            transform.localScale=originalScale*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.9f,1.6f,age)));
        }
    }
}
