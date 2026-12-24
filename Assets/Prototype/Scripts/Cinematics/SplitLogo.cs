using UnityEngine;

namespace Aberracion
{
    internal sealed class SplitLogo
    {
        const string Title = "MIDDLE SLASH";
        static readonly Color Light = new Color(.45f, .9f, 1);
        GUIStyle style;

        public void Draw(Rect area, float visibility)
        {
            float scale = MenuOptions.Scale;
            style ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, wordWrap = false, clipping = TextClipping.Overflow };
            style.fontSize = Mathf.RoundToInt(76 * scale);
            float cut = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.45f, 1, visibility));
            float slide = 9 * scale * cut;
            float middle = area.height * .5f;
            Half(new Rect(area.x, area.y, area.width, middle - cut * scale), 0, slide, area.height, visibility);
            Half(new Rect(area.x, area.y + middle + cut * scale, area.width, middle), -middle - cut * scale, -slide, area.height, visibility);
            float line = area.width * 1.02f * cut;
            MenuOptions.Fill(new Rect(area.center.x - line * .5f, area.y + middle - 5 * scale, line, 10 * scale), Light, visibility * .16f);
            MenuOptions.Fill(new Rect(area.center.x - line * .5f, area.y + middle - scale, line, 2 * scale), Color.white, visibility * cut);
        }

        void Half(Rect clip, float top, float slide, float height, float visibility)
        {
            float scale = MenuOptions.Scale;
            GUI.BeginClip(clip);
            var text = new Rect(slide, top, clip.width, height);
            GUI.color = new Color(.02f, .03f, .07f, .85f * visibility);
            GUI.Label(new Rect(text.x + 3 * scale, text.y + 4 * scale, text.width, text.height), Title, style);
            GUI.color = MenuOptions.Faded(MenuOptions.Text, visibility);
            GUI.Label(text, Title, style);
            GUI.EndClip();
        }
    }
}
