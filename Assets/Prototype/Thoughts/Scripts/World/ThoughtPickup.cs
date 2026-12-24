using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtPickup : ThoughtTarget
    {
        public DamageableActor container;
        public Transform visual;
        [Min(0)] public int amount = 1;
        [Min(0)] public float turnsPerSecond = .3f;
        [Min(0)] public float bobHeight = .12f;
        bool collected;
        Vector3 resting;
        public override bool Available => !container.IsAlive && !collected;
        public override Vector3 Point => visual.position;
        protected override void Awake()
        {
            base.Awake();
            resting = visual.localPosition;
        }
        protected override void OnEnable()
        {
            base.OnEnable();
            container.Restored += Refill;
        }
        protected override void OnDisable()
        {
            base.OnDisable();
            container.Restored -= Refill;
        }
        void Refill() => collected = false;
        void Update()
        {
            visual.gameObject.SetActive(Available);
            visual.localRotation = Quaternion.Euler(0, Time.time * turnsPerSecond * 360, 0);
            visual.localPosition = resting + Vector3.up * (Mathf.Sin(Time.time * 2.4f) * bobHeight);
        }
        public override bool Perform(CharacterActionStateMachine performer)
        {
            Face(performer, transform.position);
            collected = true;
            session.ReleaseEnergy(amount, Point, "Fragmento recogido");
            return true;
        }
    }
}
