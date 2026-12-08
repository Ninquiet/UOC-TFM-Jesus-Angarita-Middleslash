using UnityEngine;

namespace Aberracion
{
    public enum LessonSignalKind { Direction, Jump, Target, Breath }

    public sealed class LessonSignal : MonoBehaviour
    {
        public StageLesson lesson;
        public LessonSignalKind kind;
        public LineRenderer stroke;
        [Min(.1f)] public float radius = .5f;
        public Color waitingColor = new Color(.4f, .9f, 1, .65f);
        public Color completeColor = new Color(.4f, 1, .55f, .8f);
        public float Opacity { get; set; } = 1;
        Vector3 scale;

        void Awake()
        {
            scale = transform.localScale;
            RefreshGeometry();
        }

        void OnValidate() { if (stroke) RefreshGeometry(); }

        public void RefreshGeometry()
        {
            stroke.useWorldSpace = false;
            bool ring = kind == LessonSignalKind.Target || kind == LessonSignalKind.Breath;
            stroke.loop = ring;
            stroke.positionCount = ring ? 40 : kind == LessonSignalKind.Jump ? 25 : 5;
            for (int i = 0; i < stroke.positionCount; i++)
            {
                Vector3 position;
                if (ring)
                {
                    float angle = i * Mathf.PI * 2 / stroke.positionCount;
                    position = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
                }
                else if (kind == LessonSignalKind.Jump)
                {
                    float progress = i / 24f;
                    position = new Vector3(0, Mathf.Sin(progress * Mathf.PI) * radius, progress * radius * 2);
                }
                else
                {
                    Vector3[] arrow = { new(-.3f, 0, 0), new(0, 0, .4f), new(.3f, 0, 0), new(0, 0, .4f), new(0, 0, -.4f) };
                    position = arrow[i] * radius;
                }
                stroke.SetPosition(i, position);
            }
            stroke.enabled = !Application.isPlaying;
        }

        void LateUpdate()
        {
            stroke.enabled = lesson.IsActive && Opacity > .001f;
            if (!stroke.enabled) return;
            Color color = lesson.IsComplete ? completeColor : waitingColor;
            color.a *= (.7f + Mathf.Sin(Time.time * 2) * .2f) * Opacity;
            stroke.startColor = stroke.endColor = color;
            if (kind == LessonSignalKind.Breath)
            {
                float breath = Mathf.Sin(Time.time * 1.5f) * .08f;
                transform.localScale = scale * (1 + breath);
            }
        }
    }
}
