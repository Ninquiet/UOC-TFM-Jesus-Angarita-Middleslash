using UnityEngine;

namespace Aberracion.Thoughts
{
    public readonly struct ThoughtIconPen
    {
        readonly ThoughtUiPainter painter;
        readonly Vector2 center;
        readonly float size;
        readonly Color color;

        public ThoughtIconPen(ThoughtUiPainter painter, Vector2 center, float size, Color color)
        {
            this.painter = painter;
            this.center = center;
            this.size = size;
            this.color = color;
        }
        Vector2 At(float x, float y) => center + new Vector2(x, y) * size;
        public void Triangle(float ax, float ay, float bx, float by, float cx, float cy) =>
            painter.Triangle(At(ax, ay), At(bx, by), At(cx, cy), color);
        public void Stroke(float ax, float ay, float bx, float by, float width) =>
            painter.Line(At(ax, ay), At(bx, by), width * size, color);
        public void Box(float left, float top, float right, float bottom) =>
            painter.Rect(UnityEngine.Rect.MinMaxRect(At(left, top).x, At(left, top).y, At(right, bottom).x, At(right, bottom).y), color);
        public void Dot(float x, float y, float radius) => painter.Circle(At(x, y), radius * size, color);
        public void Arc(float x, float y, float inner, float outer, float start, float sweep) =>
            painter.Sector(At(x, y), inner * size, outer * size, start, sweep, color);
    }
}
