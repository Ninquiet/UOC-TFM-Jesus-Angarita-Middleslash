using System.Collections.Generic;
using UnityEngine;

namespace Aberracion.Editor
{
    internal static class DesertMeshes
    {
        const int Rings = 130;
        const int Segments = 280;
        const float Nearest = 3;
        const float Farthest = 1100;

        public static float DuneHeight(float x, float z)
        {
            float distance = Mathf.Sqrt(x * x + z * z);
            float open = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(15, 150, distance));
            float warp = Mathf.PerlinNoise(x * .006f + 40, z * .006f + 12) * 90;
            float great = Ridge((x * .8f + z * .5f + warp) * .0085f, (z * .7f - x * .4f) * .004f);
            float small = Ridge((x * .55f - z * .8f + warp * .5f) * .025f + 9, (x * .7f + z) * .021f + 5);
            return Mathf.Lerp(2, 30, open) * great + Mathf.Lerp(.5f, 5, open) * small;
        }

        static float Ridge(float x, float y)
        {
            float crest = 1 - Mathf.Abs(Mathf.PerlinNoise(x + 100, y + 100) * 2 - 1);
            return crest * crest;
        }

        public static Mesh Dunes()
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int ring = 0; ring <= Rings; ring++)
                for (int segment = 0; segment <= Segments; segment++)
                {
                    float radius = ring == 0 ? 0 : Nearest * Mathf.Pow(Farthest / Nearest, (ring - 1f) / (Rings - 1));
                    float angle = segment * Mathf.PI * 2 / Segments;
                    float x = Mathf.Cos(angle) * radius, z = Mathf.Sin(angle) * radius;
                    vertices.Add(new Vector3(x, DuneHeight(x, z), z));
                }
            for (int ring = 0; ring < Rings; ring++)
                for (int segment = 0; segment < Segments; segment++)
                {
                    int a = ring * (Segments + 1) + segment, b = a + Segments + 1;
                    triangles.AddRange(new[] { a, a + 1, b, a + 1, b + 1, b });
                }
            var mesh = new Mesh { name = "Dunes" };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static Mesh Pyramid(string name, int steps, float top)
        {
            var builder = new FlatMesh();
            if (steps <= 1) builder.Frustum(0, 1, .5f, .5f * top);
            for (int i = 0; steps > 1 && i < steps; i++)
            {
                float half = Mathf.Lerp(.5f, .5f * top, i / (float)steps);
                builder.Frustum(i / (float)steps, (i + 1f) / steps, half, half * .94f);
            }
            return builder.Build(name);
        }

        public static Mesh Obelisk()
        {
            var builder = new FlatMesh();
            builder.Frustum(0, .88f, .5f, .32f);
            builder.Frustum(.88f, 1, .32f, 0);
            return builder.Build("Obelisk");
        }

        sealed class FlatMesh
        {
            readonly List<Vector3> vertices = new List<Vector3>();
            readonly List<int> triangles = new List<int>();

            public void Frustum(float bottom, float top, float lower, float upper)
            {
                Vector3 Corner(int index, float half, float height) =>
                    new Vector3(index is 0 or 3 ? -half : half, height, index < 2 ? -half : half);
                for (int side = 0; side < 4; side++)
                {
                    int next = (side + 1) % 4;
                    Quad(Corner(side, lower, bottom), Corner(side, upper, top), Corner(next, upper, top), Corner(next, lower, bottom));
                }
                if (upper > 0) Quad(Corner(0, upper, top), Corner(3, upper, top), Corner(2, upper, top), Corner(1, upper, top));
            }

            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                int first = vertices.Count;
                vertices.AddRange(new[] { a, b, c, d });
                triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }

            public Mesh Build(string name)
            {
                var mesh = new Mesh { name = name };
                mesh.SetVertices(vertices);
                mesh.SetTriangles(triangles, 0);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                return mesh;
            }
        }
    }
}
