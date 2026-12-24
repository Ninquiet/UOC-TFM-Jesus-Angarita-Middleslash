using UnityEngine;

namespace Aberracion
{
    public sealed class CalmLessonGuidance : MonoBehaviour
    {
        static readonly int Invitation = Shader.PropertyToID("_Invitation");
        static readonly int Presence = Shader.PropertyToID("_Presence");
        static readonly int Charge = Shader.PropertyToID("_Charge");
        static readonly int Bloom = Shader.PropertyToID("_Bloom");
        static readonly int Visibility = Shader.PropertyToID("_Visibility");
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        public StageLesson lesson;
        public Calm calm;
        public Transform player;
        [Min(.5f)] public float radius = 2;
        public Renderer ground;
        public Renderer lightShaft;
        public Transform silhouette;
        public Transform figure;
        public LessonSignal[] exitSignals = new LessonSignal[0];
        [Min(.05f)] public float responseDuration = .45f;
        [Min(.1f)] public float bloomDuration = 1.6f;

        float invitation = 1, presence, charge, bloom;
        MaterialPropertyBlock properties;
        CalmWaves aura;
        TintedFade silhouetteFade, figureFade;

        void Awake()
        {
            properties = new MaterialPropertyBlock();
            aura = player.GetComponentInChildren<CalmWaves>(true);
            silhouetteFade = new TintedFade(silhouette, BaseColor);
            figureFade = new TintedFade(figure, BaseColor);
        }
        void OnEnable() => lesson.AttemptStarted += Restart;
        void OnDisable() => lesson.AttemptStarted -= Restart;
        void Restart()
        {
            invitation = 1;
            presence = charge = bloom = 0;
        }

        public bool Contains(Vector3 point) =>
            Vector3.ProjectOnPlane(point - transform.position, Vector3.up).sqrMagnitude <= radius * radius;

        void LateUpdate() => Tick(Time.deltaTime);

        public void Tick(float delta)
        {
            bool complete = lesson.IsComplete;
            bool occupied = Contains(player.position);
            float step = delta / responseDuration;
            invitation = Mathf.MoveTowards(invitation, occupied || complete ? 0 : 1, step);
            presence = Mathf.MoveTowards(presence, occupied || complete ? 1 : 0, step);
            charge = Mathf.MoveTowards(charge, complete ? 1 : occupied ? calm.StillnessProgress : 0, delta * 2.5f);
            if (complete) bloom = Mathf.MoveTowards(bloom, 1, delta / bloomDuration);
            float visibility = lesson.IsActive ? 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.35f, 1, bloom)) : 0;
            Apply(ground, visibility);
            Apply(lightShaft, visibility);
            silhouetteFade.Apply(invitation * visibility * (.75f + .25f * Mathf.Sin(Time.time * 1.6f)));
            figureFade.Apply(visibility);
            aura.Petals = lesson.IsActive ? 1 - presence * visibility : 1;
            foreach (var signal in exitSignals) signal.Opacity = bloom;
        }

        void Apply(Renderer target, float visibility)
        {
            target.enabled = visibility > .001f;
            target.GetPropertyBlock(properties);
            properties.SetFloat(Invitation, invitation);
            properties.SetFloat(Presence, presence);
            properties.SetFloat(Charge, charge);
            properties.SetFloat(Bloom, bloom);
            properties.SetFloat(Visibility, visibility);
            target.SetPropertyBlock(properties);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
