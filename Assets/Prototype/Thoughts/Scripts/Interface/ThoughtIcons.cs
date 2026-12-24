using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class ThoughtIcons
    {
        public static void Draw(ThoughtUiPainter painter, Vector2 center, float size, ThoughtActionKind kind, Color color)
        {
            var pen = new ThoughtIconPen(painter, center, size, color);
            switch (kind)
            {
                case ThoughtActionKind.Attack: Slash(pen); break;
                case ThoughtActionKind.Dodge: Dash(pen); break;
                case ThoughtActionKind.Sheathe: BladeIntoSlot(pen); break;
                case ThoughtActionKind.Jump: RiseOverGap(pen); break;
                case ThoughtActionKind.Run: ForwardRush(pen); break;
                case ThoughtActionKind.Break: SplitBlock(pen); break;
                case ThoughtActionKind.Gather: GemInHand(pen); break;
                case ThoughtActionKind.Flower: Petals(pen); break;
                case ThoughtActionKind.Insect: Wings(pen); break;
                case ThoughtActionKind.Hum: Waves(pen); break;
                default: Gaze(pen); break;
            }
        }
        static void Slash(ThoughtIconPen pen)
        {
            const int Steps = 16;
            for (int i = 0; i < Steps; i++)
            {
                Vector2 a = Edge(i, 0), b = Edge(i, 1), c = Edge(i + 1, 1), d = Edge(i + 1, 0);
                pen.Triangle(a.x, a.y, b.x, b.y, c.x, c.y);
                pen.Triangle(a.x, a.y, c.x, c.y, d.x, d.y);
            }

            Vector2 Edge(int step, float side)
            {
                float progress = step / (float)Steps;
                float angle = Mathf.Lerp(-100, 100, progress) * Mathf.Deg2Rad - Mathf.PI / 4;
                float radius = 1.25f - side * .75f * Mathf.Sin(progress * Mathf.PI);
                return new Vector2(-.3f + Mathf.Cos(angle) * radius, .3f + Mathf.Sin(angle) * radius);
            }
        }
        static void Dash(ThoughtIconPen pen)
        {
            for (int i = 0; i < 3; i++)
            {
                float tip = 1.2f - i * .78f, height = .95f - i * .2f, width = .4f - i * .1f;
                pen.Stroke(tip - .62f, -height, tip, 0, width);
                pen.Stroke(tip - .62f, height, tip, 0, width);
                pen.Dot(tip, 0, width * .5f);
            }
        }
        static void BladeIntoSlot(ThoughtIconPen pen)
        {
            pen.Box(-.24f, -1.25f, .24f, 0);
            pen.Triangle(-.24f, 0, .24f, 0, 0, .5f);
            pen.Stroke(-.75f, -.1f, -.75f, 1.05f, .28f);
            pen.Stroke(.75f, -.1f, .75f, 1.05f, .28f);
            pen.Stroke(-.89f, 1.05f, .89f, 1.05f, .28f);
        }
        static void RiseOverGap(ThoughtIconPen pen)
        {
            pen.Triangle(-.8f, .2f, .8f, .2f, 0, -1.1f);
            pen.Box(-1.2f, .65f, -.42f, 1.05f);
            pen.Box(.42f, .65f, 1.2f, 1.05f);
        }
        static void ForwardRush(ThoughtIconPen pen)
        {
            pen.Triangle(.05f, -.95f, .05f, .95f, 1.25f, 0);
            pen.Stroke(-.75f, -.6f, -.15f, -.6f, .26f);
            pen.Stroke(-1.25f, 0, -.15f, 0, .26f);
            pen.Stroke(-.75f, .6f, -.15f, .6f, .26f);
        }
        static void SplitBlock(ThoughtIconPen pen)
        {
            pen.Triangle(-1.1f, -.95f, .3f, -1.1f, -1, .5f);
            pen.Triangle(.3f, -1.1f, -.3f, -.05f, -1, .5f);
            pen.Triangle(1.1f, .95f, -.3f, 1.1f, 1, -.5f);
            pen.Triangle(-.3f, 1.1f, .3f, .05f, 1, -.5f);
        }
        static void GemInHand(ThoughtIconPen pen)
        {
            pen.Triangle(-.55f, -.45f, .55f, -.45f, 0, -1.2f);
            pen.Triangle(-.55f, -.45f, .55f, -.45f, 0, .3f);
            pen.Arc(0, -.1f, .9f, 1.18f, 200, 140);
        }
        static void Gaze(ThoughtIconPen pen)
        {
            pen.Arc(0, .75f, 1.25f, 1.45f, 32, 116);
            pen.Arc(0, -.75f, 1.25f, 1.45f, 212, 116);
            pen.Dot(0, 0, .42f);
        }
        static void Petals(ThoughtIconPen pen)
        {
            for (int i = 0; i < 5; i++)
            {
                float angle = (i * 72 - 90) * Mathf.Deg2Rad;
                pen.Dot(Mathf.Cos(angle) * .78f, Mathf.Sin(angle) * .78f, .4f);
            }
            pen.Dot(0, 0, .24f);
        }
        static void Wings(ThoughtIconPen pen)
        {
            foreach (int side in new[] { -1, 1 })
            {
                pen.Triangle(side * .16f, .1f, side * 1.2f, -1, side * 1.1f, .2f);
                pen.Triangle(side * .16f, .2f, side * .95f, .35f, side * .7f, 1.05f);
            }
        }
        static void Waves(ThoughtIconPen pen)
        {
            const int Steps = 16;
            for (int row = -1; row <= 1; row += 2)
                for (int i = 0; i < Steps; i++)
                {
                    pen.Stroke(Along(i), Crest(i, row), Along(i + 1), Crest(i + 1, row), .3f);
                    pen.Dot(Along(i), Crest(i, row), .15f);
                }

            float Along(int step) => Mathf.Lerp(-1.15f, 1.15f, step / (float)Steps);
            float Crest(int step, int row) => row * .48f + Mathf.Sin(step * Mathf.PI * 4 / Steps) * .3f;
        }
    }
}
