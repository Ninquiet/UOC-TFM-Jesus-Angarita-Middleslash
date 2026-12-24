using UnityEngine;
using System.Collections.Generic;

namespace Aberracion
{
    public sealed class KeyGate : MonoBehaviour
    {
        [Min(0)] public int requiredKeys = 2;
        public Collider barrier;
        public Transform door;
        public TextMesh counter;
        public Transform keySocket;
        public GateKeyPillars keyPillars;
        [Min(.1f)] public float openingHeight = 3.5f;
        readonly HashSet<int> delivered=new HashSet<int>();
        int reserved;
        public int Collected { get; private set; }
        public bool IsOpen => !lessonLocked && Collected >= requiredKeys;
        bool lessonLocked;
        public void SetLessonLock(bool locked) { lessonLocked = locked; Refresh(); }
        Vector3 closedPosition;

        void Awake()
        {
            closedPosition=door.localPosition;
            if(keyPillars)keyPillars.Configure(requiredKeys);
        }
        public int ReserveKeySlot() => Mathf.Min(requiredKeys-1,reserved++);
        public Transform SocketFor(int index) => keyPillars?keyPillars.Socket(index):keySocket;
        void Start() => Refresh();
        void Update()
        {
            Vector3 desired = closedPosition + (IsOpen ? Vector3.up * openingHeight : Vector3.zero);
            door.localPosition = Vector3.MoveTowards(door.localPosition, desired, Time.deltaTime * 4);
            if (counter && Camera.main)
                counter.transform.rotation = Camera.main.transform.rotation;
        }

        public void ReceiveKey(int slot=-1)
        {
            if(slot<0){slot=0;while(slot<requiredKeys&&delivered.Contains(slot))slot++;}
            if(slot>=requiredKeys || !delivered.Add(slot))return;
            reserved=Mathf.Max(reserved,slot+1);
            if(keyPillars)keyPillars.Consume(slot);
            Collected = Mathf.Min(requiredKeys, Collected + 1);
            Refresh();
        }

        public void ResetGate()
        {
            Collected = 0;
            reserved=0;delivered.Clear();
            if(keyPillars)keyPillars.Restore();
            door.localPosition = closedPosition;
            Refresh();
        }

        void Refresh()
        {
            barrier.enabled = !IsOpen;
            if (counter)
                counter.text = IsOpen ? "ABIERTO" : $"{Collected} / {requiredKeys} llaves";
        }
    }
}
