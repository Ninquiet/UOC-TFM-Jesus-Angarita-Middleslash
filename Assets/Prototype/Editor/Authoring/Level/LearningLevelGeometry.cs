using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class LearningLevelGeometry
    {
        public static void ConfigureTraversal(LevelStage stage)
        {
            var arena = stage.progression.arena;
            var remove = new List<ArenaTile>();
            foreach (var tile in arena.tileRoot.GetComponentsInChildren<ArenaTile>(true))
                if (stage.collapseArea.Contains(tile.transform.position) && Mathf.Abs(tile.transform.position.x + 1) < .2f)
                    remove.Add(tile);
            foreach (var tile in remove) Undo.DestroyObjectImmediate(tile.gameObject);
            var checkpoint = new GameObject("Jump landing checkpoint").transform;
            checkpoint.SetParent(stage.lesson.transform, false);
            checkpoint.position = new Vector3(3, .05f, -3);
            stage.lesson.landingCheckpoint = checkpoint;
            stage.lesson.landingArea = new Bounds(new Vector3(3, 0, 0), new Vector3(6, 5, 16));
            stage.checkpointFloorArea = new Bounds(Vector3.down * 100, Vector3.zero);
            LearningVisualAuthoring.Signal(stage.lesson, LessonSignalKind.Target, checkpoint.position + Vector3.up * .06f, 1);
        }

        public static void PrepareProps(LevelStage stage, int index)
        {
            var keep = new List<DestructibleProp>();
            foreach (var prop in stage.props)
            {
                bool retained = index == 6 || (index == 5 && prop.actor.actorId.Contains("ruin") && keep.Count < 2);
                if (retained) keep.Add(prop);
                else Undo.DestroyObjectImmediate(prop.actor.gameObject);
            }
            stage.props = keep.ToArray();
            if (index != 5) return;
            for (int i = 0; i < keep.Count; i++)
            {
                var root = keep[i].actor.transform;
                Vector3 position = stage.collapseArea.center + new Vector3(i == 0 ? -3 : 3, .35f, -2);
                var tile = FindTile(stage.progression.arena, position);
                root.SetParent(tile ? tile.transform : stage.transform, true);
                root.position = position;
                PrefabUtility.RecordPrefabInstancePropertyModifications(root);
            }
        }

        public static ArenaTile FindTile(CollapsingArena arena, Vector3 position)
        {
            ArenaTile closest = null;
            float distance = 2;
            foreach (var tile in arena.tileRoot.GetComponentsInChildren<ArenaTile>(true))
            {
                float candidate = Vector3.ProjectOnPlane(tile.transform.position - position, Vector3.up).sqrMagnitude;
                if (candidate < distance) { closest = tile; distance = candidate; }
            }
            return closest;
        }
    }
}
