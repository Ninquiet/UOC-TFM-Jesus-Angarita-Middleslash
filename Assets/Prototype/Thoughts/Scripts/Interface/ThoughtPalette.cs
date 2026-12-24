using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtPalette
    {
        public static Color Tone(ThoughtActionDefinition definition, ThoughtMomentum momentum)
        {
            Color color = definition.color;
            Color.RGBToHSV(color, out float hue, out float saturation, out float value);
            Color vivid = Color.HSVToRGB(hue, Mathf.Clamp01(saturation * 1.25f), 1);
            float grey = color.grayscale * .55f;
            color = Color.Lerp(color, new Color(grey, grey, grey), momentum.Rival(definition.category) * .6f);
            return Color.Lerp(color, vivid, momentum.Of(definition.category));
        }
        public static Color Daydream(float phase) => Color.HSVToRGB(Mathf.Repeat(phase, 1), .32f, 1);
        public static Color WithAlpha(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);
    }
}
