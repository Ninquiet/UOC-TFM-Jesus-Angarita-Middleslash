using System;
using UnityEngine;

namespace Aberracion.Thoughts
{
    public enum ThoughtShape { Round, Sharp }

    public static class ThoughtSilhouette
    {
        const float SharpTip = 1.42f;
        const float SharpBite = 1.25f;
        static readonly Func<float, float> Sharp = degrees => SharpTip /
            Mathf.Pow(Mathf.Abs(Mathf.Cos(degrees * Mathf.Deg2Rad)) + Mathf.Abs(Mathf.Sin(degrees * Mathf.Deg2Rad)), SharpBite);

        public static float Tip(ThoughtShape shape) => shape == ThoughtShape.Sharp ? SharpTip : 1;

        public static void Fill(ThoughtUiPainter painter, ThoughtShape shape, Vector2 center, float radius, Color color) =>
            Trace(painter, shape, center, 0, radius, 0, 360, color);

        public static void Trace(ThoughtUiPainter painter, ThoughtShape shape, Vector2 center, float inner, float outer,
            float start, float size, Color color) =>
            painter.Band(center, inner, outer, start, size, shape == ThoughtShape.Sharp ? Sharp : null, color);
    }
}
