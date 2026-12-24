using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtPointerVisual
    {
        static readonly Color Core = new Color(1, .98f, .9f);
        static readonly Color Outline = new Color(.05f, .06f, .13f, .9f);
        float presence, focus, grip, spin, body, ripple = 1;
        Vector2 frame, tail;
        Color tint = Core;
        bool pressed;

        public void Update(ThoughtInteraction interaction, bool pressing)
        {
            float step = Time.unscaledDeltaTime;
            bool active = interaction.PointerActive;
            Vector2 pointer = interaction.Pointer;
            if (active && presence <= 0) frame = tail = pointer;
            var target = !active ? null : interaction.Dragged ?? interaction.Hovered;
            Vector2 goal = target == null ? pointer : interaction.Dragged != null ? pointer : interaction.Layout.Position(target);
            var emphasis = target ?? interaction.Selected;
            presence = Mathf.MoveTowards(presence, active ? 1 : 0, step / .16f);
            focus = Mathf.MoveTowards(focus, target != null ? 1 : 0, step / .12f);
            grip = Mathf.MoveTowards(grip, active && pressing ? 1 : 0, step / .08f);
            ripple = active && pressing && !pressed ? 0 : Mathf.MoveTowards(ripple, 1, step / .35f);
            pressed = pressing;
            body = target != null ? interaction.Layout.RadiusOf(target) : Mathf.Max(body, interaction.Layout.CardRadius);
            spin = Mathf.Repeat(spin + step * Mathf.Lerp(80, 25, focus), 360);
            frame = Vector2.Lerp(frame, goal, 1 - Mathf.Exp(-28 * step));
            tail = Vector2.Lerp(tail, pointer, 1 - Mathf.Exp(-16 * step));
            tint = Color.Lerp(tint, emphasis == null ? Core : Color.Lerp(emphasis.Definition.color, Color.white, .35f), 1 - Mathf.Exp(-18 * step));
        }

        public void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout, Vector2 pointer, bool aiming)
        {
            if (presence <= 0) return;
            float scale = layout.Scale;
            painter.Opacity = Mathf.SmoothStep(0, 1, presence);
            if (aiming) DrawAim(painter, layout.Center, pointer, scale);
            DrawTail(painter, pointer, scale);
            DrawFrame(painter, pointer, body, scale);
            DrawCore(painter, pointer, scale);
            painter.Opacity = 1;
        }
        void DrawAim(ThoughtUiPainter painter, Vector2 center, Vector2 pointer, float scale)
        {
            float distance = Vector2.Distance(center, pointer);
            for (float reach = 14 * scale; reach < distance - 14 * scale; reach += 13 * scale)
                painter.Circle(Vector2.Lerp(center, pointer, reach / distance), Mathf.Lerp(1.5f, 3, reach / distance) * scale, ThoughtPalette.WithAlpha(tint, .75f));
        }
        void DrawTail(ThoughtUiPainter painter, Vector2 pointer, float scale)
        {
            for (int i = 7; i > 0; i--)
            {
                float fade = 1 - i / 8f;
                painter.Circle(Vector2.Lerp(pointer, tail, i / 7f), 8 * fade * scale, ThoughtPalette.WithAlpha(tint, .4f * fade));
            }
        }
        void DrawFrame(ThoughtUiPainter painter, Vector2 pointer, float cardRadius, float scale)
        {
            float settled = Mathf.SmoothStep(0, 1, focus);
            float birth = Mathf.Lerp(2.2f, 1, Mathf.SmoothStep(0, 1, presence));
            float open = Mathf.Lerp(20 * scale, cardRadius + 11 * scale, settled) * birth;
            float radius = open - Mathf.Lerp(4, 6, settled) * grip * scale;
            Vector2 center = Vector2.Lerp(pointer, frame, settled);
            float length = Mathf.Lerp(62, 48, settled);
            for (int i = 0; i < 4; i++)
            {
                float start = spin + i * 90;
                painter.Sector(center, radius - 1.5f * scale, radius + 5 * scale, start - 3, length + 6, Outline);
                painter.Sector(center, radius, radius + 3.5f * scale, start, length, tint);
            }
            if (ripple < 1) painter.Sector(center, radius + 22 * ripple * scale, radius + (22 * ripple + 3 * (1 - ripple)) * scale,
                0, 360, ThoughtPalette.WithAlpha(tint, .7f * (1 - ripple)));
        }
        void DrawCore(ThoughtUiPainter painter, Vector2 pointer, float scale)
        {
            float size = Mathf.Lerp(1, .55f, focus) * Mathf.Lerp(1, .8f, grip) * scale;
            painter.Circle(pointer, 10 * size, Outline);
            painter.Circle(pointer, 7 * size, Core);
        }
    }
}
