using System.Collections.Generic;
using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtEnergyFeedback
    {
        const float Flight = 1.15f;
        const float Stagger = .18f;
        const float Pop = .5f;
        const float GainDuration = 2;
        readonly struct Mote
        {
            public readonly Vector3 Origin;
            public readonly float Launch;
            public readonly int Cell;
            public readonly bool Stored;
            public float Landing => Launch + Flight;
            public Mote(Vector3 origin, float launch, int cell, bool stored)
            {
                Origin = origin;
                Launch = launch;
                Cell = cell;
                Stored = stored;
            }
        }
        readonly List<Mote> motes = new List<Mote>();
        Vector3 gainOrigin;
        string gain;
        float gainedAt = -10;

        public void Play(Vector3 origin, int released, int stored, ThoughtEnergy energy)
        {
            float now = Time.unscaledTime;
            int first = energy.Current - stored;
            for (int i = 0; i < released; i++)
                motes.Add(new Mote(origin, now + i * Stagger, Mathf.Min(first + i, energy.Maximum - 1), i < stored));
            gainOrigin = origin;
            gain = stored > 0 ? "+" + stored : "MÁX";
            gainedAt = now;
        }
        public void Clear()
        {
            motes.Clear();
            gainedAt = -10;
        }
        int Landed(ThoughtEnergy energy)
        {
            int landed = energy.Current;
            foreach (var mote in motes) if (mote.Stored && Time.unscaledTime < mote.Landing) landed--;
            return Mathf.Max(0, landed);
        }
        public void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtEnergy energy)
        {
            float now = Time.unscaledTime;
            motes.RemoveAll(mote => now > mote.Landing + Pop);
            painter.Opacity = 1;
            DrawPanel(painter, layout, energy, now);
            foreach (var mote in motes) DrawMote(painter, layout, mote, energy.Maximum, (now - mote.Launch) / Flight);
        }
        void DrawPanel(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtEnergy energy, float now)
        {
            float scale = layout.Scale;
            Rect panel = layout.EnergyPanel(energy.Maximum);
            float arrival = 0;
            for (int i = 0; i < energy.Maximum; i++) arrival = Mathf.Max(arrival, PopOf(i, now));
            painter.Rect(panel, new Color(.03f, .05f, .09f, .72f));
            painter.Rect(new Rect(panel.x, panel.y, 4 * scale, panel.height), ThoughtEnergyGauge.Energy);
            painter.Rect(panel, ThoughtPalette.WithAlpha(ThoughtEnergyGauge.Energy, arrival * .35f));
            int landed = Landed(energy);
            for (int i = 0; i < energy.Maximum; i++)
            {
                float pop = PopOf(i, now);
                Vector2 cell = layout.EnergyCell(i, energy.Maximum);
                if (i < landed) painter.Circle(cell, (13 + Mathf.Sin(now * 2.4f + i) * 2) * scale, ThoughtPalette.WithAlpha(ThoughtEnergyGauge.Energy, .16f));
                if (pop > 0) painter.Circle(cell, (12 + 26 * (1 - pop)) * scale, ThoughtPalette.WithAlpha(ThoughtEnergyGauge.Energy, pop * .5f));
                ThoughtEnergyGauge.Cell(painter, cell, 10 * scale * (1 + pop * .6f), i < landed);
            }
        }
        float PopOf(int cell, float now)
        {
            foreach (var mote in motes)
            {
                float progress = (now - mote.Landing) / Pop;
                if (mote.Stored && mote.Cell == cell && progress > 0 && progress < 1) return 1 - progress;
            }
            return 0;
        }
        static void DrawMote(ThoughtUiPainter painter, ThoughtUiLayout layout, Mote mote, int capacity, float progress)
        {
            if (progress <= 0 || progress >= 1) return;
            Vector2 start = layout.Project(mote.Origin);
            Vector2 end = layout.EnergyCell(mote.Cell, capacity);
            float side = (mote.Cell % 2 == 0 ? 1 : -1) * (60 + mote.Cell * 18);
            Vector2 rise = start + new Vector2(side, -150) * layout.Scale;
            Color color = ThoughtEnergyGauge.Energy;
            float strength = mote.Stored ? 1 : 1 - Mathf.InverseLerp(.35f, .75f, progress);
            for (int i = 8; i >= 0; i--)
            {
                float trail = i / 8f;
                float advance = Mathf.SmoothStep(0, 1, Mathf.Max(0, progress - i * .022f));
                Vector2 position = Vector2.Lerp(Vector2.Lerp(start, rise, advance), Vector2.Lerp(rise, end, advance), advance);
                if (i == 0) painter.Circle(position, 24 * layout.Scale, ThoughtPalette.WithAlpha(color, .2f * strength));
                painter.Diamond(position, 12 * layout.Scale * (1 - trail * .7f), ThoughtPalette.WithAlpha(color, strength * (1 - trail * .85f)));
            }
        }
        public void DrawLabels(ThoughtUiLayout layout, ThoughtEnergy energy, GUIStyle centered, GUIStyle left)
        {
            float scale = layout.Scale;
            Rect panel = layout.EnergyPanel(energy.Maximum);
            int landed = Landed(energy);
            GUI.color = ThoughtEnergyGauge.Energy;
            GUI.Label(new Rect(panel.x + 16 * scale, panel.y + 6 * scale, panel.width, 24 * scale),
                "ENERGÍA  " + landed + " / " + energy.Maximum + (landed == energy.Maximum ? "  ·  llena" : ""), left);
            float progress = (Time.unscaledTime - gainedAt) / GainDuration;
            if (progress < 0 || progress > 1) return;
            Vector2 origin = layout.Project(gainOrigin) + Vector2.down * (30 + 46 * progress) * scale;
            int size = centered.fontSize;
            centered.fontSize = Mathf.RoundToInt(30 * scale);
            GUI.color = new Color(0, 0, 0, 1 - progress);
            GUI.Label(new Rect(origin.x - 98 * scale, origin.y - 22 * scale, 200 * scale, 48 * scale), gain, centered);
            GUI.color = ThoughtPalette.WithAlpha(ThoughtEnergyGauge.Energy, 1 - progress);
            GUI.Label(new Rect(origin.x - 100 * scale, origin.y - 24 * scale, 200 * scale, 48 * scale), gain, centered);
            centered.fontSize = size;
        }
    }
}
