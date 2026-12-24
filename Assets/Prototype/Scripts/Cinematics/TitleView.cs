using UnityEngine;

namespace Aberracion
{
    public sealed class TitleView : MonoBehaviour
    {
        const float ButtonWidth = 320;
        const float ButtonHeight = 64;
        const float Spacing = 20;
        const float Margin = 34;
        static readonly Color Frame = new Color(.03f, .04f, .09f, .72f);
        static readonly Color Light = new Color(.45f, .9f, 1);
        static readonly string[] Labels = { "Jugar", "Controles", "Salir" };
        static readonly string[] BackLabel = { "Volver" };
        static readonly (string key, string use)[] Controls =
        {
            ("W A S D", "Moverse"),
            ("Mantener clic", "Elegir y usar una acción"),
            ("E", "Revisar la mente"),
            ("Arrastrar", "Mover, fusionar o guardar"),
            ("Clic derecho", "Patear una acción fuera"),
            ("Quedarse quieto", "Calmarse"),
            ("Esc", "Menú")
        };

        public SoundPlayer sounds;
        readonly MenuOptions options = new MenuOptions(Labels, index => Area(index));
        readonly MenuOptions back = new MenuOptions(BackLabel, _ => Area(Labels.Length - 1));
        TitleScene scene;
        readonly SplitLogo logo = new SplitLogo();
        GUIStyle key, use;
        bool open, showingControls;
        float visibility, page;

        public void Show(TitleScene owner)
        {
            scene = owner;
            open = true;
        }
        public void Hide() => open = false;
        void Awake() => options.Sounds = back.Sounds = sounds;

        void Update()
        {
            visibility = Mathf.MoveTowards(visibility, open ? 1 : 0, Time.unscaledDeltaTime * (open ? 1.2f : 6));
            page = Mathf.MoveTowards(page, showingControls ? 1 : 0, Time.unscaledDeltaTime * 5);
            int chosen = options.Poll(open && !showingControls && page <= 0);
            if (back.Poll(open && showingControls && page >= 1) == 0) showingControls = false;
            if (chosen == 0) scene.Play();
            if (chosen == 1) showingControls = true;
            if (chosen == 2) PauseMenu.Quit();
        }

        static Rect Panel
        {
            get
            {
                float scale = MenuOptions.Scale;
                float height = ButtonHeight * Labels.Length + Spacing * (Labels.Length - 1) + Margin * 2;
                float width = ButtonWidth + Margin * 2;
                return new Rect(Screen.width - (width + 84) * scale, Screen.height * .94f - height * scale, width * scale, height * scale);
            }
        }

        static Rect Area(int index)
        {
            float scale = MenuOptions.Scale;
            Rect panel = Panel;
            return new Rect(panel.x + Margin * scale, panel.y + (Margin + index * (ButtonHeight + Spacing)) * scale,
                ButtonWidth * scale, ButtonHeight * scale);
        }

        void OnGUI()
        {
            GUI.depth = -80;
            if (visibility <= 0 || Event.current.type != EventType.Repaint) return;
            PrepareStyles();
            DrawLogo();
            Rect panel = Panel;
            float scale = MenuOptions.Scale;
            MenuOptions.Fill(panel, Frame, visibility);
            MenuOptions.Fill(new Rect(panel.x, panel.y, panel.width, 2 * scale), Light, visibility * .8f);
            MenuOptions.Fill(new Rect(panel.x, panel.yMax - 2 * scale, panel.width, 2 * scale), Light, visibility * .35f);
            if (page < .5f) options.Draw(visibility * (1 - page * 2));
            else DrawControls(visibility * (page * 2 - 1));
        }

        void PrepareStyles()
        {
            float scale = MenuOptions.Scale;
            key ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Bold };
            use ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleRight };
            key.fontSize = use.fontSize = Mathf.RoundToInt(14 * scale);
        }

        void DrawLogo()
        {
            float scale = MenuOptions.Scale;
            Rect panel = Panel;
            float width = 620 * scale, height = 100 * scale;
            var area = new Rect(panel.center.x - width * .5f - 60 * scale, panel.y - height - 26 * scale, width, height);
            logo.Draw(area, visibility);
        }

        void DrawControls(float strength)
        {
            float scale = MenuOptions.Scale;
            Rect panel = Panel;
            float row = (Area(Labels.Length - 1).y - panel.y - 22 * scale) / Controls.Length;
            for (int i = 0; i < Controls.Length; i++)
            {
                var line = new Rect(panel.x + 22 * scale, panel.y + 12 * scale + i * row, panel.width - 44 * scale, row);
                GUI.color = MenuOptions.Faded(MenuOptions.Accent, strength);
                GUI.Label(line, Controls[i].key, key);
                GUI.color = MenuOptions.Faded(MenuOptions.Text, strength);
                GUI.Label(line, Controls[i].use, use);
            }
            back.Draw(strength);
        }
    }
}
