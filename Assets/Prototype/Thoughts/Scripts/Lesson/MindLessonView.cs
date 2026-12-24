using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class MindLessonView : MonoBehaviour
    {
        static readonly Color Plate = new Color(.03f, .05f, .09f, .82f);
        static readonly Color Light = new Color(.6f, .95f, 1);
        static readonly Color Gold = new Color(1, .8f, .35f);
        public MindLesson mind;
        [Min(.5f)] public float gestureDuration = 2.6f;
        ThoughtUiPainter painter;
        ThoughtGestureGhost ghost;
        GUIStyle caption, key;
        MindLessonStep shown;
        float age;

        ThoughtInteraction Pointer => mind.interaction;
        ThoughtUiLayout Layout => mind.interaction.Layout;

        void Awake()
        {
            painter = new ThoughtUiPainter();
            ghost = new ThoughtGestureGhost(painter);
        }
        void OnDestroy() => painter.Dispose();

        void Update()
        {
            age += Time.unscaledDeltaTime;
            if (shown == mind.Step) return;
            shown = mind.Step;
            age = 0;
        }

        void OnGUI()
        {
            GUI.depth = -30;
            if (Event.current.type != EventType.Repaint || !mind.IsActive || mind.session.Blocked) return;
            PrepareStyles();
            float visibility = Mathf.SmoothStep(0, 1, age / .35f);
            DrawGuide(visibility);
            DrawCaption(visibility);
            GUI.color = Color.white;
        }

        void PrepareStyles()
        {
            caption ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, wordWrap = false };
            key ??= new GUIStyle(caption);
            caption.fontSize = Mathf.RoundToInt(20 * Layout.Scale);
            key.fontSize = Mathf.RoundToInt(28 * Layout.Scale);
        }

        void DrawGuide(float visibility)
        {
            if (shown == MindLessonStep.Open || shown == MindLessonStep.Return)
            {
                DrawKey(Layout.Center + Vector2.down * Layout.Radius * .5f, visibility);
                return;
            }
            Vector2 from = Layout.Center;
            ThoughtToken destination;
            if (shown == MindLessonStep.Combine)
            {
                if (!mind.FindPair(out destination, out var source)) return;
                from = Layout.Position(source);
            }
            else destination = WheelAction();
            if (destination == null) return;
            bool busy = Pointer.Selecting || Pointer.Dragged != null;
            painter.Begin();
            ghost.Draw(from, Layout.Position(destination), Layout.RadiusOf(destination), Layout.Scale,
                busy ? -1 : Mathf.Repeat(age / gestureDuration, 1), visibility);
            painter.End();
        }

        ThoughtToken WheelAction()
        {
            foreach (var token in mind.session.Inventory.Tokens)
                if (token.Definition == mind.practised && token.Location == ThoughtLocation.Wheel) return token;
            return null;
        }

        void DrawKey(Vector2 center, float visibility)
        {
            float scale = Layout.Scale, pulse = Mathf.Repeat(age, 1.3f) / 1.3f;
            float sink = Mathf.Sin(Mathf.Clamp01(pulse / .3f) * Mathf.PI) * 5 * scale;
            var cap = new Rect(center.x - 28 * scale, center.y - 28 * scale + sink, 56 * scale, 52 * scale);
            painter.Begin();
            painter.Opacity = visibility;
            float ripple = Mathf.InverseLerp(.15f, 1, pulse);
            float reach = Mathf.Lerp(30, 70, ripple) * scale;
            painter.Sector(center, reach, reach + 4 * scale * (1 - ripple), 0, 360, ThoughtPalette.WithAlpha(Gold, .8f * (1 - ripple)));
            painter.Rect(new Rect(cap.x - 3 * scale, center.y - 26 * scale, cap.width + 6 * scale, 60 * scale), new Color(.02f, .03f, .06f, .95f));
            painter.Rect(cap, Gold);
            painter.Rect(new Rect(cap.x + 3 * scale, cap.y + 3 * scale, cap.width - 6 * scale, cap.height - 6 * scale), new Color(.13f, .15f, .25f));
            painter.Opacity = 1;
            painter.End();
            GUI.color = new Color(1, .95f, .8f, visibility);
            GUI.Label(cap, "E", key);
        }

        void DrawCaption(float visibility)
        {
            float scale = Layout.Scale;
            string text = Caption();
            float width = caption.CalcSize(new GUIContent(text)).x + 56 * scale;
            var area = new Rect((Screen.width - width) * .5f, 34 * scale, width, 62 * scale);
            painter.Begin();
            painter.Rect(area, Plate);
            painter.Rect(new Rect(area.x, area.yMax - 2 * scale, area.width, 2 * scale), Light);
            for (int i = 0; i < 4; i++)
            {
                var dot = new Vector2(area.center.x + (i - 1.5f) * 18 * scale, area.yMax - 14 * scale);
                bool done = i < Milestone, current = i == Milestone;
                painter.Circle(dot, (current ? 5 : 4) * scale, done ? Gold : current ? Light : new Color(.35f, .4f, .5f));
            }
            painter.End();
            GUI.color = new Color(1, 1, 1, visibility);
            GUI.Label(new Rect(area.x, area.y + 4 * scale, area.width, 34 * scale), text, caption);
        }

        int Milestone => shown switch
        {
            MindLessonStep.Act => 0,
            MindLessonStep.Open => 1,
            MindLessonStep.Combine => 2,
            _ => 3
        };

        string Caption()
        {
            string action = mind.practised.label;
            switch (shown)
            {
                case MindLessonStep.Open: return "Pulsa E para entrar en tu mente";
                case MindLessonStep.Combine: return Pointer.Dragged != null ? "Suéltala encima de la otra" : "Arrastra una acción sobre otra igual";
                case MindLessonStep.Return: return "¡Combinadas! Pulsa E para volver";
            }
            var charge = Pointer.Charge;
            if (charge.IsAvailable) return charge.Loaded > 1 ? "Suelta para dar " + charge.Loaded + " golpes" : "Sigue señalando para cargar golpes";
            if (Pointer.Selected != null) return "Suelta para " + Pointer.Selected.Definition.label.ToLowerInvariant();
            if (Pointer.Selecting) return "Arrastra hasta " + action;
            return shown == MindLessonStep.Act ? "Mantén clic y arrastra hacia " + action : "Señala " + action + " sin soltar para cargar golpes";
        }
    }
}
