using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class CorridorRevisionAuthoring
    {
        public static void Configure(StageProgression level)
        {
            if (Application.isPlaying || level.stages[1].lesson.corridor)
                throw new System.InvalidOperationException("An unconverted campaign must be open in Edit Mode.");
            BlockingEnemyAuthoring.Prepare();
            ConfigureFirst(level.stages[0]);
            ConfigureSecond(level.stages[1]);
            UnityEngine.Object.FindFirstObjectByType<SessionShortcuts>(FindObjectsInactive.Include).enemies = level.stages.SelectMany(stage => stage.enemies).ToArray();
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
            AssetDatabase.SaveAssets();
        }

        static void ConfigureFirst(LevelStage stage)
        {
            var lesson = stage.lesson;
            var arena = stage.progression.arena;
            foreach (var cue in Object.FindObjectsByType<LessonSignal>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (cue.lesson == lesson) Undo.DestroyObjectImmediate(cue.gameObject);
            foreach (var old in stage.enemies) Undo.DestroyObjectImmediate(old.gameObject);
            var sphere = BlockingEnemyAuthoring.Spawn(stage, new Vector3(-1.8f, .05f, -2), "intro-blocker");
            stage.enemies = new[] { sphere };
            var trial = lesson.sheathingTrial;
            trial.enemy = sphere;
            var run = trial.crossing;
            var centers = new Vector3[6];
            for (int i = 0; i < centers.Length; i++) centers[i] = new Vector3(1 + i * 2, 0, -2);
            run.tiles = LearningRunAuthoring.Rows(arena, centers, Vector3.forward);
            run.startLine = new Vector3(0, 0, -2);
            run.direction = Vector3.right;
            run.activationDistance = 2;
            run.firstDropDelay = .9f;
            run.rowInterval = .3f;
            run.entryArea = new Bounds(new Vector3(6, 0, -2), new Vector3(12, 5, 4));
            run.finishArea = new Bounds(new Vector3(14, 0, -2), new Vector3(4, 5, 4));
            run.entryGate = BlockingEnemyAuthoring.Gate(stage, sphere, new Vector3(0, 0, -2), Vector3.right);
            foreach (int x in new[] { 13, 15 }) foreach (int z in new[] { -3, -1 }) LearningRunAuthoring.Tile(arena, new Vector3(x, 0, z));
            lesson.landingCheckpoint.position = new Vector3(13, .05f, -3);
            lesson.landingArea = run.finishArea;
            LearningRunAuthoring.Warnings(run, centers, Vector3.forward);
            LearningRunAuthoring.Exit(stage, new Vector3(16, 0, 2));
            foreach (var point in new[] { new Vector3(-6, .08f, -3), new Vector3(-1, .08f, -2), new Vector3(13, .08f, -3) })
                LearningVisualAuthoring.Signal(lesson, LessonSignalKind.Direction, point, .7f, Vector3.right);
            LearningVisualAuthoring.Signal(lesson, LessonSignalKind.Target, lesson.landingCheckpoint.position + Vector3.up * .06f, .8f);
        }

        static void ConfigureSecond(LevelStage stage)
        {
            var lesson = stage.lesson;
            var arena = stage.progression.arena;
            foreach (var cue in Object.FindObjectsByType<LessonSignal>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (cue.lesson == lesson) Undo.DestroyObjectImmediate(cue.gameObject);
            foreach (var old in stage.enemies) Undo.DestroyObjectImmediate(old.gameObject);
            foreach (var tile in arena.tileRoot.GetComponentsInChildren<ArenaTile>(true))
                if (stage.collapseArea.Contains(tile.transform.position)) Undo.DestroyObjectImmediate(tile.gameObject);
            var cells = new HashSet<Vector2Int>();
            for (int x = 19; x <= 25; x += 2) cells.Add(new Vector2Int(x, 9));
            foreach (int z in new[] { 11, 13, 17, 19, 21, 23 })
                foreach (int x in new[] { 19, 21 }) cells.Add(new Vector2Int(x, z));
            foreach (int x in new[] { 23, 27, 29, 31 })
                foreach (int z in new[] { 21, 23 }) cells.Add(new Vector2Int(x, z));
            foreach (int x in new[] { 29, 31 })
                foreach (int z in new[] { 17, 19 }) cells.Add(new Vector2Int(x, z));
            foreach (var cell in cells) LearningRunAuthoring.Tile(arena, new Vector3(cell.x, 0, cell.y));
            lesson.kind = StageLessonKind.CorridorTraversal;
            lesson.pauseCollapseUntilComplete = true;
            stage.checkpointFloorArea = new Bounds(new Vector3(23, -.3f, 5), new Vector3(8, 5, 6));
            stage.gate.requiredKeys = 0;
            stage.gate.keyPillars.Configure(0);
            PrefabUtility.RecordPrefabInstancePropertyModifications(stage.gate);
            PrefabUtility.RecordPrefabInstancePropertyModifications(stage.gate.keyPillars);
            LearningRunAuthoring.Exit(stage, new Vector3(34, 0, 18));
            var first = BlockingEnemyAuthoring.Spawn(stage, new Vector3(20, .05f, 11), "corridor-blocker-1");
            var second = BlockingEnemyAuthoring.Spawn(stage, new Vector3(22, .05f, 22), "corridor-blocker-2");
            stage.enemies = new[] { first, second };
            var gateA = BlockingEnemyAuthoring.Gate(stage, first, new Vector3(20, 0, 12), Vector3.forward);
            var gateB = BlockingEnemyAuthoring.Gate(stage, second, new Vector3(24, 0, 22), Vector3.right);
            var corridor = lesson.gameObject.AddComponent<CorridorLesson>();
            corridor.blockers = stage.enemies;
            corridor.sections = new[]
            {
                Section(lesson, "First jump passage", new[] { new Vector3(20,0,13), new Vector3(20,0,17), new Vector3(20,0,19) },
                    Vector3.right, new Vector3(20,0,12), Vector3.forward, new Bounds(new Vector3(20,0,16), new Vector3(4,5,8)),
                    new Bounds(new Vector3(20,0,21), new Vector3(4,5,2)), gateA, 2, .7f, .45f),
                Section(lesson, "Second jump passage", new[] { new Vector3(23,0,22), new Vector3(27,0,22), new Vector3(29,0,22) },
                    Vector3.forward, new Vector3(22,0,22), Vector3.right, new Bounds(new Vector3(26,0,22), new Vector3(8,5,4)),
                    new Bounds(new Vector3(31,0,22), new Vector3(2,5,4)), gateB, 2, .7f, .45f)
            };
            lesson.corridor = corridor;
            var checkpoint = new GameObject("Corridor landing checkpoint").transform;
            checkpoint.SetParent(lesson.transform, false);
            checkpoint.position = new Vector3(31, .05f, 19);
            lesson.landingCheckpoint = checkpoint;
            lesson.landingArea = new Bounds(checkpoint.position, new Vector3(2, 5, 2));
            Ghost(lesson, new Vector3(20,.05f,13), new Vector3(20,.05f,17));
            Ghost(lesson, new Vector3(23,.05f,22), new Vector3(27,.05f,22));
            foreach (var point in new[] { new Vector3(24,.08f,9), new Vector3(20,.08f,9), new Vector3(20,.08f,19), new Vector3(29,.08f,22), new Vector3(31,.08f,19) })
                LearningVisualAuthoring.Signal(lesson, LessonSignalKind.Direction, point, .6f, point.z < 20 ? Vector3.forward : Vector3.right);
        }

        static FragileTileRun Section(StageLesson lesson, string name, Vector3[] centers, Vector3 side, Vector3 start,
            Vector3 direction, Bounds area, Bounds finish, DefeatGate gate, float distance, float delay, float interval)
        {
            var root = new GameObject(name);
            root.transform.SetParent(lesson.transform, false);
            var section = root.AddComponent<FragileTileRun>();
            section.lesson = lesson;
            section.tiles = LearningRunAuthoring.Rows(lesson.stage.progression.arena, centers, side);
            section.startLine = start;
            section.direction = direction;
            section.entryArea = area;
            section.finishArea = finish;
            section.entryGate = gate;
            section.activationDistance = distance;
            section.firstDropDelay = delay;
            section.rowInterval = interval;
            LearningRunAuthoring.Warnings(section, centers, side);
            return section;
        }

        static void Ghost(StageLesson lesson, Vector3 start, Vector3 finish)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prototype/Prefabs/Learning/JumpDemonstration.prefab");
            var root = (GameObject)PrefabUtility.InstantiatePrefab(prefab, lesson.transform);
            var ghost = root.GetComponent<JumpDemonstration>();
            ghost.lesson = lesson;
            ghost.launch = start;
            ghost.landing = finish;
            ghost.triggerDistance = 1.2f;
            root.transform.position = start;
            PrefabUtility.RecordPrefabInstancePropertyModifications(ghost);
            PrefabUtility.RecordPrefabInstancePropertyModifications(root.transform);
        }
    }
}
