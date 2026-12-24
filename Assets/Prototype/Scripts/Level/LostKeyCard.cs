using UnityEngine;

namespace Aberracion
{
    internal sealed class LostKeyCard
    {
        const float Appearance = .3f;
        const float BandHeight = 200;
        const float KeyWidth = 130;
        const float TextWidth = 380;
        const float Gap = 32;
        static readonly Color Veil = new Color(.015f, .02f, .045f, .6f);
        static readonly Color Band = new Color(.05f, .06f, .12f, .96f);
        static readonly Rect[] KeyParts =
        {
            new Rect(0, 0, 5, 1.3f), new Rect(0, 3.7f, 5, 1.3f), new Rect(0, 1.3f, 1.3f, 2.4f), new Rect(3.7f, 1.3f, 1.3f, 2.4f),
            new Rect(5, 1.9f, 5, 1.2f), new Rect(7, 3.1f, 1, 1.3f), new Rect(9, 3.1f, 1, 1.9f)
        };
        GUIStyle title;
        GUIStyle body;
        float shownAt;

        public bool IsShown { get; private set; }

        public void Show()
        {
            IsShown = true;
            shownAt = Time.unscaledTime;
        }

        public void Hide() => IsShown = false;

        public void Draw()
        {
            if (!IsShown || Event.current.type != EventType.Repaint) return;
            Color previousColor = GUI.color;
            float visibility = Mathf.SmoothStep(0, 1, (Time.unscaledTime - shownAt) / Appearance);
            float scale = MenuOptions.Scale;
            var band = new Rect(0, (Screen.height - BandHeight * scale) * .5f, Screen.width, BandHeight * scale);
            MenuOptions.Fill(new Rect(0, 0, Screen.width, Screen.height), Veil, visibility);
            MenuOptions.Fill(band, Band, visibility);
            DrawEdges(band, scale, visibility);
            float left = (Screen.width - (KeyWidth + Gap + TextWidth) * scale) * .5f;
            DrawKey(new Rect(left, band.center.y - KeyWidth * .25f * scale, KeyWidth * scale, KeyWidth * .5f * scale), visibility);
            DrawText(new Rect(left + (KeyWidth + Gap) * scale, band.y, TextWidth * scale, band.height), scale, visibility);
            GUI.color = previousColor;
        }

        static void DrawEdges(Rect band, float scale, float visibility)
        {
            float width = band.width * visibility, left = band.center.x - width * .5f;
            MenuOptions.Fill(new Rect(left, band.y, width, 2 * scale), MenuOptions.Accent, visibility);
            MenuOptions.Fill(new Rect(left, band.yMax - 2 * scale, width, 2 * scale), MenuOptions.Accent, visibility);
        }

        static void DrawKey(Rect area, float visibility)
        {
            float unit = area.width / 10;
            foreach (var part in KeyParts)
                MenuOptions.Fill(new Rect(area.x + part.x * unit, area.y + part.y * unit, part.width * unit, part.height * unit),
                    MenuOptions.Accent, visibility);
        }

        void DrawText(Rect area, float scale, float visibility)
        {
            title ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerLeft, fontStyle = FontStyle.Bold, wordWrap = false };
            body ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft, wordWrap = true };
            title.fontSize = Mathf.RoundToInt(36 * scale);
            body.fontSize = Mathf.RoundToInt(20 * scale);
            GUI.color = MenuOptions.Faded(MenuOptions.Accent, visibility);
            GUI.Label(new Rect(area.x, area.y, area.width, area.height * .47f), "Llave perdida", title);
            GUI.color = MenuOptions.Faded(MenuOptions.Text, visibility);
            GUI.Label(new Rect(area.x, area.y + area.height * .51f, area.width, area.height * .45f),
                "El enemigo cayó al vacío con ella.\nLa isla vuelve a empezar.", body);
        }
    }
}
