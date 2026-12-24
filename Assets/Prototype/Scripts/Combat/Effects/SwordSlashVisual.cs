using UnityEngine;

namespace Aberracion
{
    public sealed class SwordSlashVisual : MonoBehaviour
    {
        static readonly int HeadId = Shader.PropertyToID("_Head");
        static readonly int FadeId = Shader.PropertyToID("_Fade");
        static readonly int ColorId = Shader.PropertyToID("_BaseColor");

        MeshFilter filter;
        MeshRenderer body;
        Material material;
        float duration;
        float fade = 1;

        public static SwordSlashVisual Create(Color color)
        {
            var slash = new GameObject("Sword slash").AddComponent<SwordSlashVisual>();
            slash.filter = slash.gameObject.AddComponent<MeshFilter>();
            slash.body = slash.gameObject.AddComponent<MeshRenderer>();
            slash.material = new Material(Resources.Load<Shader>("SwordSlash"));
            slash.material.SetColor(ColorId, color);
            slash.body.sharedMaterial = slash.material;
            slash.body.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            slash.body.receiveShadows = false;
            slash.body.enabled = false;
            return slash;
        }

        internal void Follow(SlashArc arc, Transform root, float strikeProgress, float lingerDuration)
        {
            filter.sharedMesh = arc.Mesh;
            transform.SetPositionAndRotation(root.position, root.rotation);
            transform.localScale = root.lossyScale;
            duration = Mathf.Max(.01f, lingerDuration);
            fade = 0;
            Draw(arc.TravelAt(strikeProgress));
        }

        internal void Release(float delta)
        {
            if (!body.enabled) return;
            fade = Mathf.MoveTowards(fade, 1, delta / duration);
            if (fade >= 1) Hide();
            else Draw(1);
        }

        internal void Hide() => body.enabled = false;

        void Draw(float head)
        {
            body.enabled = true;
            material.SetFloat(HeadId, head);
            material.SetFloat(FadeId, fade);
        }

        void OnDestroy() => Destroy(material);
    }
}
