using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class LearningCampaignAuthoring
    {
        public static void Configure()
        {
            var level = Object.FindFirstObjectByType<StageProgression>();
            if (!level || level.stages.Length != 7 || Application.isPlaying)
                throw new System.InvalidOperationException("The seven-stage campaign must be open in Edit Mode.");
            if (level.stages.Any(stage => stage.lesson))
                throw new System.InvalidOperationException("Learning stages are already configured.");
            LearningVisualAuthoring.PrepareAssets(level.player);
            for (int i = 0; i < level.stages.Length; i++) ConfigureStage(level, i);
            var prompts = new GameObject("Learning controls").AddComponent<LessonControlPrompt>();
            prompts.transform.SetParent(level.transform, false);
            prompts.progression = level;
            Object.FindFirstObjectByType<ScreenOverlayStack>().lessonControls = prompts;
            SheathingLessonAuthoring.Configure(level);
            UnityEngine.Object.FindFirstObjectByType<SessionShortcuts>(FindObjectsInactive.Include).enemies = level.stages.SelectMany(stage => stage.enemies).ToArray();
            CalmFeedbackAuthoring.Configure();
            CorridorRevisionAuthoring.Configure(level);
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
            AssetDatabase.SaveAssets();
        }

        static void ConfigureStage(StageProgression level, int index)
        {
            var stage = level.stages[index];
            var root = new GameObject("Learning").transform;
            root.SetParent(stage.transform, false);
            var lesson = root.gameObject.AddComponent<StageLesson>();
            lesson.stage = stage;
            lesson.kind = (StageLessonKind)index;
            lesson.practiceArea = stage.collapseArea;
            lesson.pauseCollapseUntilComplete = index < 3 || index == 4;
            lesson.suppressChaos = index < 3;
            lesson.initialChaos = 0;
            stage.lesson = lesson;
            stage.gate.counter.gameObject.SetActive(false);
            PrefabUtility.RecordPrefabInstancePropertyModifications(stage.gate.counter.gameObject);
            var types = index switch
            {
                0 or 4 => new string[0],
                1 or 2 => new[] { "ResistantKey" },
                3 => new[] { "ResistantKey", "ResistantKey" },
                5 => new[] { "StoneRunnerKey" },
                _ => new[] { "ResistantKey", "StoneRunnerKey", "ResistantKey" }
            };
            ReplaceEnemies(stage, types, index);
            stage.gate.requiredKeys = types.Length;
            stage.gate.keyPillars.Configure(types.Length);
            PrefabUtility.RecordPrefabInstancePropertyModifications(stage.gate);
            PrefabUtility.RecordPrefabInstancePropertyModifications(stage.gate.keyPillars);
            LearningLevelGeometry.PrepareProps(stage, index);
            LearningVisualAuthoring.CreateSignals(lesson);
            if (index == 4) LearningVisualAuthoring.CreateClock(lesson);
            if (index == 6)
            {
                var waves = root.gameObject.AddComponent<StageEncounterWaves>();
                waves.lesson = lesson;
                waves.opening = new[] { stage.enemies[0] };
                waves.reinforcement = new[] { stage.enemies[1], stage.enemies[2] };
                lesson.waves = waves;
            }
        }

        static void ReplaceEnemies(LevelStage stage, string[] types, int index)
        {
            foreach (var previous in stage.enemies) Undo.DestroyObjectImmediate(previous.gameObject);
            var actors = new GameObject("Actors").transform;
            actors.SetParent(stage.transform, false);
            stage.enemies = new DamageableActor[types.Length];
            for (int i = 0; i < types.Length; i++)
            {
                string path = "Assets/Prototype/Prefabs/Enemies/" + types[i] + ".prefab";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, actors);
                instance.name = types[i] + " " + (i + 1);
                Vector3 offset = types.Length == 1 ? new Vector3(0, .35f, 2) :
                    new Vector3(i == 0 ? -3 : 4, .35f, i == 2 ? -1 : 3);
                instance.transform.position = stage.collapseArea.center + offset;
                instance.transform.rotation = Quaternion.Euler(0, 180, 0);
                var actor = instance.GetComponent<DamageableActor>();
                actor.actorId = $"stage-{index + 1}-key-{i + 1}";
                actor.maxHealth = index == 1 ? 80 : index == 2 ? 300 : types[i] == "StoneRunnerKey" ? 150 : 600;
                stage.enemies[i] = actor;
                instance.GetComponent<EnemySceneBindings>().Configure(stage);
                var brain = instance.GetComponent<EnemyTaskBrain>();
                if (brain)
                {
                    brain.patrolRadius = index <= 2 ? 0 : 3;
                    brain.activationRange = index == 1 ? 0 : index == 3 ? 5 : 9;
                    if (index == 1) brain.jumpDistance = 0;
                    if (index == 2)
                    {
                        brain.punchesPerBurst = 2;
                        brain.windupDuration = .8f;
                        brain.exhaustedDuration = 5.5f;
                        brain.recoveryDuration = .8f;
                    }
                }
                var drop = instance.GetComponentInChildren<EnemyWeaknessIndicator>(true);
                if (drop && index == 2)
                {
                    drop.drop.localScale *= 1.4f;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(drop.drop);
                }
                foreach (var component in instance.GetComponentsInChildren<MonoBehaviour>(true))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(component);
                PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
                instance.SetActive(true);
                PrefabUtility.RecordPrefabInstancePropertyModifications(instance);
                Undo.RegisterCreatedObjectUndo(instance, "Configure learning encounter");
            }
        }
    }
}
