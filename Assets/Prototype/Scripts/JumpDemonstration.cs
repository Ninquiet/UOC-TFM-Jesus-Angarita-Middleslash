using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Aberracion
{
    public sealed class JumpDemonstration : MonoBehaviour
    {
        public StageLesson lesson;
        public Animator animator;
        public Transform visual;
        public Vector3 launch;
        public Vector3 landing;
        [Min(.1f)] public float duration = .85f;
        [Min(0)] public float height = 1.6f;
        [Min(.1f)] public float triggerDistance = 4;
        bool played;
        bool playing;
        float elapsed;
        PlayableGraph graph;
        AnimationClipPlayable pose;
        AnimationClip rise;
        AnimationClip fall;
        AnimationClip land;

        void OnEnable()
        {
            lesson.AttemptStarted += ResetAttempt;
            var clips = Resources.LoadAll<AnimationClip>("PlayerJump");
            rise = Array.Find(clips, clip => clip.name.EndsWith("JumpRiseSheathed", StringComparison.Ordinal));
            fall = Array.Find(clips, clip => clip.name.EndsWith("JumpFallSheathed", StringComparison.Ordinal));
            land = Array.Find(clips, clip => clip.name.EndsWith("JumpLandSheathed", StringComparison.Ordinal));
            visual.gameObject.SetActive(false);
        }

        public void ResetAttempt()
        {
            played = playing = false;
            elapsed = 0;
            visual.gameObject.SetActive(false);
            DestroyGraph();
        }

        void Update()
        {
            if (!lesson.IsActive || lesson.IsComplete)
            {
                visual.gameObject.SetActive(false);
                return;
            }
            if (!played && Vector3.Distance(lesson.stage.progression.player.transform.position, launch) <= triggerDistance)
            {
                played = playing = true;
                visual.gameObject.SetActive(true);
                graph = PlayableGraph.Create("Jump demonstration");
                graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                pose = AnimationClipPlayable.Create(graph, rise);
                AnimationPlayableOutput.Create(graph, "Jump silhouette", animator).SetSourcePlayable(pose);
                animator.applyRootMotion = false;
                graph.Play();
            }
            if (!playing) return;
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            transform.position = Vector3.Lerp(launch, landing, progress) + Vector3.up * (Mathf.Sin(progress * Mathf.PI) * height);
            transform.rotation = Quaternion.LookRotation(landing - launch);
            var clip = progress >= 1 ? land : progress >= .5f ? fall : rise;
            if (pose.GetAnimationClip() != clip)
            {
                pose.Destroy();
                pose = AnimationClipPlayable.Create(graph, clip);
                graph.GetOutput(0).SetSourcePlayable(pose);
            }
            float clipProgress = progress >= 1 ? Mathf.Clamp01((elapsed - duration) / .25f) :
                progress >= .5f ? (progress - .5f) * 2 : progress * 2;
            if (pose.IsValid() && clip) pose.SetTime(clipProgress * clip.length);
            graph.Evaluate(0);
            if (elapsed >= duration + .6f)
            {
                playing = false;
                visual.gameObject.SetActive(false);
                DestroyGraph();
            }
        }

        void DestroyGraph() { if (graph.IsValid()) graph.Destroy(); }
        void OnDisable()
        {
            lesson.AttemptStarted -= ResetAttempt;
            DestroyGraph();
        }
    }
}
