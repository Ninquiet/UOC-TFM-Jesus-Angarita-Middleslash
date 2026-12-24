using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtEnergyGauge
    {
        public static readonly Color Energy = new Color(1, .82f, .35f);
        static readonly Color Empty = new Color(.03f, .05f, .09f, .85f);
        static readonly Color Rim = new Color(.75f, .7f, .55f, .8f);

        public static void Cell(ThoughtUiPainter painter, Vector2 position, float size, bool filled) =>
            Cell(painter, position, size, filled ? Energy : Empty, filled ? Energy : Rim);

        static void Cell(ThoughtUiPainter painter, Vector2 position, float size, Color core, Color rim)
        {
            painter.Diamond(position, size * 1.35f, rim);
            painter.Diamond(position, size, core);
        }
    }
}
