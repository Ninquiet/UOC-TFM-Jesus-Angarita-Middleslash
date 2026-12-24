using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtNotebookView : MonoBehaviour
    {
        const float InkDuration = .7f;
        static readonly Color Cover = new Color(.29f, .16f, .34f);
        static readonly Color CoverEdge = new Color(.19f, .1f, .23f);
        static readonly Color Paper = new Color(.94f, .9f, .79f);
        static readonly Color PaperEdge = new Color(.8f, .74f, .6f);
        static readonly Color Rule = new Color(.82f, .76f, .63f);
        static readonly Color Ink = new Color(.22f, .16f, .27f);
        static readonly Color Pencil = new Color(.5f, .43f, .34f);
        static readonly Color Refusal = new Color(.78f, .22f, .2f);
        public ThoughtSession session;
        public ThoughtInteraction interaction;
        int knownCount;
        float storedAt = -10;
        bool Storing => interaction.Dragged != null && interaction.Dragged.Location != ThoughtLocation.Notebook;
        bool Affordable => session.Energy.Current >= session.settings.storageCost;
        int Count => session.Inventory.Count(ThoughtLocation.Notebook);

        void Update()
        {
            if (session.Inventory == null) return;
            if (Count > knownCount) storedAt = Time.unscaledTime + ThoughtSpendingFeedback.Fall;
            knownCount = Count;
        }
        public void DrawGraphics(ThoughtUiPainter painter)
        {
            var layout = interaction.Layout;
            if (Count == 0 && layout.Opening <= 0) return;
            painter.Opacity = 1;
            DrawBook(painter, layout);
            DrawRibbons(painter, layout);
            if (!layout.NotebookOpen) return;
            int count = Count;
            for (int slot = 0; slot < session.growth.notebookCapacity; slot++)
                if (slot >= count) DrawVacancy(painter, layout, slot, slot == count);
            DrawInk(painter, layout, count);
        }
        void DrawRibbons(ThoughtUiPainter painter, ThoughtUiLayout layout)
        {
            float scale = layout.Scale;
            int slot = 0;
            foreach (var token in session.Inventory.Tokens)
            {
                if (token.Location != ThoughtLocation.Notebook) continue;
                float x = layout.NotebookSlot(slot++).center.x + 44 * scale * layout.Opening;
                float top = layout.Notebook.y - 17 * scale, bottom = layout.Notebook.y + 20 * scale;
                painter.Rect(Rect.MinMaxRect(x - 7 * scale, top, x + 7 * scale, bottom), token.Definition.color);
                painter.Triangle(new Vector2(x - 7 * scale, bottom), new Vector2(x, bottom), new Vector2(x - 7 * scale, bottom + 8 * scale), token.Definition.color);
                painter.Triangle(new Vector2(x + 7 * scale, bottom), new Vector2(x, bottom), new Vector2(x + 7 * scale, bottom + 8 * scale), token.Definition.color);
            }
        }
        void DrawBook(ThoughtUiPainter painter, ThoughtUiLayout layout)
        {
            float scale = layout.Scale;
            Rect book = layout.Notebook;
            painter.Rect(Grow(book, 9 * scale, 7 * scale), CoverEdge);
            painter.Rect(Grow(book, 7 * scale, 5 * scale), Cover);
            float middle = book.center.x;
            Page(painter, Rect.MinMaxRect(book.x, book.y, middle, book.yMax), scale, 1);
            Page(painter, Rect.MinMaxRect(middle, book.y, book.xMax, book.yMax), scale, -1);
            painter.Rect(new Rect(middle - scale, book.y, 2 * scale, book.height), ThoughtPalette.WithAlpha(Ink, .45f));
            if (!Storing || !layout.Notebook.Contains(interaction.Pointer)) return;
            painter.Rect(book, ThoughtPalette.WithAlpha(Affordable && Count < session.growth.notebookCapacity
                ? ThoughtEnergyGauge.Energy : Refusal, .16f));
        }
        static void Page(ThoughtUiPainter painter, Rect page, float scale, int spineSide)
        {
            painter.Rect(page, PaperEdge);
            page.height -= 5 * scale;
            painter.Rect(page, Paper);
            for (float y = page.y + 20 * scale; y < page.yMax - 6 * scale; y += 16 * scale)
                painter.Rect(new Rect(page.x + 8 * scale, y, page.width - 16 * scale, Mathf.Max(1, scale)), ThoughtPalette.WithAlpha(Rule, .7f));
            const int Folds = 6;
            for (int i = 0; i < Folds; i++)
            {
                float width = 3 * scale;
                float x = spineSide > 0 ? page.xMax - (i + 1) * width : page.x + i * width;
                painter.Rect(new Rect(x, page.y, width, page.height), ThoughtPalette.WithAlpha(Ink, .22f * (1 - i / (float)Folds)));
            }
        }
        void DrawVacancy(ThoughtUiPainter painter, ThoughtUiLayout layout, int slot, bool next)
        {
            float scale = layout.Scale;
            Vector2 center = layout.NotebookIcon(slot);
            bool inviting = Storing && next;
            float breath = inviting ? .5f + .5f * Mathf.Sin(Time.unscaledTime * 6) : 0;
            Color line = inviting && !Affordable ? Refusal : Color.Lerp(Pencil, Ink, breath);
            float radius = layout.CardRadius + breath * 3 * scale;
            for (int i = 0; i < 10; i++)
                painter.Sector(center, radius - 2 * scale, radius, i * 36 + Time.unscaledTime * (inviting ? 25 : 0), 22, line);
            int cost = session.settings.storageCost;
            for (int i = 0; i < cost; i++)
            {
                Vector2 cell = center + Vector2.right * (i - (cost - 1) * .5f) * 15 * scale;
                painter.Diamond(cell, 9 * scale, Affordable ? Ink : Refusal);
                painter.Diamond(cell, 6.5f * scale, i < session.Energy.Current ? ThoughtEnergyGauge.Energy : Paper);
            }
        }
        void DrawInk(ThoughtUiPainter painter, ThoughtUiLayout layout, int count)
        {
            float progress = Mathf.Max(0, (Time.unscaledTime - storedAt) / InkDuration);
            int slot = 0;
            foreach (var token in session.Inventory.Tokens)
            {
                if (token.Location != ThoughtLocation.Notebook) continue;
                float spread = slot == count - 1 && progress < 1 ? 1 - (1 - progress) * (1 - progress) : 1;
                Vector2 center = layout.NotebookIcon(slot);
                for (int i = 0; i < 3; i++)
                    painter.Circle(center, layout.CardRadius * (1.15f + i * .16f) * spread, ThoughtPalette.WithAlpha(token.Definition.color, .13f));
                if (spread < 1)
                    painter.Sector(center, layout.CardRadius * (1 + spread), layout.CardRadius * (1 + spread) + 4 * layout.Scale, 0, 360,
                        ThoughtPalette.WithAlpha(token.Definition.color, 1 - spread));
                slot++;
            }
        }
        public void DrawLabels(GUIStyle centered)
        {
            var layout = interaction.Layout;
            if (!layout.NotebookOpen) return;
            int slot = 0;
            foreach (var token in session.Inventory.Tokens)
            {
                if (token.Location != ThoughtLocation.Notebook) continue;
                GUI.color = Ink;
                if (token != interaction.Dragged)
                    GUI.Label(layout.NotebookCaption(slot), token.Definition.label + " ×" + token.UsesRemaining, centered);
                slot++;
            }
            GUI.color = Affordable ? Pencil : Refusal;
            for (; slot < session.growth.notebookCapacity; slot++)
                GUI.Label(layout.NotebookCaption(slot), Affordable ? "Guardar" : "Falta energía", centered);
        }
        static Rect Grow(Rect rect, float horizontal, float vertical) => Rect.MinMaxRect(rect.xMin - horizontal, rect.yMin - vertical,
            rect.xMax + horizontal, rect.yMax + vertical);
    }
}
