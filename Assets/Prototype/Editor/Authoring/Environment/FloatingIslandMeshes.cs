using UnityEngine;

namespace Aberracion.Editor
{
    internal static class FloatingIslandMeshes
    {
        const int Sides = 15;
        const int Ground = 0;
        const int Rock = 1;
        static readonly Vector2[] Underside =
        {
            new Vector2(1, 0), new Vector2(1.03f, -.1f), new Vector2(.8f, -.3f), new Vector2(.62f, -.42f),
            new Vector2(.4f, -.78f), new Vector2(.2f, -1.05f), new Vector2(.03f, -1.5f)
        };

        public static Mesh Create(int seed)
        {
            var random = new System.Random(seed);
            float Jitter(float amount) => ((float)random.NextDouble() * 2 - 1) * amount;
            var outline = new float[Sides];
            for (int i = 0; i < Sides; i++) outline[i] = 1 + Jitter(.24f);
            var rings = new Vector3[Underside.Length][];
            for (int ring = 0; ring < rings.Length; ring++)
            {
                rings[ring] = new Vector3[Sides];
                float roughness = ring == 0 ? 0 : .13f;
                for (int i = 0; i < Sides; i++)
                {
                    float angle = i * Mathf.PI * 2 / Sides + Jitter(ring == 0 ? 0 : .12f);
                    float radius = Underside[ring].x * outline[i] * (1 + Jitter(roughness));
                    rings[ring][i] = new Vector3(Mathf.Cos(angle) * radius, Underside[ring].y * (1 + Jitter(roughness * 2)), Mathf.Sin(angle) * radius);
                }
            }
            var builder = new FacetedMesh(2);
            var plateau = new Vector3[Sides];
            for (int i = 0; i < Sides; i++) plateau[i] = rings[0][i] * (.6f + Jitter(.1f)) + Vector3.up * (.04f + Jitter(.03f));
            for (int i = 0; i < Sides; i++)
            {
                int next = (i + 1) % Sides;
                builder.Triangle(Ground, Vector3.up * .06f, plateau[i], plateau[next], Vector3.up);
                builder.Quad(Ground, rings[0][i], rings[0][next], plateau[next], plateau[i], Vector3.up);
                Vector3 outward = rings[0][i] + rings[0][next];
                for (int ring = 1; ring < rings.Length; ring++)
                    builder.Quad(Rock, rings[ring - 1][i], rings[ring - 1][next], rings[ring][next], rings[ring][i], outward + Vector3.down * .2f);
            }
            var mesh = new Mesh { name = "FloatingIsland" + seed };
            builder.Write(mesh, Vector3.zero, Vector3.one);
            return mesh;
        }
    }
}
