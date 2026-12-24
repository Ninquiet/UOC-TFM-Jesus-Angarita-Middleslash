using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class LearningRunAuthoring
    {
        public static ArenaTile Tile(CollapsingArena arena, Vector3 point, bool safe = true)
        {
            var tile = LearningLevelGeometry.FindTile(arena, point);
            if (!tile || Vector3.ProjectOnPlane(tile.transform.position - point, Vector3.up).sqrMagnitude > .1f)
            {
                var prefab = ArenaTilePalette.PickBase(arena);
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, arena.tileRoot);
                instance.transform.position = new Vector3(point.x, -.3f, point.z);
                tile = instance.GetComponent<ArenaTile>();
                PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
            }
            tile.permanent = safe;
            PrefabUtility.RecordPrefabInstancePropertyModifications(tile);
            return tile;
        }

        public static ArenaTile[] Rows(CollapsingArena arena, Vector3[] centers, Vector3 side)
        {
            var result = new List<ArenaTile>();
            foreach (var center in centers)
            {
                result.Add(Tile(arena, center - side));
                result.Add(Tile(arena, center + side));
            }
            return result.ToArray();
        }

        public static void Warnings(FragileTileRun crossing, Vector3[] centers, Vector3 side)
        {
            var old = crossing.GetComponent<FragileRunVisual>();
            if (old)
            {
                foreach (var line in old.rows) if (line) Undo.DestroyObjectImmediate(line.gameObject);
                Undo.DestroyObjectImmediate(old);
            }
            var visuals = crossing.gameObject.AddComponent<FragileRunVisual>();
            visuals.crossing = crossing;
            visuals.rows = new LineRenderer[centers.Length];
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Prefabs/Learning/LessonStroke.mat");
            for (int row = 0; row < centers.Length; row++)
            {
                var tile = crossing.tiles[row * 2];
                var root = new GameObject("Fragile floor warning");
                root.transform.SetParent(tile.transform, false);
                var line = root.AddComponent<LineRenderer>();
                line.sharedMaterial = material;
                line.useWorldSpace = false;
                line.loop = true;
                line.widthMultiplier = .045f;
                line.positionCount = 4;
                Vector3 along = Vector3.Cross(side, Vector3.up).normalized;
                Vector3 center = new Vector3(centers[row].x, .09f, centers[row].z);
                Vector3[] corners = { side * -1.9f - along * .9f, side * 1.9f - along * .9f,
                    side * 1.9f + along * .9f, side * -1.9f + along * .9f };
                for (int i = 0; i < corners.Length; i++) line.SetPosition(i, tile.transform.InverseTransformPoint(center + corners[i]));
                line.startColor = line.endColor = visuals.warningColor;
                visuals.rows[row] = line;
            }
        }

        public static void Exit(LevelStage stage, Vector3 point)
        {
            stage.gate.transform.position = point;
            if (stage.gate.barrier is BoxCollider box)
            {
                box.size = Vector3.one;
                stage.gate.door.localScale = new Vector3(.45f, 4.4f, 6);
                var center = stage.gate.door.localPosition;
                center.y = 2.2f;
                stage.gate.door.localPosition = center;
                stage.gate.openingHeight = 4.8f;
                PrefabUtility.RecordPrefabInstancePropertyModifications(box);
                PrefabUtility.RecordPrefabInstancePropertyModifications(stage.gate.door);
                PrefabUtility.RecordPrefabInstancePropertyModifications(stage.gate);
            }
            PrefabUtility.RecordPrefabInstancePropertyModifications(stage.gate.transform);
        }
    }
}
