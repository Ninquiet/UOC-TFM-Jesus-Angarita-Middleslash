using System.Collections.Generic;
using UnityEngine;

namespace Aberracion
{
    [RequireComponent(typeof(MeshFilter))]
    public sealed class CalmMotes : MonoBehaviour
    {
        const float GoldenRatio = .618034f;

        [Range(4, 64)] public int count = 22;
        Mesh mesh;

        void Awake()
        {
            var positions = new Vector3[count * 4];
            var corners = new List<Vector2>();
            var seeds = new List<Vector2>();
            var triangles = new List<int>();
            for (int i = 0; i < count; i++)
            {
                int first = i * 4;
                var seed = new Vector2((i + .5f) / count, Mathf.Repeat(i * GoldenRatio, 1));
                for (int corner = 0; corner < 4; corner++)
                {
                    corners.Add(new Vector2(corner is 1 or 2 ? 1 : -1, corner > 1 ? 1 : -1));
                    seeds.Add(seed);
                }
                triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }
            mesh = new Mesh { name = "Calm motes", vertices = positions };
            mesh.SetUVs(0, corners);
            mesh.SetUVs(1, seeds);
            mesh.SetTriangles(triangles, 0);
            mesh.bounds = new Bounds(Vector3.up, Vector3.one * 7);
            GetComponent<MeshFilter>().sharedMesh = mesh;
        }
        void OnDestroy() => Destroy(mesh);
    }
}
