using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aberracion
{
    internal sealed class MenuOptions
    {
        static readonly Color Panel = new Color(.09f, .11f, .19f, .95f);
        static readonly Color PanelHover = new Color(.2f, .19f, .36f, 1);
        public static readonly Color Accent = new Color(1, .8f, .35f);
        public static readonly Color Text = new Color(.92f, .95f, 1);

        readonly string[] labels;
        readonly Func<int, Rect> areaOf;
        readonly float[] hover;
        int selected = -1, armed = -1;
        public SoundPlayer Sounds { private get; set; }
        Vector2 lastPointer;
        GUIStyle style;

        public MenuOptions(string[] labels, Func<int, Rect> areaOf)
        {
            this.labels = labels;
            this.areaOf = areaOf;
            hover = new float[labels.Length];
        }

        public static float Scale => Mathf.Clamp(Screen.height / 900f, .65f, 1.6f);

        public int Poll(bool open)
        {
            int before = selected;
            int chosen = open ? Read() : -1;
            if (Sounds && chosen >= 0) Sounds.Play(GameSound.MenuPick);
            else if (Sounds && open && selected >= 0 && selected != before) Sounds.Play(GameSound.MenuMove);
            if (!open) selected = armed = -1;
            for (int i = 0; i < hover.Length; i++)
                hover[i] = Mathf.MoveTowards(hover[i], i == selected ? 1 : 0, Time.unscaledDeltaTime / .12f);
            return chosen;
        }

        int Read()
        {
            var mouse = Mouse.current;
            if (mouse != null)
            {
                Vector2 pointer = mouse.position.ReadValue();
                int pointed = OptionAt(pointer);
                if (pointer != lastPointer || pointed >= 0 && mouse.leftButton.isPressed) selected = pointed;
                lastPointer = pointer;
                if (mouse.leftButton.wasPressedThisFrame) armed = pointed;
                if (mouse.leftButton.wasReleasedThisFrame)
                {
                    int chosen = armed == pointed ? pointed : -1;
                    armed = -1;
                    if (chosen >= 0) return chosen;
                }
            }
            var keyboard = Keyboard.current;
            if (keyboard == null) return -1;
            if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame) selected = (selected + 1) % labels.Length;
            if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame)
                selected = (Mathf.Max(selected, 0) + labels.Length - 1) % labels.Length;
            return selected >= 0 && keyboard.enterKey.wasPressedThisFrame ? selected : -1;
        }

        int OptionAt(Vector2 screen)
        {
            var point = new Vector2(screen.x, Screen.height - screen.y);
            for (int i = 0; i < labels.Length; i++)
                if (areaOf(i).Contains(point)) return i;
            return -1;
        }

        public void Draw(float visibility)
        {
            style ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            style.fontSize = Mathf.RoundToInt(22 * Scale);
            for (int i = 0; i < labels.Length; i++)
            {
                Rect area = areaOf(i);
                Fill(area, Color.Lerp(Panel, PanelHover, hover[i]), visibility);
                Fill(new Rect(area.x, area.y, Mathf.Lerp(3, 9, hover[i]) * Scale, area.height), Accent, visibility);
                GUI.color = Faded(Color.Lerp(Text, Accent, hover[i]), visibility);
                GUI.Label(area, labels[i], style);
            }
            GUI.color = Color.white;
        }

        public static void Fill(Rect area, Color color, float visibility)
        {
            GUI.color = Faded(color, visibility);
            GUI.DrawTexture(area, Texture2D.whiteTexture);
        }

        public static Color Faded(Color color, float strength) => new Color(color.r, color.g, color.b, color.a * strength);
    }
}
