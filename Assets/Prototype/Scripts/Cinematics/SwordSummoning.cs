using System.Collections.Generic;
using UnityEngine;

namespace Aberracion
{
    [DefaultExecutionOrder(105)]
    public sealed class SwordSummoning : MonoBehaviour
    {
        static readonly int RevealId = Shader.PropertyToID("_Reveal");
        static readonly int EnergyId = Shader.PropertyToID("_Energy");
        static readonly int OriginId = Shader.PropertyToID("_AxisOrigin");
        static readonly int AxisId = Shader.PropertyToID("_Axis");
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        public RigSwordAttachment sword;
        public SwordGlow glow;
        public Shader formingShader;
        public ShaderEffect circle, rift, flash;
        public CalmMotes motes;
        [Min(.1f)] public float distance = 1.05f;

        readonly Dictionary<Renderer, Material[]> finished = new Dictionary<Renderer, Material[]>();
        readonly List<Material> forming = new List<Material>();
        ShaderEffect sparks;
        Transform hero, view;
        bool directing;
        float arrival, reveal, energy;

        Transform Weapon => sword.weapon;
        Vector3 FloatingGrip => hero.position + hero.forward * distance + Vector3.up * (.78f + Mathf.Sin(Time.time * 2) * .03f);
        Quaternion FloatingRotation => Quaternion.LookRotation(Vector3.up * .82f + hero.forward * .57f, hero.right);

        public void Prepare(Transform performer, Transform camera)
        {
            hero = performer;
            view = camera;
            sparks = motes.GetComponent<ShaderEffect>();
            foreach (var part in glow.parts) finished[part] = part.sharedMaterials;
        }

        public void SetVisible(bool visible)
        {
            foreach (var part in finished.Keys) part.enabled = visible;
        }

        public void Begin()
        {
            foreach (var part in finished)
            {
                var materials = new Material[part.Value.Length];
                for (int i = 0; i < materials.Length; i++)
                {
                    materials[i] = new Material(formingShader);
                    materials[i].SetColor(BaseColor, part.Value[i].GetColor(BaseColor));
                    forming.Add(materials[i]);
                }
                part.Key.SetPropertyBlock(null);
                part.Key.sharedMaterials = materials;
            }
            directing = true;
            arrival = reveal = 0;
            energy = 1;
            glow.enabled = false;
            circle.transform.position = hero.position + hero.forward * distance + Vector3.up * .05f;
            motes.transform.position = circle.transform.position;
        }

        public void Form(float progress)
        {
            circle.Show(Mathf.Clamp01(progress / .35f), Mathf.Clamp01(progress * 6));
            float opening = Mathf.InverseLerp(.22f, .5f, progress);
            rift.Show(opening, Mathf.Clamp01(opening * 3) * (1 - Mathf.InverseLerp(.72f, 1, progress)));
            sparks.Show(progress, Mathf.InverseLerp(.05f, .3f, progress));
            reveal = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.42f, .92f, progress));
            energy = 1 - .75f * Mathf.InverseLerp(.7f, 1, progress);
            SetVisible(progress > .42f);
        }

        public void Deliver(float progress)
        {
            arrival = progress * progress * (3 - 2 * progress);
            energy = Mathf.Lerp(.25f, .7f, progress);
            circle.Show(1, 1 - progress * .5f);
        }

        public void Seize(float progress)
        {
            if (forming.Count > 0) Complete();
            flash.FaceCamera(view, sword.grip.position, Vector3.up);
            flash.Show(progress, 1 - progress);
            circle.Show(1, .5f * (1 - progress));
            sparks.Show(1, 1 - progress);
            glow.Boost = 2.2f * (1 - progress) * (1 - progress);
        }

        public void Dismiss(float progress)
        {
            arrival = 1;
            float fading = Mathf.InverseLerp(.15f, .9f, progress);
            reveal = 1 - Mathf.SmoothStep(0, 1, fading);
            energy = Mathf.Lerp(.2f, 1, fading);
            sparks.Show(progress, Mathf.Sin(progress * Mathf.PI));
            SetVisible(progress < .9f);
        }

        public void Complete()
        {
            foreach (var part in finished) part.Key.sharedMaterials = part.Value;
            foreach (var material in forming) Destroy(material);
            forming.Clear();
            directing = false;
            glow.enabled = true;
            glow.Boost = 0;
            SetVisible(true);
            foreach (var effect in new[] { circle, rift, flash, sparks }) effect.Show(0, 0);
        }

        void LateUpdate()
        {
            if (!directing) return;
            Vector3 grip = Vector3.Lerp(FloatingGrip, sword.grip.position, arrival) + Vector3.up * (Mathf.Sin(arrival * Mathf.PI) * .18f);
            Weapon.SetPositionAndRotation(grip, Quaternion.Slerp(FloatingRotation, Weapon.rotation, arrival));
            float length = Weapon.lossyScale.z;
            rift.FaceCamera(view, grip + Weapon.forward * (1.25f * length), Weapon.forward);
            foreach (var material in forming)
            {
                material.SetFloat(RevealId, reveal);
                material.SetFloat(EnergyId, energy);
                material.SetVector(OriginId, grip + Weapon.forward * (1.25f * length));
                material.SetVector(AxisId, Weapon.forward / (1.85f * length));
            }
        }

        void OnDestroy()
        {
            foreach (var material in forming) Destroy(material);
        }
    }
}
