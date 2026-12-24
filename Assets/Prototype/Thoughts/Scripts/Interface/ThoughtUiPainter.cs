using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtUiPainter
    {
        readonly Material material;
        public float Opacity { get; set; } = 1;
        public ThoughtUiPainter() => material = new Material(Resources.Load<Shader>("ThoughtInterface"));
        public void Begin()
        {
            GL.PushMatrix();
            GL.LoadPixelMatrix(0, Screen.width, Screen.height, 0);
            material.SetPass(0);
        }
        public void End() => GL.PopMatrix();
        public void Dispose() { if (material) Object.Destroy(material); }
        public void Sector(Vector2 center, float inner, float outer, float start, float size, Color color) =>
            Band(center, inner, outer, start, size, null, color);
        public void Band(Vector2 center, float inner, float outer, float start, float size, System.Func<float, float> contour, Color color)
        {
            int steps = Mathf.Max(2, Mathf.CeilToInt(Mathf.Abs(size) / 4));
            GL.Begin(GL.TRIANGLES);
            GL.Color(Fade(color));
            for (int i = 0; i < steps; i++)
            {
                float a = start + size * i / steps, b = start + size * (i + 1) / steps;
                float near = contour?.Invoke(a) ?? 1, far = contour?.Invoke(b) ?? 1;
                Vector2 p = Point(center, inner * near, a), q = Point(center, outer * near, a);
                Vector2 r = Point(center, outer * far, b), s = Point(center, inner * far, b);
                Vertex(p); Vertex(q); Vertex(r); Vertex(p); Vertex(r); Vertex(s);
            }
            GL.End();
        }
        public void Circle(Vector2 center, float radius, Color color) => Sector(center, 0, radius, 0, 360, color);
        public void Rect(Rect rect, Color color)
        {
            GL.Begin(GL.QUADS); GL.Color(Fade(color));
            GL.Vertex3(rect.xMin, rect.yMin, 0); GL.Vertex3(rect.xMax, rect.yMin, 0);
            GL.Vertex3(rect.xMax, rect.yMax, 0); GL.Vertex3(rect.xMin, rect.yMax, 0); GL.End();
        }
        public void Triangle(Vector2 a, Vector2 b, Vector2 c, Color color)
        {
            GL.Begin(GL.TRIANGLES); GL.Color(Fade(color));
            Vertex(a); Vertex(b); Vertex(c); GL.End();
        }
        public void Diamond(Vector2 center, float size, Color color)
        {
            GL.Begin(GL.QUADS); GL.Color(Fade(color));
            Vertex(center + new Vector2(0, -size)); Vertex(center + new Vector2(size * .75f, 0));
            Vertex(center + new Vector2(0, size)); Vertex(center + new Vector2(-size * .75f, 0)); GL.End();
        }
        public void Line(Vector2 from, Vector2 to, float width, Color color)
        {
            Vector2 offset = new Vector2(-(to - from).y, (to - from).x).normalized * width * .5f;
            GL.Begin(GL.QUADS); GL.Color(Fade(color));
            Vertex(from - offset); Vertex(from + offset); Vertex(to + offset); Vertex(to - offset); GL.End();
        }
        Color Fade(Color color) { color.a *= Opacity; return color; }
        static Vector2 Point(Vector2 center, float radius, float degrees) =>
            center + new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), -Mathf.Sin(degrees * Mathf.Deg2Rad)) * radius;
        static void Vertex(Vector2 point) => GL.Vertex3(point.x, point.y, 0);
    }
}
