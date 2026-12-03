using UnityEngine;

namespace Aberracion
{
    public static class StoneRunnerVisualLayout
    {
        public static Transform Root(Transform actor, Animator animator)
        {
            Transform root = animator.transform;
            while (root.parent != actor)
                root = root.parent;
            return root;
        }

        public static void Fit(Transform visual, float height)
        {
            visual.localScale = Vector3.one;
            visual.localPosition = Vector3.zero;
            Bounds bounds = default;
            bool hasBounds = false;
            foreach (var skin in visual.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (!skin.sharedMesh)
                    continue;
                Bounds meshBounds = skin.sharedMesh.bounds;
                Matrix4x4 matrix = visual.worldToLocalMatrix * skin.transform.localToWorldMatrix;
                for (int corner = 0; corner < 8; corner++)
                {
                    Vector3 vertex = meshBounds.center + Vector3.Scale(meshBounds.extents,
                        new Vector3((corner & 1) == 0 ? -1 : 1,
                            (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1));
                    Vector3 point = matrix.MultiplyPoint3x4(vertex);
                    if (!hasBounds)
                    {
                        bounds = new Bounds(point, Vector3.zero);
                        hasBounds = true;
                    }
                    else
                        bounds.Encapsulate(point);
                }
            }
            if (!hasBounds || bounds.size.y < .001f)
                return;
            float scale = height / bounds.size.y;
            visual.localScale = Vector3.one * scale;
            visual.localPosition = new Vector3(-bounds.center.x, -bounds.min.y, -bounds.center.z) * scale;
        }
    }
}

