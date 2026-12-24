using UnityEngine;

namespace Aberracion
{
    [RequireComponent(typeof(PauseMenu))]
    public sealed class PauseMenuView : MonoBehaviour
    {
        const float FadeDuration = .18f;
        const float ButtonWidth = 340;
        const float ButtonHeight = 62;
        const float Spacing = 18;
        static readonly Color Veil = new Color(.015f, .02f, .045f, .78f);

        static readonly string[] Labels = { "Reiniciar nivel", "Salir del juego" };
        public SoundPlayer sounds;
        readonly MenuOptions options = new MenuOptions(Labels, Area);
        PauseMenu menu;
        GUIStyle hint;
        float visibility;

        void Awake()
        {
            menu = GetComponent<PauseMenu>();
            options.Sounds = sounds;
        }

        void Update()
        {
            visibility = Mathf.MoveTowards(visibility, menu.IsOpen ? 1 : 0, Time.unscaledDeltaTime / FadeDuration);
            int chosen = options.Poll(menu.IsOpen);
            if (chosen == 0) menu.RestartLevel();
            if (chosen == 1) menu.ExitGame();
        }

        void OnGUI()
        {
            GUI.depth = -100;
            if (visibility <= 0 || Event.current.type != EventType.Repaint) return;
            float scale = MenuOptions.Scale;
            MenuOptions.Fill(new Rect(0, 0, Screen.width, Screen.height), Veil, visibility);
            options.Draw(visibility);
            hint ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
            hint.fontSize = Mathf.RoundToInt(14 * scale);
            GUI.color = MenuOptions.Faded(MenuOptions.Text, .6f * visibility);
            Rect last = Area(Labels.Length - 1);
            GUI.Label(new Rect(last.x, last.yMax + 14 * scale, last.width, 30 * scale), "Esc: volver", hint);
            GUI.color = Color.white;
        }

        static Rect Area(int index)
        {
            float scale = MenuOptions.Scale;
            float height = (ButtonHeight * Labels.Length + Spacing * (Labels.Length - 1)) * scale;
            return new Rect((Screen.width - ButtonWidth * scale) * .5f,
                (Screen.height - height) * .5f + index * (ButtonHeight + Spacing) * scale, ButtonWidth * scale, ButtonHeight * scale);
        }
    }
}
