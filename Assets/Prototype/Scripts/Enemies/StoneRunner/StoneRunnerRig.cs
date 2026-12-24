using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Aberracion
{
    [DefaultExecutionOrder(-20)]
    public sealed class StoneRunnerRig : MonoBehaviour
    {
        public Animator animator;
        [Min(.01f)] public float visualHeight = 1.65f;
        [HideInInspector] public int visualSetupVersion;
        StoneRunner runner;
        DamageableActor actor;
        AnimationClip run;
        AnimationClip throwing;
        AnimationClip recovery;
        AnimationClip hit;
        PlayableGraph graph;
        AnimationMixerPlayable mixer;
        readonly AnimationClipPlayable[] inputs = new AnimationClipPlayable[2];
        AnimationClip active;
        int slot;
        float blend;
        float runTime;
        Material material;

        void Awake()
        {
            runner = GetComponent<StoneRunner>();
            actor = GetComponent<DamageableActor>();
            var clips = Resources.LoadAll<AnimationClip>("StoneRunner");
            AnimationClip Find(string name) => Array.Find(clips, c => c.name == name ||
                c.name.EndsWith("|" + name, StringComparison.Ordinal));
            run = Find("StoneRun");
            throwing = Find("StoneThrow");
            recovery = Find("StoneRecover");
            hit = Find("StoneHit");
            GameObject model = Resources.Load<GameObject>("StoneRunner");
            if (!model || !run || !throwing || !recovery || !hit)
                throw new InvalidOperationException("StoneRunner model must contain all four animation clips.");

            if (!animator)
                animator = GetComponentInChildren<Animator>(true);
            if (animator)
            {
                animator.applyRootMotion = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                Transform existingVisual = StoneRunnerVisualLayout.Root(transform, animator);
                foreach (Transform child in transform)
                    if (child != existingVisual && child.name == "Stone Runner Visual")
                        child.gameObject.SetActive(false);
                if (runner.visual && runner.visual != existingVisual)
                    runner.visual.gameObject.SetActive(false);
                existingVisual.gameObject.SetActive(true);
                runner.visual = existingVisual;
                ApplyAppearance(animator.GetComponentsInChildren<SkinnedMeshRenderer>());
                return;
            }

            var wrapper = new GameObject("Stone Runner Visual").transform;
            wrapper.SetParent(transform, false);
            var instance = Instantiate(model, wrapper);
            instance.name = "StoneRunner";
            animator = instance.GetComponentInChildren<Animator>();
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            var skins = instance.GetComponentsInChildren<SkinnedMeshRenderer>();
            StoneRunnerVisualLayout.Fit(wrapper, visualHeight);
            if (runner.visual)
                runner.visual.gameObject.SetActive(false);
            runner.visual = wrapper;
            ApplyAppearance(skins);
        }

        void ApplyAppearance(SkinnedMeshRenderer[] skins)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.mainTexture = Resources.Load<Texture2D>("StoneRunner_Albedo");
            foreach (var skin in skins)
            {
                var materials = skin.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                    materials[i] = material;
                skin.sharedMaterials = materials;
                skin.updateWhenOffscreen = true;
            }
            var feedback = GetComponentInChildren<TargetHitVisual>(true);
            if (feedback)
            {
                feedback.body = skins[0];
                feedback.pulseScale = false;
            }
        }

        void OnEnable()
        {
            graph = PlayableGraph.Create("Stone Runner animation");
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            mixer = AnimationMixerPlayable.Create(graph, 2);
            AnimationPlayableOutput.Create(graph, "StoneRunner", animator).SetSourcePlayable(mixer);
            graph.Play();
        }

        void LateUpdate()
        {
            var phase = runner.CurrentPhase;
            AnimationClip clip = phase switch
            {
                StoneRunner.Phase.Aiming => throwing,
                StoneRunner.Phase.Recovering => recovery,
                StoneRunner.Phase.Hit => hit,
                _ => run
            };
            if (clip != active)
            {
                blend = active ? 0 : 1;
                slot = 1 - slot;
                if (inputs[slot].IsValid())
                {
                    graph.Disconnect(mixer, slot);
                    graph.DestroyPlayable(inputs[slot]);
                }
                inputs[slot] = AnimationClipPlayable.Create(graph, clip);
                inputs[slot].SetSpeed(0);
                inputs[slot].SetApplyFootIK(false);
                graph.Connect(inputs[slot], 0, mixer, slot);
                active = clip;
            }

            float delta = Time.deltaTime * (runner.player ? runner.player.EncounterTimeScale : 1f);
            float time;
            if (clip == run)
            {
                if (actor.IsAlive)
                    runTime = Mathf.Repeat(runTime + delta * runner.MovementSpeed / 5.6f, clip.length);
                time = runTime;
            }
            else
            {
                float duration = phase == StoneRunner.Phase.Aiming ? runner.aimDuration :
                    phase == StoneRunner.Phase.Hit ? runner.HitReactionDuration : runner.recoveryDuration;
                time = Mathf.Clamp01(runner.PhaseTime / duration) * clip.length;
            }
            inputs[slot].SetTime(time);
            blend = Mathf.MoveTowards(blend, 1f, delta / .08f);
            mixer.SetInputWeight(slot, blend);
            mixer.SetInputWeight(1 - slot, 1 - blend);
            graph.Evaluate(0);
        }

        void OnDisable()
        {
            if (graph.IsValid())
                graph.Destroy();
            inputs[0] = default;
            inputs[1] = default;
            active = null;
        }

        void OnDestroy() => Destroy(material);
    }
}


