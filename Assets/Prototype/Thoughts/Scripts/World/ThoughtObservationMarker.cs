using UnityEngine;

namespace Aberracion.Thoughts
{
    [RequireComponent(typeof(LineRenderer))]
    public sealed class ThoughtObservationMarker : MonoBehaviour
    {
        [Min(.1f)] public float radius = 1.15f;
        public float Opacity { get; set; } = .12f;
        LineRenderer stroke;
        void Awake()
        {
            stroke = GetComponent<LineRenderer>();
            stroke.useWorldSpace = false;
            stroke.loop = true;
            stroke.positionCount = 48;
            for (int i = 0; i < 48; i++)
            {
                float angle = i * Mathf.PI * 2 / 48;
                stroke.SetPosition(i, new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius);
            }
        }
        void LateUpdate()
        {
            stroke.enabled = Opacity > .001f;
            Color color = new Color(.45f, .92f, 1, Opacity);
            stroke.startColor = stroke.endColor = color;
        }
    }
}
