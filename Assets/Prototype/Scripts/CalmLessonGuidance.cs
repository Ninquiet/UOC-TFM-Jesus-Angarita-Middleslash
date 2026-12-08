using UnityEngine;

namespace Aberracion
{
    public sealed class CalmLessonGuidance : MonoBehaviour
    {
        public StageLesson lesson;
        public Calm calm;
        public Transform player;
        public LessonSignal circle;
        public Transform figure;
        [Range(0, 1)] public float dismissAt = .5f;
        [Min(.01f)] public float fadeDuration = .65f;
        public bool IsDismissed { get; private set; }
        public float Opacity { get; private set; } = 1;
        Renderer[] renderers;
        Color[] colors;
        MaterialPropertyBlock properties;

        void Awake()
        {
            renderers = figure.GetComponentsInChildren<Renderer>(true);
            colors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++) colors[i] = renderers[i].sharedMaterial.GetColor("_BaseColor");
            properties = new MaterialPropertyBlock();
        }

        void LateUpdate() => Tick(Time.deltaTime);

        public void Tick(float delta)
        {
            if (!lesson.IsActive) return;
            float radius = circle.radius * circle.transform.lossyScale.x;
            bool insideCircle = Vector3.ProjectOnPlane(player.position - circle.transform.position, Vector3.up).sqrMagnitude <= radius * radius;
            if (!IsDismissed && (lesson.IsComplete || (insideCircle && calm.IsCharging && calm.ChargeProgress >= dismissAt)))
                IsDismissed = true;
            if (!IsDismissed) return;
            Opacity = Mathf.MoveTowards(Opacity, 0, delta / fadeDuration);
            circle.Opacity = Opacity;
            for (int i = 0; i < renderers.Length; i++)
            {
                var color = colors[i];
                color.a *= Opacity;
                renderers[i].GetPropertyBlock(properties);
                properties.SetColor("_BaseColor", color);
                renderers[i].SetPropertyBlock(properties);
            }
            if (Opacity <= 0) figure.gameObject.SetActive(false);
        }
    }
}
