using UnityEngine;

namespace Aberracion.Editor
{
    internal static class GreatswordShape
    {
        public const int Steel = 0, Edge = 1, Glow = 2;
        public const int Metal = 0, Wrap = 1, Core = 2;
        const float Ridge = .08f;

        static readonly AnimationCurve LeftEdge = Outline((.1f, .12f), (.36f, .12f), (.5f, .27f), (.68f, .19f), (1.5f, .205f), (2.35f, .25f), (2.68f, .25f), (2.98f, .1f));
        static readonly AnimationCurve RightEdge = Outline((.1f, .12f), (.36f, .12f), (.5f, .27f), (.68f, .19f), (1.5f, .205f), (2.2f, .25f), (2.98f, -.1f));
        static readonly AnimationCurve Slit = Outline((.1f, 0), (.56f, 0), (.62f, .05f), (.7f, .07f), (.78f, .05f), (.84f, .024f), (2.12f, .024f), (2.3f, 0), (2.98f, 0));
        static readonly float[] Stations = { .1f, .36f, .5f, .56f, .62f, .7f, .78f, .84f, 1.5f, 2.12f, 2.2f, 2.3f, 2.35f, 2.68f, 2.98f };

        static AnimationCurve Outline(params (float z, float x)[] points)
        {
            var curve = new AnimationCurve();
            foreach (var point in points) curve.AddKey(new Keyframe(point.z, point.x));
            for (int i = 0; i < curve.length; i++)
            {
                UnityEditor.AnimationUtility.SetKeyLeftTangentMode(curve, i, UnityEditor.AnimationUtility.TangentMode.Linear);
                UnityEditor.AnimationUtility.SetKeyRightTangentMode(curve, i, UnityEditor.AnimationUtility.TangentMode.Linear);
            }
            return curve;
        }

        public static FacetedMesh Blade()
        {
            var mesh = new FacetedMesh(3);
            for (int i = 1; i < Stations.Length; i++)
            {
                Half(mesh, -1, LeftEdge, Stations[i - 1], Stations[i]);
                Half(mesh, 1, RightEdge, Stations[i - 1], Stations[i]);
                SlitCore(mesh, Stations[i - 1], Stations[i]);
            }
            for (int i = 0; i < 4; i++)
                foreach (int side in new[] { -1, 1 })
                    foreach (int face in new[] { -1, 1 }) Rune(mesh, side, face, 1.02f + i * .26f, .065f - i * .008f);
            foreach (int side in new[] { -1, 1 })
                mesh.Quad(Steel, new Vector3(0, Ridge * .7f, .1f), new Vector3(side * .12f, 0, .1f),
                    new Vector3(side * .12f, 0, .1f), new Vector3(0, -Ridge * .7f, .1f), Vector3.back);
            return mesh;
        }

        static void Half(FacetedMesh mesh, int side, AnimationCurve outline, float from, float to)
        {
            foreach (int face in new[] { -1, 1 })
            {
                Vector3 up = Vector3.up * face;
                mesh.Quad(Steel, Inner(from), Inner(to), Spine(to), Spine(from), up);
                mesh.Quad(Edge, Spine(from), Spine(to), Rim(to), Rim(from), up);
                mesh.Quad(Steel, Inner(from), Inner(to), Center(to), Center(from), Vector3.left * side);

                Vector3 Inner(float z) => new Vector3(side * Slit.Evaluate(z), face * Thickness(z) * .72f, z);
                Vector3 Center(float z) => new Vector3(side * Slit.Evaluate(z), 0, z);
                Vector3 Rim(float z) => new Vector3(side * outline.Evaluate(z), 0, z);
                Vector3 Spine(float z)
                {
                    float slit = Slit.Evaluate(z);
                    return new Vector3(side * Mathf.Lerp(slit, outline.Evaluate(z), .56f), face * Thickness(z), z);
                }
            }
        }

        static float Thickness(float z) => z >= 2.97f ? 0 : Mathf.Lerp(Ridge, Ridge * .6f, Mathf.InverseLerp(1.2f, 2.9f, z));

        static void SlitCore(FacetedMesh mesh, float from, float to)
        {
            float start = Slit.Evaluate(from), end = Slit.Evaluate(to);
            if (start + end <= 0) return;
            foreach (int face in new[] { -1, 1 })
                mesh.Quad(Glow, new Vector3(-start, face * .02f, from), new Vector3(-end, face * .02f, to),
                    new Vector3(end, face * .02f, to), new Vector3(start, face * .02f, from), Vector3.up * face);
        }

        static void Rune(FacetedMesh mesh, int side, int face, float z, float length)
        {
            float x = side * .072f, y = face * (Ridge * .86f + .006f);
            Vector3 up = Vector3.up * face;
            mesh.Quad(Glow, new Vector3(x, y, z - length), new Vector3(x + side * .022f, y, z),
                new Vector3(x, y, z + length), new Vector3(x - side * .008f, y, z), up);
        }

        public static FacetedMesh Hilt()
        {
            var mesh = new FacetedMesh(3);
            var wrap = new Vector2[13];
            for (int i = 0; i < wrap.Length; i++) wrap[i] = new Vector2(-.4f + i * .044f, i % 2 == 0 ? .034f : .046f);
            mesh.Lathe(Wrap, Vector3.zero, Vector3.forward, wrap, 8);
            mesh.Lathe(Metal, Vector3.zero, Vector3.forward, new[] { new Vector2(-.44f, 0), new Vector2(-.44f, .05f), new Vector2(-.4f, .06f), new Vector2(-.37f, .04f) }, 8);
            Boss(mesh, new Vector3(0, 0, -.5f), .085f, .05f);
            foreach (int side in new[] { -1, 1 }) Ear(mesh, side);
            Boss(mesh, new Vector3(0, 0, .22f), .15f, .115f);
            return mesh;
        }

        static void Boss(FacetedMesh mesh, Vector3 center, float radius, float height)
        {
            foreach (int face in new[] { -1, 1 })
            {
                Vector3 axis = Vector3.up * face;
                mesh.Lathe(Metal, center, axis, new[] { new Vector2(0, radius), new Vector2(height * .7f, radius * .94f),
                    new Vector2(height, radius * .74f), new Vector2(height * .72f, radius * .52f) }, 12);
                mesh.Lathe(Core, center, axis, new[] { new Vector2(height * .72f, radius * .53f), new Vector2(height * .95f, radius * .24f), new Vector2(height, 0) }, 12);
            }
        }

        static void Ear(FacetedMesh mesh, int side)
        {
            Vector2[] outline = { new Vector2(.05f, .1f), new Vector2(.27f, .06f), new Vector2(.47f, .16f), new Vector2(.52f, .5f), new Vector2(.36f, .34f), new Vector2(.2f, .32f), new Vector2(.05f, .34f) };
            var middle = new Vector2(.27f, .2f);
            foreach (int face in new[] { -1, 1 })
                for (int i = 0; i < outline.Length; i++)
                {
                    Vector2 a = outline[i], b = outline[(i + 1) % outline.Length];
                    Vector2 innerA = Vector2.Lerp(a, middle, .34f), innerB = Vector2.Lerp(b, middle, .34f);
                    Vector3 up = Vector3.up * face;
                    mesh.Quad(Metal, At(a, .02f), At(b, .02f), At(innerB, .075f), At(innerA, .075f), up);
                    mesh.Triangle(Wrap, At(innerA, .075f), At(innerB, .075f), At(middle, .055f), up);
                    Vector2 away = (a + b) * .5f - middle;
                    mesh.Quad(Metal, At(a, .02f), At(b, .02f), At(b, 0), At(a, 0), new Vector3(away.x * side, 0, away.y));

                    Vector3 At(Vector2 point, float height) => new Vector3(point.x * side, height * face, point.y);
                }
        }
    }
}
