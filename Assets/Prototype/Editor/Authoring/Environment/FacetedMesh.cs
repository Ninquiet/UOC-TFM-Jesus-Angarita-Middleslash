using System.Collections.Generic;
using UnityEngine;

namespace Aberracion.Editor
{
    internal sealed class FacetedMesh
    {
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<int>[] triangles;

        public FacetedMesh(int materials)
        {
            triangles = new List<int>[materials];
            for (int i = 0; i < materials; i++) triangles[i] = new List<int>();
        }

        public void Triangle(int material, Vector3 a, Vector3 b, Vector3 c, Vector3 outward)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a);
            if (normal.sqrMagnitude < 1e-12f) return;
            if (Vector3.Dot(normal, outward) < 0) (b, c) = (c, b);
            for (int i = 0; i < 3; i++) triangles[material].Add(vertices.Count + i);
            vertices.Add(a);
            vertices.Add(b);
            vertices.Add(c);
        }

        public void Quad(int material, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward)
        {
            Triangle(material, a, b, c, outward);
            Triangle(material, a, c, d, outward);
        }

        public void Lathe(int material, Vector3 origin, Vector3 axis, Vector2[] profile, int sides)
        {
            Vector3 side = Vector3.Cross(axis, Mathf.Abs(axis.y) > .9f ? Vector3.right : Vector3.up).normalized;
            Vector3 other = Vector3.Cross(axis, side);
            for (int i = 0; i < sides; i++)
            {
                Vector3 from = Direction(i), to = Direction(i + 1);
                for (int j = 1; j < profile.Length; j++)
                {
                    Vector3 slope = axis * (profile[j].x - profile[j - 1].x) + from * (profile[j].y - profile[j - 1].y);
                    Vector3 outward = Vector3.Cross(slope, Vector3.Cross(axis, from));
                    Quad(material, Point(profile[j - 1], from), Point(profile[j - 1], to), Point(profile[j], to), Point(profile[j], from), outward);
                }
            }
            Vector3 Direction(int index)
            {
                float angle = index * Mathf.PI * 2 / sides;
                return side * Mathf.Cos(angle) + other * Mathf.Sin(angle);
            }
            Vector3 Point(Vector2 step, Vector3 direction) => origin + axis * step.x + direction * step.y;
        }

        public void Write(Mesh mesh, Vector3 origin, Vector3 size)
        {
            mesh.Clear();
            mesh.SetVertices(vertices.ConvertAll(point =>
                new Vector3((point.x - origin.x) / size.x, (point.y - origin.y) / size.y, (point.z - origin.z) / size.z)));
            mesh.subMeshCount = triangles.Length;
            for (int i = 0; i < triangles.Length; i++) mesh.SetTriangles(triangles[i], i);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }
    }
}
