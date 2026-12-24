using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtWheelView : MonoBehaviour
    {
        static readonly Color Plate = new Color(.03f, .05f, .09f, .75f);
        public ThoughtSession session;
        public ThoughtInteraction interaction;
        public ThoughtNotebookView notebook;
        ThoughtUiPainter painter;
        ThoughtWheelLabels labels;
        float visibility = .12f;
        float mindVisibility;
        float RestingOpacity => session.Guided ? session.settings.guidedOpacity : Mathf.Lerp(session.settings.idleOpacity, session.settings.focusOpacity, session.focus.Progress);
        float IconVisibility => Mathf.Max(visibility, session.settings.idleIconOpacity);
        readonly ThoughtUseFeedback useFeedback = new ThoughtUseFeedback();
        readonly ThoughtChargeVisual chargeVisual = new ThoughtChargeVisual();
        readonly ThoughtClashFeedback clashFeedback = new ThoughtClashFeedback();
        readonly ThoughtRefusalFeedback refusalFeedback = new ThoughtRefusalFeedback();
        readonly ThoughtSpendingFeedback spendingFeedback = new ThoughtSpendingFeedback();
        readonly ThoughtPointerVisual pointer = new ThoughtPointerVisual();
        readonly ThoughtEnergyFeedback energyFeedback = new ThoughtEnergyFeedback();
        void Awake()
        {
            painter = new ThoughtUiPainter();
            labels = new ThoughtWheelLabels(session, interaction, refusalFeedback);
        }
        void OnEnable()
        {
            session.Used += ShowUse;
            session.Unleashed += chargeVisual.Unleash;
            interaction.MergeRefused += refusalFeedback.Play;
            session.EnergyReleased += ShowEnergy;
            session.Reset += Clear;
        }
        void Start()
        {
            session.Inventory.Clashed += clashFeedback.PlayClash;
            session.Inventory.Combined += clashFeedback.PlayRenewal;
            session.Inventory.Stored += ShowSpending;
        }
        void OnDisable()
        {
            session.Used -= ShowUse;
            session.Unleashed -= chargeVisual.Unleash;
            interaction.MergeRefused -= refusalFeedback.Play;
            session.EnergyReleased -= ShowEnergy;
            session.Reset -= Clear;
        }
        void OnDestroy()
        {
            painter?.Dispose();
            if (session.Inventory == null) return;
            session.Inventory.Clashed -= clashFeedback.PlayClash;
            session.Inventory.Combined -= clashFeedback.PlayRenewal;
            session.Inventory.Stored -= ShowSpending;
        }
        void Clear()
        {
            energyFeedback.Clear();
            spendingFeedback.Clear();
            clashFeedback.Clear();
            refusalFeedback.Clear();
        }
        void ShowEnergy(Vector3 origin, int released, int stored) => energyFeedback.Play(origin, released, stored, session.Energy);
        void ShowSpending(ThoughtToken token) => spendingFeedback.Play(token, session.Energy.Current, session.settings.storageCost);
        void ShowUse(ThoughtToken token) => useFeedback.Play(token, interaction.Layout);
        void Update()
        {
            pointer.Update(interaction, interaction.Pressing);
            float step = Time.unscaledDeltaTime * 5;
            foreach (var token in session.Inventory.Tokens) token.Swell(step);
            visibility = Mathf.MoveTowards(visibility,
                interaction.Selecting || interaction.Reviewing ? .9f : RestingOpacity, step);
            mindVisibility = Mathf.MoveTowards(mindVisibility, interaction.Reviewing ? .9f : 0, step);
        }
        void OnGUI()
        {
            GUI.depth = -25;
            if (session.Inventory == null || interaction.Layout == null || session.Blocked) return;
            labels.Prepare();
            if (Event.current.type == EventType.Repaint) DrawGraphics();
            labels.Draw(IconVisibility);
            notebook.DrawLabels(labels.Centered);
            energyFeedback.DrawLabels(interaction.Layout, session.Energy, labels.Centered, labels.Left);
            if (Event.current.type == EventType.Repaint) DrawPointer();
            GUI.color = Color.white;
        }
        void DrawPointer()
        {
            painter.Begin();
            pointer.Draw(painter, interaction.Layout, interaction.Pointer, interaction.Selecting);
            painter.End();
        }
        void DrawGraphics()
        {
            var layout = interaction.Layout;
            painter.Begin();
            if (mindVisibility > 0) ThoughtMindVisual.Draw(painter, layout, mindVisibility, interaction.DraggingToOblivion);
            ThoughtSectorVisual.Draw(painter, layout, session, interaction.Selected, visibility);
            painter.Opacity = visibility;
            notebook.DrawGraphics(painter);
            DrawTokens(layout);
            painter.Opacity = 1;
            if (interaction.Reviewing) MergeStates();
            chargeVisual.Draw(painter, layout, interaction.Charge);
            clashFeedback.Draw(painter, layout, session.Inventory.Tokens);
            refusalFeedback.Draw(painter, layout);
            useFeedback.Draw(painter, layout.Scale);
            energyFeedback.Draw(painter, layout, session.Energy);
            spendingFeedback.Draw(painter, layout, session.Energy);
            if (!session.Guided) GuidancePlates(layout);
            painter.End();
        }
        void GuidancePlates(ThoughtUiLayout layout)
        {
            if (session.CalmReached && !interaction.Reviewing && !interaction.Selecting) painter.Rect(layout.ReviewPrompt, Plate);
            if (interaction.Reviewing || interaction.Selecting) painter.Rect(layout.ModeLabel, Plate);
        }
        void DrawTokens(ThoughtUiLayout layout)
        {
            var tokens = session.Inventory.Tokens;
            painter.Opacity = IconVisibility;
            if (interaction.Selected != null) painter.Line(layout.Center, layout.WheelPosition(interaction.Selected.Angle),
                2 * layout.Scale, interaction.Selected.Definition.color);
            foreach (var token in tokens)
            {
                if (token.Location == ThoughtLocation.Gone || token.Location == ThoughtLocation.Traveling || token == interaction.Dragged) continue;
                if (token.Location == ThoughtLocation.Notebook && !layout.NotebookOpen) continue;
                Vector2 tremor = token.Location == ThoughtLocation.Wheel ? ThoughtClashFeedback.Tremor(tokens, token, layout.Scale) : Vector2.zero;
                Vector2 position = refusalFeedback.Position(layout, token) + tremor;
                if (token.Kicked) ThoughtKickVisual.Draw(painter, layout, token);
                if (token.Drifting) ThoughtDriftVisual.Draw(painter, layout, token, position);
                Card(token, position);
                if (token.Dissolving) Dissolve(token, position);
            }
            painter.Opacity = 1;
            foreach (var token in tokens)
                if (token.Location == ThoughtLocation.Traveling) ThoughtSpiritVisual.Draw(painter, layout, token);
            if (interaction.Dragged != null) Card(interaction.Dragged, interaction.Pointer);
        }
        void Dissolve(ThoughtToken token, Vector2 position)
        {
            painter.Opacity = 1;
            ThoughtDissolveVisual.Draw(painter, interaction.Layout, token, position, 1 - token.Persistence(session.settings));
        }
        void Card(ThoughtToken token, Vector2 position)
        {
            painter.Opacity = ThoughtCardVisual.Opacity(token, session.settings, IconVisibility);
            ThoughtCardVisual.Draw(painter, interaction.Layout, token, position, session);
        }
        void MergeStates()
        {
            var inventory = session.Inventory;
            foreach (var token in inventory.Tokens)
            {
                if (token.Location != ThoughtLocation.Wheel || token == interaction.Dragged) continue;
                Vector2 position = refusalFeedback.Position(interaction.Layout, token);
                ThoughtMergeVisual.DrawTarget(painter, interaction.Layout, token, position, inventory.Evaluate(token, interaction.Dragged));
                ThoughtMergeVisual.DrawSlots(painter, interaction.Layout, token, position, inventory.CombinationLimit(token.Definition));
            }
        }
    }
}
