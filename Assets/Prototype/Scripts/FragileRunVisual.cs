using UnityEngine;

namespace Aberracion
{
    public sealed class FragileRunVisual : MonoBehaviour
    {
        public FragileTileRun crossing;
        public LineRenderer[] rows;
        public Color warningColor = new Color(1, .55f, .1f, .65f);
        public Color dangerColor = new Color(1, .2f, .15f, .9f);

        void LateUpdate()
        {
            for (int i = 0; i < rows.Length; i++)
            {
                rows[i].enabled = crossing.lesson.IsActive && !crossing.IsComplete && crossing.tiles[i * crossing.tilesPerRow].IsSolid;
                float urgency = crossing.Started ? 1 - Mathf.Clamp01(crossing.Remaining(i) / .5f) : 0;
                Color color = Color.Lerp(warningColor, dangerColor, urgency);
                color.a *= .8f + Mathf.Sin(Time.time * 3) * .15f;
                rows[i].startColor = rows[i].endColor = color;
            }
        }
    }
}
