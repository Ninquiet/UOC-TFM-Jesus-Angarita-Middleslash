using UnityEngine;

namespace Aberracion
{
    internal static class LandingCrater
    {
        static readonly Vector2Int[] Neighbors = { new(-1, -1), new(0, -1), new(1, -1), new(1, 0),
            new(1, 1), new(0, 1), new(-1, 1), new(-1, 0) };

        public static void Open(ArenaGrid grid, Vector3 position, int tileCount, Collider attacker)
        {
            Vector2Int landing = grid.CellAt(position);
            int start = Random.Range(0, Neighbors.Length);
            for (int i = 0; i < Neighbors.Length && tileCount > 0; i++)
            {
                var tile = grid.SolidAt(landing + Neighbors[(start + i) % Neighbors.Length]);
                if (!tile || tile.permanent || Carries(tile, attacker)) continue;
                tile.Collapse();
                tileCount--;
            }
        }

        static bool Carries(ArenaTile tile, Collider attacker)
        {
            if (!attacker) return false;
            Bounds surface = tile.GetComponent<Collider>().bounds;
            Bounds body = attacker.bounds;
            return body.max.x >= surface.min.x && body.min.x <= surface.max.x &&
                body.max.z >= surface.min.z && body.min.z <= surface.max.z;
        }
    }
}
