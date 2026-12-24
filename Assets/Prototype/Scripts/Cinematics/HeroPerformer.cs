using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Aberracion
{
    public sealed class HeroPerformer : MonoBehaviour
    {
        public CharacterRigAnimation rig;
        PlayableGraph graph;
        AnimationMixerPlayable mixer;
        readonly AnimationClipPlayable[] slots = new AnimationClipPlayable[2];
        Vector3 restingPosition;
        AnimationClip playing;
        int active;
        float blend = 1, blendDuration;

        public float Height { set => rig.transform.localPosition = restingPosition + Vector3.up * value; }

        void OnEnable()
        {
            restingPosition = rig.transform.localPosition;
            rig.enabled = false;
            graph = PlayableGraph.Create("Opening performance");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            mixer = AnimationMixerPlayable.Create(graph, 2);
            AnimationPlayableOutput.Create(graph, "Pose", rig.animator).SetSourcePlayable(mixer);
            graph.Play();
            playing = null;
        }

        void OnDisable()
        {
            if (graph.IsValid()) graph.Destroy();
            if (!rig) return;
            Height = 0;
            rig.enabled = true;
        }

        public void Play(AnimationClip clip, float transition)
        {
            if (clip == playing) return;
            blendDuration = playing ? transition : 0;
            blend = 0;
            playing = clip;
            active = 1 - active;
            if (slots[active].IsValid())
            {
                graph.Disconnect(mixer, active);
                slots[active].Destroy();
            }
            slots[active] = AnimationClipPlayable.Create(graph, clip);
            slots[active].SetApplyFootIK(false);
            graph.Connect(slots[active], 0, mixer, active);
        }

        void LateUpdate()
        {
            if (!playing) return;
            blend = blendDuration > 0 ? Mathf.MoveTowards(blend, 1, Time.deltaTime / blendDuration) : 1;
            float weight = Mathf.SmoothStep(0, 1, blend);
            mixer.SetInputWeight(active, weight);
            mixer.SetInputWeight(1 - active, slots[1 - active].IsValid() ? 1 - weight : 0);
            graph.Evaluate(Time.deltaTime);
        }
    }
}
