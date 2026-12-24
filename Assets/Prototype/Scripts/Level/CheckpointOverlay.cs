using UnityEngine;

namespace Aberracion
{
    internal sealed class CheckpointOverlay
    {
        public float Fade { get; set; }

        public void Draw()
        {
            if (Fade <= 0) return;
            Color previousColor = GUI.color;
            MenuOptions.Fill(new Rect(0, 0, Screen.width, Screen.height), Color.black, Fade);
            GUI.color = previousColor;
        }
    }
}
