using UnityEngine;

namespace Aberracion
{
    internal sealed class CheckpointOverlay
    {
        public float Fade { get; set; }
        public string Message { get; set; }

        public void Draw(Texture portrait)
        {
            Color previousColor = GUI.color;
            if (!string.IsNullOrEmpty(Message))
            {
                float width = Mathf.Min(620, Screen.width - 40);
                var style = new GUIStyle(GUI.skin.box)
                {
                    fontSize = 24, alignment = TextAnchor.LowerCenter, wordWrap = true,
                    padding = new RectOffset(15, 15, 15, 20)
                };
                GUI.Box(new Rect((Screen.width - width) / 2, Screen.height / 2 - 170, width, 340), Message, style);
                if (portrait)
                    GUI.DrawTexture(new Rect(Screen.width / 2 - 105, Screen.height / 2 - 155, 210, 210), portrait);
            }
            if (Fade > 0)
            {
                GUI.color = new Color(0, 0, 0, Fade);
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            }
            GUI.color = previousColor;
        }
    }
}
