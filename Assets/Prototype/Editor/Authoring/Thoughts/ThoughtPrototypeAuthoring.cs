using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Aberracion.Thoughts;

namespace Aberracion.Editor
{
    public static class ThoughtPrototypeAuthoring
    {
        public const string ScenePath = "Assets/Scenes/ThoughtsPrototype.unity";
        public static void Create()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/PrototypePEC2.unity");
            EditorSceneManager.SaveScene(scene, ScenePath);
            var level = Object.FindFirstObjectByType<StageProgression>();
            var player = level.player.GetComponent<PrototypePlayer>();
            var oldArena = level.arena;
            var palette = new[] { oldArena.defaultTilePrefab, oldArena.mossTilePrefab, oldArena.vegetationTilePrefab };
            Object.DestroyImmediate(GameObject.Find("Environment"));
            if (oldArena) Object.DestroyImmediate(oldArena);
            var legacyEnemies = GameObject.Find("Actors/Enemies");
            if (legacyEnemies) foreach (Transform enemy in legacyEnemies.transform.Cast<Transform>().ToArray()) Object.DestroyImmediate(enemy.gameObject);
            var stage = ThoughtPrototypeWorld.Create(level, level.player, palette);
            player.transform.SetPositionAndRotation(stage.checkpoint.position, Quaternion.identity);
            player.viewCamera.orthographicSize = 7.8f;
            var shortcuts = UnityEngine.Object.FindFirstObjectByType<SessionShortcuts>(FindObjectsInactive.Include);
            shortcuts.enabled = false;
            shortcuts.arena = level.arena;
            var focus = player.GetComponentInChildren<FocusState>(true);
            foreach (var link in player.GetComponentsInChildren<FocusAttackLink>(true))
            {
                link.applyDamageBonus = false;
                link.enabled = true;
            }
            foreach (var facing in player.GetComponentsInChildren<FocusFacing>(true)) facing.enabled = false;
            focus.enabled = true;
            focus.allowHyperfocus = false;
            foreach (var tempo in player.GetComponentsInChildren<FocusAttackTempo>(true)) tempo.enabled = false;
            level.chaos.focus = null;
            foreach (var hud in Object.FindObjectsByType<PrototypeHud>(FindObjectsSortMode.None)) hud.enabled = false;
            foreach (var controls in Object.FindObjectsByType<LessonControlPrompt>(FindObjectsSortMode.None)) controls.enabled = false;
            foreach (var corridor in Object.FindObjectsByType<FocusCorridor>(FindObjectsSortMode.None)) corridor.enabled = false;
            var movement = player.transform.Find("Movement");
            var dodgeObject = new GameObject("Dodge");
            dodgeObject.transform.SetParent(movement, false);
            var dodge = dodgeObject.AddComponent<CharacterDodge>();
            dodge.actions = level.player;
            dodge.motor = player.GetComponent<CharacterMotor>();
            var pose = dodgeObject.AddComponent<CharacterDodgeVisual>();
            pose.actions = level.player;
            pose.visual = player.transform.Find("MiddleSlash Visual");
            var settings = ThoughtPrototypeAssets.Settings();
            var definitions = new[] {
                ThoughtPrototypeAssets.Action(ThoughtActionKind.Attack, ThoughtCategory.Combat, "Atacar", new Color(1, .27f, .28f)),
                ThoughtPrototypeAssets.Action(ThoughtActionKind.Dodge, ThoughtCategory.Combat, "Esquivar", new Color(1, .27f, .28f))
            };
            var bindings = ThoughtPrototypeAssets.Systems(settings, definitions);
            bindings.transform.SetParent(GameObject.Find("Systems").transform, false);
            bindings.player = player;
            bindings.progression = level;
            bindings.Configure();
            var enemyRoot = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Prototype/Prefabs/Enemies/ResistantKey.prefab"), stage.transform);
            enemyRoot.name = "Practice Resistant";
            enemyRoot.transform.position = new Vector3(0, .05f, 3);
            var actor = enemyRoot.GetComponent<DamageableActor>();
            actor.maxHealth = 200;
            actor.actorId = "thought-practice";
            stage.enemies = new[] { actor };
            shortcuts.enemies = stage.enemies;
            enemyRoot.GetComponent<EnemySceneBindings>().Configure(stage);
            enemyRoot.GetComponentInChildren<EnemyGroundAwareness>(true).arena = level.arena;
            var threat = enemyRoot.AddComponent<EnemyThoughtStimulus>();
            threat.actor = actor;
            threat.observer = bindings.session;
            threat.view = player.viewCamera;
            threat.emitters = new[] {
                ThoughtPrototypeAssets.Emitter(enemyRoot, bindings.session, definitions[0], 3),
                ThoughtPrototypeAssets.Emitter(enemyRoot, bindings.session, definitions[1], 5)
            };
            var reward = enemyRoot.AddComponent<ThoughtEnergyReward>();
            reward.session = bindings.session;
            reward.actor = actor;
            reward.fall = enemyRoot.GetComponent<ArenaFall>();
            var observeEnemy = enemyRoot.AddComponent<ThoughtInspectable>();
            observeEnemy.session = bindings.session;
            observeEnemy.label = "Lee su preparación y espera su descanso";
            observeEnemy.energyReward = 0;
            observeEnemy.indicator = ThoughtPrototypeProps.Marker(enemyRoot.transform);
            observeEnemy.inspiration = threat.emitters[0];
            ThoughtPrototypeProps.Create(stage.transform, bindings.session, definitions[1], definitions[1], player.transform);
            var gateReward = stage.gate.gameObject.AddComponent<ThoughtGateReward>();
            gateReward.session = bindings.session;
            gateReward.gate = stage.gate;
            gateReward.crossing = new Bounds(new Vector3(9, 1, 6), new Vector3(3, 5, 5));
            var cycle = stage.gameObject.AddComponent<ThoughtEncounterCycle>();
            cycle.enemy = actor;
            cycle.gate = stage.gate;
            cycle.session = bindings.session;
            foreach (var component in enemyRoot.GetComponentsInChildren<MonoBehaviour>(true))
                PrefabUtility.RecordPrefabInstancePropertyModifications(component);
            PrefabUtility.RecordPrefabInstancePropertyModifications(enemyRoot.transform);
            foreach (var component in bindings.GetComponentsInChildren<MonoBehaviour>(true))
                PrefabUtility.RecordPrefabInstancePropertyModifications(component);
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene);
        }
    }
}
