using UnityEngine;

namespace Aberracion
{
    public sealed class SwordGlow : MonoBehaviour
    {
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        public CharacterActionStateMachine actions;
        public Renderer[] parts;
        public Material glowMaterial;
        [Range(0, 2)] public float sheathed = .55f;
        [Range(0, 2)] public float drawn = 1;
        [Range(0, 3)] public float attacking = 1.8f;
        [Min(.1f)] public float response = 6;
        public float Boost { get; set; }

        MaterialPropertyBlock properties;
        Color color;
        float intensity;

        void Awake()
        {
            properties = new MaterialPropertyBlock();
            color = glowMaterial.GetColor(BaseColor);
            intensity = sheathed;
        }

        void LateUpdate()
        {
            var phase = actions.Phase;
            float desired = phase == CharacterActionPhase.Windup || phase == CharacterActionPhase.Strike ? attacking :
                actions.WeaponIsSheathed ? sheathed : drawn;
            desired *= .9f + .1f * Mathf.Sin(Time.time * 2.2f);
            intensity = Mathf.Lerp(intensity, desired, 1 - Mathf.Exp(-response * Time.deltaTime));
            Color lit = color * (intensity + Boost);
            lit.a = 1;
            foreach (var part in parts)
            {
                int slot = System.Array.IndexOf(part.sharedMaterials, glowMaterial);
                if (slot < 0) continue;
                properties.SetColor(BaseColor, lit);
                part.SetPropertyBlock(properties, slot);
            }
        }
    }
}
