using UnityEngine;

namespace Aberracion
{
    public sealed class CalmWaves : MonoBehaviour
    {
        static readonly int FlowId = Shader.PropertyToID("_Flow");
        static readonly int CalmId = Shader.PropertyToID("_Calm");
        static readonly int SettleId = Shader.PropertyToID("_Settle");
        static readonly int RestId = Shader.PropertyToID("_Rest");
        static readonly int PetalsId = Shader.PropertyToID("_Petals");
        static readonly int VisibilityId = Shader.PropertyToID("_Visibility");

        public Calm calm;
        public Transform center;
        public DamageableActor actor;
        public Renderer aura;
        public Renderer motes;
        [Min(0)] public float appearanceDelay = .5f;
        [Min(.01f)] public float fadeIn = .6f;
        [Min(.01f)] public float fadeOnMovement = .35f;
        [Min(0)] public float agitatedFlow = 1.5f;
        [Min(0)] public float calmFlow = .5f;
        [Min(.1f)] public float settleDuration = 1.5f;
        [Min(0)] public float groundOffset = .09f;
        public float Petals { get; set; } = 1;
        public float Visibility { get; private set; }
        public float Serenity { get; private set; }
        public bool Settled { get; private set; }

        float flow, settle, rest;
        Vector3 origin;
        MaterialPropertyBlock properties;

        void Awake() => properties = new MaterialPropertyBlock();
        void OnEnable()
        {
            actor.Restored += Clear;
            Clear();
        }
        void OnDisable()
        {
            actor.Restored -= Clear;
            Clear();
        }

        void LateUpdate() => Tick(Time.deltaTime);

        public void Tick(float delta)
        {
            bool charging = calm.IsCharging && calm.StationarySeconds >= appearanceDelay && actor.IsAlive;
            Visibility = Mathf.MoveTowards(Visibility, charging ? 1 : 0, delta / (charging ? fadeIn : fadeOnMovement));
            if (charging)
            {
                origin = center.position;
                Serenity = calm.StillnessProgress;
                Settled = calm.ChargeProgress >= .999f;
            }
            if (Visibility <= 0) Settled = false;
            settle = Settled ? Mathf.MoveTowards(settle, 1, delta / settleDuration) : 0;
            rest = Mathf.MoveTowards(rest, Settled ? 1 : 0, delta / settleDuration);
            flow += delta * Mathf.Lerp(agitatedFlow, calmFlow, Serenity);
            transform.SetPositionAndRotation(origin + Vector3.up * groundOffset, Quaternion.identity);
            Apply(aura);
            Apply(motes);
        }

        void Apply(Renderer target)
        {
            target.enabled = Visibility > 0;
            target.GetPropertyBlock(properties);
            properties.SetFloat(FlowId, flow);
            properties.SetFloat(CalmId, Serenity);
            properties.SetFloat(SettleId, settle);
            properties.SetFloat(RestId, rest);
            properties.SetFloat(PetalsId, Petals);
            properties.SetFloat(VisibilityId, Mathf.SmoothStep(0, 1, Visibility));
            target.SetPropertyBlock(properties);
        }

        void Clear()
        {
            Visibility = Serenity = settle = rest = 0;
            Settled = false;
            aura.enabled = motes.enabled = false;
        }
    }
}
