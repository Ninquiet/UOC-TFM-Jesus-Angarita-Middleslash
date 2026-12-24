using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class SheathingLessonAuthoring
    {
        public static void Configure(StageProgression level)
        {
            if (Application.isPlaying) throw new System.InvalidOperationException("Edit Mode required.");
            var stage = level.stages[0];
            var lesson = stage.lesson;
            if (lesson.sheathingTrial) throw new System.InvalidOperationException("Sheathing trial already authored.");
            foreach (var cue in Object.FindObjectsByType<LessonSignal>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (cue.lesson == lesson) Undo.DestroyObjectImmediate(cue.gameObject);
            var ghost = lesson.GetComponentInChildren<JumpDemonstration>(true);
            if (ghost) Undo.DestroyObjectImmediate(ghost.gameObject);
            foreach (var enemy in stage.enemies) Undo.DestroyObjectImmediate(enemy.gameObject);
            lesson.kind = StageLessonKind.SheatheAndRun;
            stage.checkpoint.position = new Vector3(-6, .05f, -3);
            var beacon = stage.transform.Find("Checkpoint beacon");
            if (beacon) beacon.position = stage.checkpoint.position + Vector3.up * .025f;
            if (!lesson.landingCheckpoint)
            {
                lesson.landingCheckpoint = new GameObject("Run landing checkpoint").transform;
                lesson.landingCheckpoint.SetParent(lesson.transform, false);
            }
            lesson.landingCheckpoint.name = "Run landing checkpoint";
            lesson.landingCheckpoint.position = new Vector3(9, .05f, -3);
            lesson.landingArea = new Bounds(new Vector3(10, 0, -2), new Vector3(4, 5, 4));
            var trial = lesson.gameObject.AddComponent<SheathingTrial>();
            var crossing = lesson.gameObject.AddComponent<FragileTileRun>();
            crossing.lesson = lesson;
            crossing.entryArea = new Bounds(new Vector3(4, 0, -2), new Vector3(8, 5, 4));
            crossing.finishArea = lesson.landingArea;
            crossing.tiles = BuildRun(level.arena, stage);
            trial.crossing = crossing;
            trial.enemy = CreateEnemy(stage);
            lesson.sheathingTrial = trial;
            CreateWarnings(crossing);
            foreach (var point in new[] { new Vector3(-6, .08f, -3), new Vector3(-1, .08f, -2), new Vector3(9, .08f, -3) })
                LearningVisualAuthoring.Signal(lesson, LessonSignalKind.Direction, point, .7f, Vector3.right);
            LearningVisualAuthoring.Signal(lesson, LessonSignalKind.Target, lesson.landingCheckpoint.position + Vector3.up * .06f, .8f);
            var controller = level.player.GetComponent<CharacterController>();
            controller.enabled = false;
            level.player.transform.position = stage.checkpoint.position;
            level.player.transform.rotation = Quaternion.Euler(0, 90, 0);
            controller.enabled = true;
            UnityEngine.Object.FindFirstObjectByType<SessionShortcuts>(FindObjectsInactive.Include).enemies = level.stages.SelectMany(item => item.enemies).ToArray();
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
        }

        static DamageableActor CreateEnemy(LevelStage stage)
        {
            var parent = stage.transform.Find("Actors");
            if (!parent) { parent = new GameObject("Actors").transform; parent.SetParent(stage.transform, false); }
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prototype/Prefabs/Enemies/Resistant.prefab");
            var enemy = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            enemy.name = "Practice opponent";
            enemy.transform.position = new Vector3(-4, .05f, -3);
            enemy.transform.rotation = Quaternion.Euler(0, 270, 0);
            var actor = enemy.GetComponent<DamageableActor>();
            actor.actorId = "sheathing-practice";
            actor.maxHealth = 80;
            stage.enemies = new[] { actor };
            enemy.GetComponent<EnemySceneBindings>().Configure(stage);
            var brain = enemy.GetComponent<EnemyTaskBrain>();
            brain.activationRange = brain.jumpDistance = brain.patrolRadius = 0;
            foreach (var component in enemy.GetComponentsInChildren<MonoBehaviour>(true))
                PrefabUtility.RecordPrefabInstancePropertyModifications(component);
            PrefabUtility.RecordPrefabInstancePropertyModifications(enemy.transform);
            return actor;
        }

        static ArenaTile[] BuildRun(CollapsingArena arena, LevelStage stage)
        {
            var room = arena.tileRoot.GetComponentsInChildren<ArenaTile>(true).Where(tile => stage.collapseArea.Contains(tile.transform.position)).ToArray();
            foreach (var tile in room)
                if (tile.transform.position.x >= -1 && Mathf.Abs(tile.transform.position.z + 3) > .2f && Mathf.Abs(tile.transform.position.z + 1) > .2f)
                    Undo.DestroyObjectImmediate(tile.gameObject);
            Tile(arena, -1, -3, true);
            Tile(arena, -1, -1, true);
            var run = new List<ArenaTile>();
            for (int x = 1; x <= 7; x += 2)
                foreach (int z in new[] { -3, -1 }) run.Add(Tile(arena, x, z, true));
            foreach (int x in new[] { 9, 11 })
                foreach (int z in new[] { -3, -1 }) Tile(arena, x, z, true);
            return run.ToArray();
        }

        static ArenaTile Tile(CollapsingArena arena, int x, int z, bool permanent)
        {
            Vector3 position = new Vector3(x, -.3f, z);
            var tile = LearningLevelGeometry.FindTile(arena, position);
            if (!tile || Vector3.ProjectOnPlane(tile.transform.position - position, Vector3.up).sqrMagnitude > .1f)
            {
                var prefab = ArenaTilePalette.PickBase(arena);
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, arena.tileRoot);
                instance.transform.position = position;
                tile = instance.GetComponent<ArenaTile>();
                PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
            }
            tile.permanent = permanent;
            PrefabUtility.RecordPrefabInstancePropertyModifications(tile);
            return tile;
        }

        static void CreateWarnings(FragileTileRun crossing)
        {
            var visuals = crossing.gameObject.AddComponent<FragileRunVisual>();
            visuals.crossing = crossing;
            visuals.rows = new LineRenderer[crossing.RowCount];
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Prefabs/Learning/LessonStroke.mat");
            for (int row = 0; row < crossing.RowCount; row++)
            {
                var tile = crossing.tiles[row * crossing.tilesPerRow];
                var root = new GameObject("Fragile floor warning");
                root.transform.SetParent(tile.transform, false);
                var line = root.AddComponent<LineRenderer>();
                line.sharedMaterial = material;
                line.useWorldSpace = false;
                line.loop = true;
                line.widthMultiplier = .045f;
                line.positionCount = 4;
                Vector3 center = new Vector3(tile.transform.position.x, .09f, -2);
                Vector3[] corners = { new(-.9f, 0, -1.9f), new(.9f, 0, -1.9f), new(.9f, 0, 1.9f), new(-.9f, 0, 1.9f) };
                for (int i = 0; i < corners.Length; i++) line.SetPosition(i, tile.transform.InverseTransformPoint(center + corners[i]));
                line.startColor = line.endColor = visuals.warningColor;
                visuals.rows[row] = line;
            }
        }
    }
}
