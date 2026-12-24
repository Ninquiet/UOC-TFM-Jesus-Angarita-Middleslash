using UnityEngine;

namespace Aberracion
{
    [RequireComponent(typeof(Renderer))]
    public sealed class ShaderEffect : MonoBehaviour
    {
        static readonly int ProgressId = Shader.PropertyToID("_Progress");
        static readonly int VisibilityId = Shader.PropertyToID("_Visibility");
        Renderer body;
        MaterialPropertyBlock properties;

        void Awake()
        {
            body = GetComponent<Renderer>();
            properties = new MaterialPropertyBlock();
            Show(0, 0);
        }

        public void Show(float progress, float visibility)
        {
            body.enabled = visibility > .001f;
            properties.SetFloat(ProgressId, progress);
            properties.SetFloat(VisibilityId, visibility);
            body.SetPropertyBlock(properties);
        }

        public void FaceCamera(Transform view, Vector3 position, Vector3 up)
        {
            Vector3 toward = Vector3.ProjectOnPlane(position - view.position, up);
            transform.SetPositionAndRotation(position, Quaternion.LookRotation(toward, up));
        }
    }
}
