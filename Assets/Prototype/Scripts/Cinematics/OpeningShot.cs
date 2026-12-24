using UnityEngine;

namespace Aberracion
{
    internal struct OpeningShot
    {
        public float azimuth;
        public float elevation;
        public float size;
        public float fieldOfView;
        public float shift;
        public Vector3 focus;

        public Vector3 Direction => Quaternion.Euler(-elevation, azimuth, 0) * Vector3.forward;

        public void Apply(Camera view, Vector3 tremor)
        {
            float distance = size / Mathf.Tan(fieldOfView * .5f * Mathf.Deg2Rad);
            Quaternion rotation = Quaternion.LookRotation(-Direction);
            view.fieldOfView = fieldOfView;
            view.nearClipPlane = Mathf.Max(.05f, distance - 60);
            view.farClipPlane = distance + 80;
            view.transform.SetPositionAndRotation(focus + Direction * distance + rotation * (Vector3.right * shift + tremor), rotation);
        }

        public static OpeningShot Blend(OpeningShot from, OpeningShot to, float progress)
        {
            float t = Mathf.SmoothStep(0, 1, progress);
            return new OpeningShot
            {
                azimuth = Mathf.Lerp(from.azimuth, to.azimuth, t),
                elevation = Mathf.Lerp(from.elevation, to.elevation, t),
                size = from.size * Mathf.Pow(to.size / from.size, t),
                fieldOfView = from.fieldOfView * Mathf.Pow(to.fieldOfView / from.fieldOfView, t),
                shift = Mathf.Lerp(from.shift, to.shift, t),
                focus = Vector3.Lerp(from.focus, to.focus, t)
            };
        }
    }
}
