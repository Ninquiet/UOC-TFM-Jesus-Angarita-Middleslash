using UnityEngine;

namespace Aberracion
{
    public sealed class DefeatGate : MonoBehaviour
    {
        public DamageableActor[] defenders = new DamageableActor[0];
        public BoxCollider barrier;
        public Transform visual;
        [Min(.01f)] public float openingDuration = .55f;
        public bool IsOpen
        {
            get
            {
                foreach (var defender in defenders)
                    if (defender && (!defender.gameObject.activeInHierarchy || defender.IsAlive)) return false;
                return true;
            }
        }
        Vector3 closedPosition;
        float opening;

        void Awake() => closedPosition = visual.localPosition;
        void Update() => Tick(Time.deltaTime);

        public void Refresh() => barrier.enabled = !IsOpen;

        public void Tick(float delta)
        {
            Refresh();
            opening = Mathf.MoveTowards(opening, IsOpen ? 1 : 0, delta / openingDuration);
            visual.localPosition = closedPosition + Vector3.up * (Mathf.SmoothStep(0, 1, opening) * 5);
            visual.gameObject.SetActive(opening < .999f);
        }
    }
}
