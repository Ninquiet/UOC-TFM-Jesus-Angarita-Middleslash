using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class TilePatternAuthoring
    {
        const float PatchSize = 4.3f;
        const float MossThreshold = .56f;
        const float PlantThreshold = .6f;
        const float StrayChance = .05f;
        const float MaximumSinking = .045f;

        public static void Dress(CollapsingArena arena, int seed)
        {
            arena.ConfigureGrid();
            var fragile = new HashSet<ArenaTile>(Object.FindObjectsByType<FragileTileRun>(FindObjectsInactive.Include,
                FindObjectsSortMode.None).SelectMany(run => run.tiles));
            var looks = new Dictionary<Vector2Int, int>();
            var tiles = arena.tileRoot.GetComponentsInChildren<ArenaTile>(true)
                .Where(tile => IsBase(arena, tile)).OrderBy(tile => arena.CellAt(tile.transform.position).y)
                .ThenBy(tile => arena.CellAt(tile.transform.position).x).ToArray();
            foreach (var tile in tiles)
            {
                Vector2Int cell = arena.CellAt(tile.transform.position);
                var prefab = PrefabFor(arena, cell, seed);
                bool hasGuidance = fragile.Contains(tile) || tile.GetComponentInChildren<LessonSignal>(true);
                bool hasProp = tile.transform.childCount > 1;
                if (hasGuidance || (hasProp && prefab == arena.vegetationTilePrefab)) prefab = arena.defaultTilePrefab;
                if (PrefabUtility.GetCorrespondingObjectFromSource(tile.gameObject) != prefab)
                    PrefabUtility.ReplacePrefabAssetOfPrefabInstance(tile.gameObject, prefab, InteractionMode.AutomatedAction);
                looks[cell] = Vary(tile, cell, seed, looks);
            }
            EditorSceneManager.MarkSceneDirty(arena.gameObject.scene);
        }

        public static GameObject PrefabFor(CollapsingArena arena, Vector2Int cell, int seed)
        {
            var random = RandomAt(cell, seed);
            if (random.NextDouble() < StrayChance)
                return random.NextDouble() < .5 ? arena.mossTilePrefab : arena.vegetationTilePrefab;
            float moss = Patch(cell, seed, 0);
            if (moss > MossThreshold) return arena.mossTilePrefab;
            return Patch(cell, seed, 61) > PlantThreshold ? arena.vegetationTilePrefab : arena.defaultTilePrefab;
        }

        public static int Vary(ArenaTile tile, Vector2Int cell, int seed, IReadOnlyDictionary<Vector2Int, int> looks = null)
        {
            var random = RandomAt(cell, seed + 1);
            int look = random.Next(8);
            if (looks != null)
                while (Repeats(looks, cell + Vector2Int.left, look) || Repeats(looks, cell + Vector2Int.down, look))
                    look = (look + 3) % 8;
            float sinking = (float)random.NextDouble() * MaximumSinking;
            foreach (var filter in tile.transform.GetChild(0).GetComponentsInChildren<MeshFilter>(true))
            {
                bool stone = filter.name.EndsWith("_Stone");
                Quaternion turn = stone
                    ? Quaternion.Euler(0, 0, look % 4 * 90) * Quaternion.Euler(look >= 4 ? 180 : 0, 0, 0)
                    : Quaternion.Euler(0, 0, (float)random.NextDouble() * 360);
                float scale = stone ? 1 : Mathf.Lerp(.7f, .92f, (float)random.NextDouble());
                Vector3 pivot = stone ? filter.sharedMesh.bounds.center : Vector3.zero;
                var part = filter.transform;
                Undo.RecordObject(part, "Vary tile");
                part.localRotation = turn;
                part.localScale = Vector3.one * scale;
                part.localPosition = pivot - turn * pivot + part.parent.InverseTransformVector(Vector3.down * sinking);
                PrefabUtility.RecordPrefabInstancePropertyModifications(part);
            }
            return look;
        }

        static bool Repeats(IReadOnlyDictionary<Vector2Int, int> looks, Vector2Int cell, int look) =>
            looks.TryGetValue(cell, out int other) && other == look;

        static bool IsBase(CollapsingArena arena, ArenaTile tile)
        {
            var source = PrefabUtility.GetCorrespondingObjectFromSource(tile.gameObject);
            return source && (source == arena.defaultTilePrefab || source == arena.mossTilePrefab ||
                source == arena.vegetationTilePrefab);
        }

        static float Patch(Vector2Int cell, int seed, float layer)
        {
            float x = cell.x / PatchSize + seed * 13.7f + layer, y = cell.y / PatchSize + seed * 7.3f + layer;
            return Mathf.PerlinNoise(x, y) * .7f + Mathf.PerlinNoise(x * 2.7f + 31, y * 2.7f + 17) * .3f;
        }

        static System.Random RandomAt(Vector2Int cell, int seed) =>
            new System.Random(unchecked((cell.x * 73856093) ^ (cell.y * 19349663) ^ (seed * 83492791)));
    }
}
