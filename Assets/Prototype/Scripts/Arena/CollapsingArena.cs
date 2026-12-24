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
        readonly ArenaCollapseForecast forecast = new ArenaCollapseForecast();
        ArenaGrid grid;
        ArenaGrid Grid => grid ??= MeasureGrid();
        float timer;
        int nextTile;
        Bounds? activeArea;
        float areaInterval;
        float Interval => areaInterval > 0 ? areaInterval : collapseInterval;

        public float SurfaceHeight => Grid.SurfaceHeight;
        public Vector3 CellCenter(Vector2Int cell) => Grid.CellCenter(cell);
        public Vector2Int CellAt(Vector3 position) => Grid.CellAt(position);
        public bool Supports(Vector3 position, float margin = 0) => Grid.Supports(position, margin);
        public bool HoldsFeet(Vector3 position) => Grid.HoldsFeet(position);

        public void ConfigureGrid() => grid = MeasureGrid();
        ArenaGrid MeasureGrid() => new ArenaGrid(originalFloor.GetComponent<Renderer>().bounds, tileSize);
        internal void InvalidateForecast() => forecast.Invalidate();

        void Awake()
        {
            foreach (var tile in tileRoot.GetComponentsInChildren<ArenaTile>())
            {
                tile.Initialize(this);
                Grid.Add(tile);
            }
            collapseOrder.AddRange(Grid.Tiles);
            collapseOrder.Sort(Grid.CompareRows);
            HideOriginalFloor();
            timer = collapseInterval - startDelay;
        }

        void HideOriginalFloor()
        {
            originalFloor.enabled = false;
            originalFloor.GetComponent<Renderer>().enabled = false;
            if (floorDecorations)
                foreach (Transform child in floorDecorations)
                    if (child.gameObject != originalFloor.gameObject && child != tileRoot) child.gameObject.SetActive(false);
            if (boundaries) boundaries.gameObject.SetActive(false);
        }

        void Update()
        {
            if (CollapsePaused) return;
            timer += Time.deltaTime * player.EncounterTimeScale;
            while (timer >= Interval && nextTile < collapseOrder.Count)
            {
                ArenaTile tile = collapseOrder[nextTile++];
                if (!tile || !tile.IsSolid || tile.permanent)
                    continue;
                timer -= Interval;
                tile.Collapse();
            }
        }

        public float TimeUntilCollapse(Vector3 position)
        {
            var tile = Grid.SolidAt(position);
            if (!tile) return 0;
            return enabled && !CollapsePaused
                ? forecast.Remaining(tile, collapseOrder, nextTile, timer, Interval) : float.PositiveInfinity;
        }

        public bool SupportsFor(Vector3 position, float seconds, float margin = 0) =>
            Supports(position, margin) && TimeUntilCollapse(position) > seconds &&
            TimeUntilCollapse(position + Vector3.right * margin) > seconds &&
            TimeUntilCollapse(position - Vector3.right * margin) > seconds &&
            TimeUntilCollapse(position + Vector3.forward * margin) > seconds &&
            TimeUntilCollapse(position - Vector3.forward * margin) > seconds;

        public void ActivateArea(Bounds area, float interval = 0)
        {
            areaInterval = interval;
            forecast.Invalidate();
            activeArea = area;
            collapseOrder.Clear();
            foreach (var tile in Grid.Tiles)
                if (!tile.permanent && area.Contains(tile.transform.position))
                    collapseOrder.Add(tile);
            collapseOrder.Sort(Grid.CompareRows);
            nextTile = 0;
            timer = Interval - startDelay;
        }

        public void DamageLanding(Vector3 position, Collider attacker = null) =>
            LandingCrater.Open(Grid, position, impactTileCount, attacker);

        public void Restore()
        {
            forecast.Invalidate();
            foreach (var tile in Grid.Tiles) tile.Restore();
            timer = collapseInterval - startDelay;
            nextTile = 0;
            if (activeArea.HasValue) ActivateArea(activeArea.Value, areaInterval);
        }

        public void RestoreAreas(Bounds room, Bounds checkpoint)
        {
            foreach (var tile in Grid.Tiles)
                if (room.Contains(tile.OriginalPosition) || checkpoint.Contains(tile.OriginalPosition)) tile.Restore();
            forecast.Invalidate();
        }

        public void CollapseBeyond(Vector3 center, float radius)
        {
            foreach (var tile in Grid.Tiles)
                if (Vector3.ProjectOnPlane(tile.OriginalPosition - center, Vector3.up).sqrMagnitude > radius * radius) tile.Collapse(true);
        }

        public void CollapseArea(Bounds area)
        {
            foreach (var tile in Grid.Tiles)
                if (area.Contains(tile.OriginalPosition)) tile.Collapse(true);
        }
    }
}
