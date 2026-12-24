using UnityEngine;

namespace Aberracion
{
    public sealed class EndingCard : MonoBehaviour
    {
        const float LogoWidth = 620;
        const float LogoHeight = 100;
        [Min(.1f)] public float appearance = 1.4f;
        readonly SplitLogo logo = new SplitLogo();
        GUIStyle line;
        float visibility;
        public bool IsShown { get; private set; }
        public bool IsReadable => visibility >= 1;

        public void Show() => IsShown = true;
        void Update() => visibility = Mathf.MoveTowards(visibility, IsShown ? 1 : 0, Time.unscaledDeltaTime / appearance);

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || visibility <= 0) return;
            GUI.depth = -80;
            float scale = MenuOptions.Scale, width = LogoWidth * scale;
            var area = new Rect((Screen.width - width) * .5f, Screen.height * .14f, width, LogoHeight * scale);
            logo.Draw(area, visibility);
            line ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            Write(new Rect(0, area.yMax + 6 * scale, Screen.width, 32 * scale), "Tu mente, en calma", 20, Mathf.InverseLerp(.6f, 1, visibility));
            Write(new Rect(0, Screen.height - 58 * scale, Screen.width, 30 * scale), "Pulsa cualquier tecla", 14, .6f * Mathf.InverseLerp(.8f, 1, visibility));
            GUI.color = Color.white;
        }

        void Write(Rect area, string text, float size, float strength)
        {
            line.fontSize = Mathf.RoundToInt(size * MenuOptions.Scale);
            GUI.color = MenuOptions.Faded(MenuOptions.Text, strength);
            GUI.Label(area, text, line);
        }
    }
}
