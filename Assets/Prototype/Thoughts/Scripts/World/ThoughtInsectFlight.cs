using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtInsectFlight : MonoBehaviour
    {
        public Transform leftWing;
        public Transform rightWing;
        [Min(0)] public float roaming = 2.2f;
        [Min(0)] public float speed = .55f;
        [Min(0)] public float flapsPerSecond = 7;
        Vector3 home;
        float phase;
        void Awake()
        {
            home = transform.localPosition;
            phase = Mathf.Abs(transform.position.x * 3.1f + transform.position.z * 1.7f);
        }
        void Update()
        {
            float time = Time.time * speed + phase;
            Vector3 next = home + PathAt(time);
            Vector3 heading = Vector3.ProjectOnPlane(PathAt(time + .05f) - PathAt(time), Vector3.up);
            transform.localPosition = next;
            if (heading.sqrMagnitude > .00001f) transform.localRotation = Quaternion.LookRotation(heading);
            float flap = Mathf.Sin(Time.time * flapsPerSecond * Mathf.PI * 2) * 55;
            leftWing.localRotation = Quaternion.Euler(0, 0, flap);
            rightWing.localRotation = Quaternion.Euler(0, 0, -flap);
        }
        Vector3 PathAt(float time) => new Vector3(Mathf.Sin(time) + Mathf.Sin(time * 2.3f) * .35f,
            Mathf.Sin(time * 3.1f) * .16f, Mathf.Sin(time * 1.4f + 1) + Mathf.Cos(time * 2.7f) * .3f) * roaming;
    }
}
