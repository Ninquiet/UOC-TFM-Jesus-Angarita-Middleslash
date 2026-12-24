using UnityEngine;

namespace Aberracion
{
    public sealed class TintedFade
    {
        readonly Renderer[] renderers;
        readonly Color[] colors;
        readonly int property;
        readonly MaterialPropertyBlock block = new MaterialPropertyBlock();

        public TintedFade(Transform root, int colorProperty)
        {
            property = colorProperty;
            renderers = root.GetComponentsInChildren<Renderer>(true);
            colors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++) colors[i] = renderers[i].sharedMaterial.GetColor(property);
        }

        public void Apply(float opacity)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = opacity > .001f;
                Color color = colors[i];
                color.a *= opacity;
                renderers[i].GetPropertyBlock(block);
                block.SetColor(property, color);
                renderers[i].SetPropertyBlock(block);
            }
        }
    }
}
