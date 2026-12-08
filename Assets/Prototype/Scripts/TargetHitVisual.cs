using UnityEngine;

namespace Aberracion
{
    public sealed class TargetHitVisual : MonoBehaviour
    {
        public DamageableActor actor;
        public Renderer body;
        public FocusState focus;
        public bool pulseScale = true;
        [Min(.01f)] public float flashDuration = .12f;

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        MaterialPropertyBlock properties;
        Renderer[] renderers;
        Material[][] restingMaterials;
        Material[][] whiteMaterials;
        Vector3 restingScale;
        Color restingColor;
        float flash;
        bool white;

        void Awake()
        {
            properties = new MaterialPropertyBlock();
            restingScale = body.transform.localScale;
            restingColor = body.sharedMaterial.color;
            var skins = actor.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            renderers = skins.Length > 0 ? System.Array.ConvertAll(skins, skin => (Renderer)skin) : new[] { body };
            restingMaterials = new Material[renderers.Length][];
            whiteMaterials = new Material[renderers.Length][];
            var material = Resources.Load<Material>("DamageFlash");
            for (int i = 0; i < renderers.Length; i++)
            {
                restingMaterials[i] = renderers[i].sharedMaterials;
                whiteMaterials[i] = new Material[restingMaterials[i].Length];
                for (int slot = 0; slot < whiteMaterials[i].Length; slot++)
                    whiteMaterials[i][slot] = material;
            }
        }
        void OnEnable()
        {
            actor.Damaged += Flash;
            actor.Restored += ClearFlash;
        }
        void OnDisable()
        {
            actor.Damaged -= Flash;
            actor.Restored -= ClearFlash;
            ClearFlash();
        }
        void Flash(float damage)
        {
            if (!actor.IsAlive) { ClearFlash(); return; }
            flash = flashDuration;
            SetWhite(true);
        }
        void ClearFlash()
        {
            flash = 0;
            SetWhite(false);
            if (pulseScale) body.transform.localScale = restingScale;
        }
        void SetWhite(bool value)
        {
            if (white == value || renderers == null) return;
            white = value;
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].sharedMaterials = value ? whiteMaterials[i] : restingMaterials[i];
        }
        void LateUpdate()
        {
            if (!actor.IsAlive) return;
            flash = Mathf.Max(0, flash - Time.deltaTime);
            SetWhite(flash > 0);
            float amount = focus && focus.Target == actor ? focus.Progress : 0;
            Color tint = actor.IsAlive ? Color.Lerp(restingColor, new Color(1, .65f, .15f), amount) :
                new Color(.15f, .16f, .19f);
            foreach (var renderer in renderers)
            {
                renderer.GetPropertyBlock(properties);
                properties.SetColor(BaseColor, white ? Color.white : tint);
                renderer.SetPropertyBlock(properties);
            }
            if (pulseScale) body.transform.localScale = restingScale * (1 + (white ? .07f : 0));
        }
    }
}
