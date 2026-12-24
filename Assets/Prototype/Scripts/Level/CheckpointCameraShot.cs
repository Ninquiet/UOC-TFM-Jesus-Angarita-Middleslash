using UnityEngine;

namespace Aberracion
{
    internal sealed class CheckpointCameraShot
    {
        readonly Camera view;
        readonly IsometricCamera follow;
        readonly Vector3 initialPosition;
        readonly float size;
        readonly float fieldOfView;

        public CheckpointCameraShot(Camera view, IsometricCamera follow)
        {
            this.view = view;
            this.follow = follow;
            initialPosition = view.transform.position;
            size = view.orthographicSize;
            fieldOfView = view.fieldOfView;
            follow.enabled = false;
        }

        public void ZoomToward(Transform target, float progress)
        {
            float fraction = Mathf.SmoothStep(0, 1, progress);
            view.orthographicSize = Mathf.Lerp(size, size * .4f, fraction);
            view.fieldOfView = Mathf.Lerp(fieldOfView, fieldOfView * .55f, fraction);
            view.transform.position = Vector3.Lerp(initialPosition, target.position + follow.offset * .55f, fraction);
        }

        public void RestoreAt(Transform target)
        {
            view.orthographicSize = size;
            view.fieldOfView = fieldOfView;
            view.transform.position = target.position + follow.offset;
        }

        public void ResumeFollowing() => follow.enabled = true;
    }
}
