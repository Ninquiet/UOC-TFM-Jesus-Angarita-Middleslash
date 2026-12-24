using UnityEngine;
using UnityEngine.Playables;

namespace Aberracion
{
    public sealed class IdleSilhouette : MonoBehaviour
    {
        public Animator animator;
        public AnimationClip pose;
        PlayableGraph graph;

        void OnEnable()
        {
            animator.applyRootMotion = false;
            AnimationPlayableUtilities.PlayClip(animator, pose, out graph);
        }
        void OnDisable() { if (graph.IsValid()) graph.Destroy(); }
    }
}
