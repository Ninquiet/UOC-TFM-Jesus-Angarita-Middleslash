using System.Collections;
using UnityEngine;

namespace Aberracion
{
    public sealed class EnemyKey : MonoBehaviour
    {
        public DamageableActor actor;
        public ArenaFall fall;
        public KeyGate gate;
        public Transform marker;
        public StageProgression progression;
        bool claimed;
        Vector3 restingPosition;
        Quaternion restingRotation;

        void Awake()
        {
            restingPosition = marker.localPosition;
            restingRotation = marker.localRotation;
        }
        void OnEnable()
        {
            actor.Damaged += OnDamage;
            actor.Restored += Restore;
            fall.Fallen += OnFall;
        }
        void OnDisable()
        {
            actor.Damaged -= OnDamage;
            actor.Restored -= Restore;
            fall.Fallen -= OnFall;
            StopAllCoroutines();
        }
        void Update()
        {
            if (!claimed)
            {
                marker.localPosition = restingPosition + Vector3.up * (Mathf.Sin(Time.time * 3) * .1f);
                marker.Rotate(Vector3.up, 65 * Time.deltaTime, Space.World);
            }
        }
        void OnDamage(float amount)
        {
            if (!actor.IsAlive && !fall.IsFalling && !claimed)
            {
                claimed = true;
                StartCoroutine(FlyToDoor());
            }
        }
        void OnFall()
        {
            if (!claimed)
            {
                marker.gameObject.SetActive(false);
                progression.LostKey(actor);
            }
        }
        IEnumerator FlyToDoor()
        {
            Vector3 start = marker.position;
            int slot=gate.ReserveKeySlot();
            Transform socket=gate.SocketFor(slot);
            for (float t = 0; t < 1; t += Time.deltaTime / .85f)
            {
                marker.position = Vector3.Lerp(start, socket.position, Mathf.SmoothStep(0, 1, t)) +
                    Vector3.up * (Mathf.Sin(t * Mathf.PI) * 2);
                marker.Rotate(Vector3.up, 360 * Time.deltaTime, Space.World);
                yield return null;
            }
            marker.position=socket.position;
            gate.ReceiveKey(slot);
            marker.gameObject.SetActive(false);
        }
        void Restore()
        {
            StopAllCoroutines();
            claimed = false;
            marker.gameObject.SetActive(true);
            marker.localPosition = restingPosition;
            marker.localRotation = restingRotation;
        }
    }
}
