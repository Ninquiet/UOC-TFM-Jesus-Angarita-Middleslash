using UnityEngine;

namespace Aberracion
{
    internal sealed class OpeningCamera
    {
        const float NearlyFlat = 2.5f;

        readonly Camera view;
        readonly IsometricCamera follow;
        readonly float gameSize, gameFieldOfView, gameNear, gameFar;
        float shake;

        public OpeningShot Current { get; private set; }
        public Transform View => view.transform;

        public OpeningCamera(IsometricCamera follow)
        {
            this.follow = follow;
            view = follow.GetComponent<Camera>();
            gameSize = view.orthographicSize;
            gameFieldOfView = view.fieldOfView;
            gameNear = view.nearClipPlane;
            gameFar = view.farClipPlane;
            follow.enabled = false;
            view.orthographic = false;
        }

        public OpeningShot GameShot
        {
            get
            {
                Vector3 offset = follow.offset;
                return new OpeningShot
                {
                    azimuth = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg,
                    elevation = Mathf.Asin(offset.normalized.y) * Mathf.Rad2Deg,
                    size = gameSize,
                    fieldOfView = NearlyFlat,
                    focus = follow.target.position
                };
            }
        }

        public void Shake(float strength) => shake = strength;

        public void Show(OpeningShot shot, float delta)
        {
            Current = shot;
            shake = Mathf.MoveTowards(shake, 0, delta * Mathf.Max(.2f, shake) * 3.2f);
            Vector3 tremor = new Vector3(Mathf.PerlinNoise(Time.time * 28, 1) - .5f, Mathf.PerlinNoise(2, Time.time * 28) - .5f, 0) * shake;
            shot.Apply(view, tremor);
        }

        public void Release()
        {
            view.orthographic = true;
            view.orthographicSize = gameSize;
            view.fieldOfView = gameFieldOfView;
            view.nearClipPlane = gameNear;
            view.farClipPlane = gameFar;
            view.transform.SetPositionAndRotation(follow.target.position + follow.offset, Quaternion.LookRotation(-follow.offset));
            follow.enabled = true;
        }
    }
}
