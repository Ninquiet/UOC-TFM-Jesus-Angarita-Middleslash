using System.Collections.Generic;
using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtSpendingFeedback
    {
        public const float Fall = .65f;
        const float Stagger = .14f;
        const float Shatter = .75f;
        const int Shards = 8;
        static readonly Color ShardEdge = new Color(.62f, .38f, .06f);
        readonly struct Piece
        {
            public readonly ThoughtToken Token;
            public readonly int Cell;
            public readonly float Side, Launch;
            public Piece(ThoughtToken token, int cell, float side, float launch)
            {
                Token = token;
                Cell = cell;
                Side = side;
                Launch = launch;
            }
        }
        readonly List<Piece> pieces = new List<Piece>();

        public void Play(ThoughtToken token, int remaining, int cost)
        {
            for (int i = 0; i < cost; i++)
                pieces.Add(new Piece(token, remaining + cost - 1 - i, i - (cost - 1) * .5f, Time.unscaledTime + i * Stagger));
        }
        public void Clear() => pieces.Clear();

        public void Draw(ThoughtUiPainter painter, ThoughtUiLayout layout, ThoughtEnergy energy)
        {
            float now = Time.unscaledTime;
            pieces.RemoveAll(piece => now > piece.Launch + Fall + Shatter || piece.Token.Location != ThoughtLocation.Notebook);
            painter.Opacity = 1;
            foreach (var piece in pieces)
            {
                Vector2 target = layout.Position(piece.Token) + new Vector2(piece.Side * 30, -4) * layout.Scale;
                float age = now - piece.Launch;
                if (age < Fall) DrawFall(painter, layout, layout.EnergyCell(piece.Cell, energy.Maximum), target, Mathf.Max(0, age / Fall));
                else DrawShatter(painter, target, piece.Cell, (age - Fall) / Shatter, layout.Scale);
            }
        }
        static void DrawFall(ThoughtUiPainter painter, ThoughtUiLayout layout, Vector2 from, Vector2 to, float progress)
        {
            float scale = layout.Scale;
            Vector2 crest = new Vector2(Mathf.Lerp(from.x, to.x, .75f), from.y);
            for (int i = 9; i >= 0; i--)
            {
                float trail = i / 9f;
                float moment = Mathf.Max(0, progress - i * .02f);
                float advance = Mathf.Lerp(moment, moment * moment, .7f);
                Vector2 position = Vector2.Lerp(Vector2.Lerp(from, crest, advance), Vector2.Lerp(crest, to, advance), advance);
                if (i == 0)
                {
                    painter.Circle(position, 22 * scale, ThoughtPalette.WithAlpha(ThoughtEnergyGauge.Energy, .22f));
                    painter.Diamond(position, 16 * scale, ShardEdge);
                }
                painter.Diamond(position, 13 * scale * (1 - trail * .7f), ThoughtPalette.WithAlpha(ThoughtEnergyGauge.Energy, 1 - trail * .85f));
            }
        }
        static void DrawShatter(ThoughtUiPainter painter, Vector2 center, int seed, float progress, float scale)
        {
            float flash = 1 - Mathf.Clamp01(progress / .25f);
            painter.Circle(center, (16 + 22 * (1 - flash)) * scale, ThoughtPalette.WithAlpha(Color.white, .8f * flash));
            float ring = (10 + 34 * (1 - Mathf.Pow(1 - progress, 3))) * scale;
            painter.Sector(center, ring, ring + 3 * scale * (1 - progress), 0, 360, ThoughtPalette.WithAlpha(ShardEdge, 1 - progress));
            for (int i = 0; i < Shards; i++)
            {
                float angle = (i * 360f / Shards + seed * 23) * Mathf.Deg2Rad;
                float speed = 34 + (i * 7 + seed * 5) % 4 * 9;
                Vector2 position = center + new Vector2(Mathf.Cos(angle) * speed * progress,
                    Mathf.Sin(angle) * speed * progress - 26 * progress + 62 * progress * progress) * scale;
                float spin = angle + progress * (i % 2 == 0 ? 7 : -7);
                float size = (7 + i % 3 * 2) * scale * (1 - progress * .5f), alpha = 1 - progress * progress;
                Shard(painter, position, size * 1.35f, spin, ThoughtPalette.WithAlpha(ShardEdge, alpha));
                Shard(painter, position, size * .85f, spin, ThoughtPalette.WithAlpha(ThoughtEnergyGauge.Energy, alpha));
            }
        }
        static void Shard(ThoughtUiPainter painter, Vector2 center, float size, float spin, Color color) =>
            painter.Triangle(center + Corner(spin) * size, center + Corner(spin + 2.4f) * size * .8f, center + Corner(spin + 3.7f) * size * .6f, color);
        static Vector2 Corner(float angle) => new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    }
}
