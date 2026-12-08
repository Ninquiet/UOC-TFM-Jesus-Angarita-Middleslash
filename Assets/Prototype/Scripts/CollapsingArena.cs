using System.Collections.Generic;
using UnityEngine;

namespace Aberracion
{
    public sealed class CollapsingArena : MonoBehaviour
    {
        public Collider originalFloor;
        public Transform floorDecorations;
        public Transform boundaries;
        public CharacterActionStateMachine player;
        [Min(.1f)] public float tileSize = 2f;
        [Min(0)] public float startDelay = 0f;
        [Min(.1f)] public float collapseInterval = .75f;
        [Min(0)] public int impactTileCount = 3;

        public Transform tileRoot;
        public GameObject[] tilePalette;
        public GameObject defaultTilePrefab;
        public GameObject mossTilePrefab;
        public GameObject vegetationTilePrefab;
        public GameObject bridgeTilePrefab;
        public bool CollapsePaused { get; set; }

        readonly List<ArenaTile> collapseOrder = new List<ArenaTile>();
        readonly Dictionary<Vector2Int, ArenaTile> tiles = new Dictionary<Vector2Int, ArenaTile>();
        Vector3 minimum;
        float timer;
        int nextTile;
        int width;
        int depth;
        Bounds? activeArea;
        readonly ArenaCollapseForecast forecast = new ArenaCollapseForecast();
        internal void InvalidateForecast() => forecast.Invalidate();
        public float TimeUntilCollapse(Vector3 position)
        {
            if (!tiles.TryGetValue(CellAt(position),out var tile) || !tile.IsSolid) return 0;
            return enabled && !CollapsePaused ? forecast.Remaining(tile,collapseOrder,nextTile,timer,collapseInterval) : float.PositiveInfinity;
        }
        public bool SupportsFor(Vector3 position,float seconds,float margin=0)
        {
            return Supports(position,margin) && TimeUntilCollapse(position)>seconds &&
                TimeUntilCollapse(position+Vector3.right*margin)>seconds &&
                TimeUntilCollapse(position-Vector3.right*margin)>seconds &&
                TimeUntilCollapse(position+Vector3.forward*margin)>seconds &&
                TimeUntilCollapse(position-Vector3.forward*margin)>seconds;
        }

        public void ActivateArea(Bounds area)
        {
            forecast.Invalidate();
            activeArea = area;
            collapseOrder.Clear();
            foreach (var tile in tiles.Values)
                if (!tile.permanent && area.Contains(tile.transform.position))
                    collapseOrder.Add(tile);
            collapseOrder.Sort((a, b) =>
            {
                Vector2Int first = CellAt(a.transform.position);
                Vector2Int second = CellAt(b.transform.position);
                int row = first.y.CompareTo(second.y);
                return row != 0 ? row : first.x.CompareTo(second.x);
            });
            nextTile = 0;
            timer = collapseInterval - startDelay;
        }

        void Awake()
        {
            ConfigureGrid();
            bool generateAtRuntime = !tileRoot;
            if (!tileRoot)
            {
                var container = new GameObject("Tiles");
                container.transform.SetParent(transform, false);
                tileRoot = container.transform;
            }
            var authored = tileRoot.GetComponentsInChildren<ArenaTile>();
            if (generateAtRuntime)
            {
                Material material = originalFloor.GetComponent<Renderer>().sharedMaterial;
                for (int z = 0; z < depth; z++)
                    for (int x = 0; x < width; x++)
                        CreateTile(x, z, material);
                authored = tileRoot.GetComponentsInChildren<ArenaTile>();
            }
            foreach (var tile in authored)
            {
                tile.Initialize(this);
                Vector2Int cell = CellAt(tile.transform.position);
                if (!tiles.TryAdd(cell, tile))
                    Debug.LogError($"Two tiles occupy cell {cell}.", tile);
                else
                    collapseOrder.Add(tile);
            }
            collapseOrder.Sort((a, b) =>
            {
                Vector2Int first = CellAt(a.transform.position);
                Vector2Int second = CellAt(b.transform.position);
                int row = first.y.CompareTo(second.y);
                return row != 0 ? row : first.x.CompareTo(second.x);
            });
            originalFloor.enabled = false;
            originalFloor.GetComponent<Renderer>().enabled = false;
            if (floorDecorations)
            {
                foreach (Transform child in floorDecorations)
                    if (child.gameObject != originalFloor.gameObject && child != tileRoot)
                        child.gameObject.SetActive(false);
            }
            if (boundaries)
                boundaries.gameObject.SetActive(false);
            timer = collapseInterval - startDelay;
        }

        void Update()
        {
            if (CollapsePaused) return;
            timer += Time.deltaTime * player.EncounterTimeScale;
            while (timer >= collapseInterval && nextTile < collapseOrder.Count)
            {
                ArenaTile tile = collapseOrder[nextTile++];
                if (!tile || !tile.IsSolid || tile.permanent)
                    continue;
                timer -= collapseInterval;
                tile.Collapse();
            }
        }

        public bool Supports(Vector3 position, float margin = 0)
        {
            return Available(position) && Available(position + Vector3.right * margin) &&
                Available(position - Vector3.right * margin) && Available(position + Vector3.forward * margin) &&
                Available(position - Vector3.forward * margin);
        }

        bool Available(Vector3 position)
        {
            if (!tiles.TryGetValue(CellAt(position), out var tile) || !tile.IsSolid)
                return false;
            Bounds bounds = tile.GetComponent<Collider>().bounds;
            return position.x >= bounds.min.x && position.x <= bounds.max.x &&
                position.z >= bounds.min.z && position.z <= bounds.max.z;
        }

        public void DamageLanding(Vector3 position, Collider attacker = null)
        {
            Vector2Int landing = CellAt(position);
            int remaining = impactTileCount;
            int start = Random.Range(0, 8);
            Vector2Int[] neighbors = { new(-1,-1), new(0,-1), new(1,-1), new(1,0),
                new(1,1), new(0,1), new(-1,1), new(-1,0) };
            for (int i = 0; i < neighbors.Length && remaining > 0; i++)
            {
                Vector2Int cell = landing + neighbors[(start + i) % neighbors.Length];
                if (tiles.TryGetValue(cell, out var tile) && tile.IsSolid && !tile.permanent && !SupportsAttacker(tile, attacker))
                {
                    tile.Collapse();
                    remaining--;
                }
            }
        }

        static bool SupportsAttacker(ArenaTile tile, Collider attacker)
        {
            if (!attacker)
                return false;

            Bounds surface = tile.GetComponent<Collider>().bounds;
            Bounds body = attacker.bounds;
            return body.max.x >= surface.min.x && body.min.x <= surface.max.x &&
                body.max.z >= surface.min.z && body.min.z <= surface.max.z;
        }

        public void ConfigureGrid()
        {
            Bounds area = originalFloor.GetComponent<Renderer>().bounds;
            minimum = new Vector3(area.min.x, area.max.y, area.min.z);
            width = Mathf.Max(1, Mathf.RoundToInt(area.size.x / tileSize));
            depth = Mathf.Max(1, Mathf.RoundToInt(area.size.z / tileSize));
        }

        public GameObject CreateTile(int x, int z, Material material)
        {
            var prefab = PickBaseTilePrefab();
            var cube = prefab ? Instantiate(prefab) : GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = $"Tile {x} {z}";
            cube.transform.SetParent(tileRoot, false);
            cube.transform.position = minimum + new Vector3((x + .5f) * tileSize, -.3f, (z + .5f) * tileSize);
            if (prefab)
                cube.transform.localScale *= tileSize / 2f;
            else
            {
                cube.transform.localScale = new Vector3(tileSize, .6f, tileSize);
                cube.GetComponent<Renderer>().sharedMaterial = material;
            }
            if (!cube.GetComponent<ArenaTile>()) cube.AddComponent<ArenaTile>();
            return cube;
        }

        public GameObject PickBaseTilePrefab()
        {
            int variant = Random.Range(0, 10);
            if (variant >= 8 && vegetationTilePrefab) return vegetationTilePrefab;
            if (variant >= 5 && mossTilePrefab) return mossTilePrefab;
            return defaultTilePrefab;
        }

        public Vector3 CellCenter(Vector2Int cell) => minimum +
            new Vector3((cell.x + .5f) * tileSize, 0, (cell.y + .5f) * tileSize);

        public Vector2Int CellAt(Vector3 position) => new Vector2Int(
            Mathf.FloorToInt((position.x - minimum.x) / tileSize),
            Mathf.FloorToInt((position.z - minimum.z) / tileSize));

        public void Restore()
        {
            forecast.Invalidate();
            foreach (var tile in tiles.Values)
                tile.Restore();
            timer = collapseInterval - startDelay;
            nextTile = 0;
            if (activeArea.HasValue)
                ActivateArea(activeArea.Value);
        }
        public void RestoreAreas(Bounds room,Bounds checkpoint)
        {
            foreach(var tile in tiles.Values)
                if(room.Contains(tile.OriginalPosition) || checkpoint.Contains(tile.OriginalPosition))
                    tile.Restore();
            forecast.Invalidate();
        }
        public void CollapseArea(Bounds area)
        {
            foreach(var tile in tiles.Values)
                if(area.Contains(tile.OriginalPosition)) tile.Collapse(true);
        }
    }
}

