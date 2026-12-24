using System.Collections.Generic;
using UnityEngine;
namespace Aberracion
{
    public sealed class KeyPillar : MonoBehaviour
    {
        public Transform visual;
        public Transform socket;
        public Collider obstacle;
        readonly List<GameObject> fragments=new List<GameObject>();
        ImpactBurst burst;
        public bool IsBroken { get; private set; }
        public void Break()
        {
            if(IsBroken)return;
            IsBroken=true;
            foreach(var mesh in visual.GetComponentsInChildren<MeshRenderer>())
            {
                var part=Instantiate(mesh.gameObject,mesh.transform.position,mesh.transform.rotation);
                part.name="Key pillar fragment";
                part.transform.localScale=mesh.transform.lossyScale;
                Vector3 direction=Vector3.ProjectOnPlane(mesh.bounds.center-socket.position,Vector3.up).normalized;
                part.AddComponent<LooseFragment>().Launch(direction*Random.Range(1,2.4f)+Vector3.up*Random.Range(2,4));
                fragments.Add(part);
            }
            visual.gameObject.SetActive(false);obstacle.enabled=false;
            burst=ImpactBurst.Play(socket.position,transform.forward,new Color(1,.72f,.16f),1.5f);
        }
        public void Restore()
        {
            foreach(var fragment in fragments)if(fragment)Destroy(fragment);
            fragments.Clear();if(burst)Destroy(burst.gameObject);
            IsBroken=false;visual.gameObject.SetActive(true);obstacle.enabled=true;
        }
    }
}
