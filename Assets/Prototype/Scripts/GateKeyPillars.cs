using UnityEngine;
namespace Aberracion
{
    public sealed class GateKeyPillars : MonoBehaviour
    {
        public KeyPillar prefab;
        public Transform holder;
        public KeyPillar[] pillars=new KeyPillar[0];
        public void Configure(int count)
        {
            if(pillars.Length<count)
            {
                int previous=pillars.Length;System.Array.Resize(ref pillars,count);
                for(int i=previous;i<count;i++)pillars[i]=Instantiate(prefab,holder);
            }
            for(int i=0;i<pillars.Length;i++)
            {
                pillars[i].gameObject.SetActive(i<count);
                pillars[i].transform.localPosition=new Vector3(0,0,count==1?0:Mathf.Lerp(-2.2f,2.2f,(float)i/(count-1)));
            }
        }
        public Transform Socket(int index) => index>=0&&index<pillars.Length?pillars[index].socket:null;
        public void Consume(int index) { if(index>=0&&index<pillars.Length)pillars[index].Break(); }
        public void Restore() { foreach(var pillar in pillars)pillar.Restore(); }
    }
}
