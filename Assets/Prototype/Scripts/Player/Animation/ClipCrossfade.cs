using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Aberracion
{
    internal sealed class ClipCrossfade
    {
        const int GuardSlot = 2;
        readonly AnimationClipPlayable[] inputs = new AnimationClipPlayable[2];
        PlayableGraph graph;
        AnimationMixerPlayable mixer;
        int activeSlot;
        float blend;
        public AnimationClip Active { get; private set; }

        public ClipCrossfade(Animator animator, GuardLocomotion guard, AnimationClip guardWalk)
        {
            graph = PlayableGraph.Create("Character rig");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            mixer = AnimationMixerPlayable.Create(graph, 3);
            if (guard) graph.Connect(guard.Create(graph, guardWalk), 0, mixer, GuardSlot);
            AnimationPlayableOutput.Create(graph, "Character pose", animator).SetSourcePlayable(mixer);
            graph.Play();
        }

        public void Change(AnimationClip clip)
        {
            blend = Active ? 0 : 1;
            activeSlot = 1 - activeSlot;
            if (inputs[activeSlot].IsValid())
            {
                graph.Disconnect(mixer, activeSlot);
                graph.DestroyPlayable(inputs[activeSlot]);
            }
            var input = AnimationClipPlayable.Create(graph, clip);
            input.SetSpeed(0);
            input.SetApplyFootIK(false);
            graph.Connect(input, 0, mixer, activeSlot);
            inputs[activeSlot] = input;
            Active = clip;
        }

        public void Evaluate(float time, float fade, float guardWeight)
        {
            inputs[activeSlot].SetTime(time);
            blend = Mathf.MoveTowards(blend, 1, fade);
            mixer.SetInputWeight(activeSlot, blend * (1 - guardWeight));
            mixer.SetInputWeight(1 - activeSlot, (1 - blend) * (1 - guardWeight));
            mixer.SetInputWeight(GuardSlot, guardWeight);
            graph.Evaluate(0);
        }

        public void Release()
        {
            if (graph.IsValid()) graph.Destroy();
        }
    }
}
