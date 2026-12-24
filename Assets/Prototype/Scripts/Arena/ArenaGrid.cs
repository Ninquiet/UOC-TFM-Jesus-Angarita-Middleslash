using System.Collections.Generic;
using UnityEngine;

namespace Aberracion
{
    internal sealed class ArenaGrid
    {
        const float SeamTolerance = .02f;
        const float FootReach = .15f;
        readonly Dictionary<Vector2Int, ArenaTile> tiles = new Dictionary<Vector2Int, ArenaTile>();
        readonly Vector3 minimum;
        readonly float tileSize;

        public ArenaGrid(Bounds floor, float size)
        {
            minimum = new Vector3(floor.min.x, floor.max.y, floor.min.z);
            tileSize = size;
        }

        public IEnumerable<ArenaTile> Tiles => tiles.Values;
        public float SurfaceHeight => minimum.y;

        public Vector3 CellCenter(Vector2Int cell) => minimum +
            new Vector3((cell.x + .5f) * tileSize, 0, (cell.y + .5f) * tileSize);

        public Vector2Int CellAt(Vector3 position) => new Vector2Int(
            Mathf.FloorToInt((position.x - minimum.x) / tileSize),
            Mathf.FloorToInt((position.z - minimum.z) / tileSize));

        public void Add(ArenaTile tile)
        {
            Vector2Int cell = CellAt(tile.transform.position);
            if (!tiles.TryAdd(cell, tile)) Debug.LogError($"Two tiles occupy cell {cell}.", tile);
        }

        public ArenaTile SolidAt(Vector2Int cell) => tiles.TryGetValue(cell, out var tile) && tile.IsSolid ? tile : null;

        public ArenaTile SolidAt(Vector3 position) => SolidAt(CellAt(position));

        public int CompareRows(ArenaTile a, ArenaTile b)
        {
            Vector2Int first = CellAt(a.transform.position);
            Vector2Int second = CellAt(b.transform.position);
            int row = first.y.CompareTo(second.y);
            return row != 0 ? row : first.x.CompareTo(second.x);
        }

        public bool Supports(Vector3 position, float margin) =>
            Holds(position) && Holds(position + Vector3.right * margin) && Holds(position - Vector3.right * margin) &&
            Holds(position + Vector3.forward * margin) && Holds(position - Vector3.forward * margin);

        public bool HoldsFeet(Vector3 position) => Holds(position) ||
            Holds(position + new Vector3(FootReach, 0, FootReach)) || Holds(position + new Vector3(-FootReach, 0, FootReach)) ||
            Holds(position + new Vector3(FootReach, 0, -FootReach)) || Holds(position - new Vector3(FootReach, 0, FootReach));

        bool Holds(Vector3 position)
        {
            var tile = SolidAt(position);
            if (!tile) return false;
            Bounds bounds = tile.GetComponent<Collider>().bounds;
            return position.x >= bounds.min.x - SeamTolerance && position.x <= bounds.max.x + SeamTolerance &&
                position.z >= bounds.min.z - SeamTolerance && position.z <= bounds.max.z + SeamTolerance;
        }
    }
}
