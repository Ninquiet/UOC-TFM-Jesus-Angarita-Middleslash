using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtWheelLabels
    {
        readonly ThoughtSession session;
        readonly ThoughtInteraction interaction;
        readonly ThoughtRefusalFeedback refusals;
        GUIStyle centered, left;
        public GUIStyle Centered => centered;
        public GUIStyle Left => left;
        public ThoughtWheelLabels(ThoughtSession owner, ThoughtInteraction pointer, ThoughtRefusalFeedback refusalFeedback)
        {
            refusals = refusalFeedback;
            session = owner;
            interaction = pointer;
        }
        public void Prepare()
        {
            centered ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            left ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Bold };
            centered.fontSize = left.fontSize = Mathf.RoundToInt(13 * interaction.Layout.Scale);
        }
        public void Draw(float resting)
        {
            var layout = interaction.Layout;
            foreach (var token in session.Inventory.Tokens)
            {
                if (token.Location == ThoughtLocation.Gone || token.Location == ThoughtLocation.Traveling || token == interaction.Dragged) continue;
                if (token.Location == ThoughtLocation.Notebook && !layout.NotebookOpen) continue;
                Vector2 position = refusals.Position(layout, token);
                Sprite(token, position, resting);
                if (token.Location != ThoughtLocation.Notebook && !token.Kicked) Name(token, position, resting);
            }
            if (interaction.Dragged != null)
            {
                Sprite(interaction.Dragged, interaction.Pointer, resting);
                Name(interaction.Dragged, interaction.Pointer, resting);
            }
            if (!session.Guided) Guidance(layout);
            Message(layout);
        }
        void Guidance(ThoughtUiLayout layout)
        {
            float scale = layout.Scale;
            GUI.color = new Color(.92f, .96f, 1);
            if (session.CalmReached && !interaction.Reviewing && !interaction.Selecting)
                GUI.Label(layout.ReviewPrompt, "[E] Revisar", centered);
            if (interaction.Reviewing || interaction.Selecting)
                GUI.Label(layout.ModeLabel, interaction.Reviewing ? "REVISAR\nE: salir" : AimHint(), centered);
            if (interaction.Reviewing)
                GUI.Label(new Rect(18 * scale, layout.EnergyPanel(session.Energy.Maximum).yMax + 8 * scale, 650 * scale, 78 * scale),
                    "Arrastra: reubicar, fusionar o guardar\nClic derecho: patear fuera\nFuera del círculo: vuelve despacio\nFuera del límite de la mente: se desvanece", left);
        }
        string AimHint()
        {
            var charge = interaction.Charge;
            if (charge.Loaded > 1) return "Suelta: " + charge.Loaded + " golpes";
            return charge.IsAvailable ? "Mantén: cargar golpes" : "Suelta para actuar";
        }
        void Message(ThoughtUiLayout layout)
        {
            if (Time.unscaledTime >= session.MessageUntil) return;
            GUI.color = Color.white;
            GUI.Label(layout.MessageArea, session.Message, centered);
        }
        void Sprite(ThoughtToken token, Vector2 position, float resting)
        {
            var icon = token.Definition.icon;
            if (!icon) return;
            float size = interaction.Layout.RadiusOf(token) * 1.2f;
            Rect area = icon.textureRect;
            var uv = new Rect(area.x / icon.texture.width, area.y / icon.texture.height,
                area.width / icon.texture.width, area.height / icon.texture.height);
            GUI.color = new Color(1, 1, 1, OpacityOf(token, resting) * token.Condensation);
            GUI.DrawTextureWithTexCoords(new Rect(position.x - size * .5f, position.y - size * .5f, size, size), icon.texture, uv);
        }
        void Name(ThoughtToken token, Vector2 position, float resting)
        {
            float scale = interaction.Layout.Scale;
            float opacity = OpacityOf(token, resting) * token.Condensation;
            string text = token.Definition.label + " ×" + token.UsesRemaining;
            var rect = new Rect(position.x - 65 * scale, position.y + interaction.Layout.RadiusOf(token) * ThoughtSilhouette.Tip(token.Definition.shape) + 4 * scale, 130 * scale, 26 * scale);
            GUI.color = new Color(0, 0, 0, opacity);
            GUI.Label(new Rect(rect.x + 1, rect.y + 1, rect.width, rect.height), text, centered);
            GUI.color = new Color(1, 1, 1, opacity);
            GUI.Label(rect, text, centered);
        }
        float OpacityOf(ThoughtToken token, float resting) => ThoughtCardVisual.Opacity(token, session.settings, resting);
    }
}
