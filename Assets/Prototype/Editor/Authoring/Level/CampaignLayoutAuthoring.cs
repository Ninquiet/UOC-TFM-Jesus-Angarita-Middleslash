using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class CampaignLayoutAuthoring
    {
        static Material floorMaterial;
        static Material gold;
        static Material gateMaterial;

        public static void Create()
        {
            var arena = Object.FindFirstObjectByType<CollapsingArena>();
            var player = Object.FindFirstObjectByType<CharacterActionStateMachine>();
            var session = UnityEngine.Object.FindFirstObjectByType<SessionShortcuts>(FindObjectsInactive.Include);
            var sources = session.enemies.Where(e => e).ToArray();
            var resistant = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabAuthoring.Folder + "ResistantKey.prefab");
            var runner = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyPrefabAuthoring.Folder + "StoneRunnerKey.prefab");
            if (!resistant || !runner)
                throw new System.InvalidOperationException("Campaign enemy prefabs must exist before authoring a level.");
            floorMaterial = arena.originalFloor.GetComponent<Renderer>().sharedMaterial;
            gold = MaterialAsset("StageKey", new Color(1, .68f, .08f));
            gateMaterial = MaterialAsset("StageGate", new Color(.18f, .26f, .33f));
            MaterialAsset("FallFragments", new Color(.65f, .3f, .85f), true);
            if (Object.FindFirstObjectByType<StageProgression>())
                throw new System.InvalidOperationException("The campaign is already authored.");
            var root = Group("Seven Islands", GameObject.Find("Environment").transform);
            var level = arena.gameObject.AddComponent<StageProgression>();
            var transition = arena.gameObject.AddComponent<CheckpointTransition>();
            level.player = player;
            level.arena = arena;
            level.transition = transition;
            level.focus = session.focus;
            transition.view = Camera.main;
            transition.follow = Camera.main.GetComponent<IsometricCamera>();
            session.progression = level;
            if (arena.tileRoot) arena.tileRoot.gameObject.SetActive(false);
            arena.originalFloor.enabled = false;
            arena.originalFloor.GetComponent<Renderer>().enabled = false;
            arena.floorDecorations = null;
            var reference = Cube("Campaign grid reference", root, new Vector3(80, -.3f, 54),
                new Vector3(176, .6f, 124), floorMaterial);
            arena.originalFloor = reference.GetComponent<Collider>();
            arena.originalFloor.enabled = false;
            reference.GetComponent<Renderer>().enabled = false;
            arena.defaultTilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prototype/Prefabs/Level/ArenaTile.prefab");
            arena.bridgeTilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prototype/Prefabs/Level/BridgeTile.prefab");
            arena.tileSize = 2;
            arena.startDelay = 5;
            arena.collapseInterval = 1.8f;
            arena.tileRoot = Group("Painted tiles", root);
            arena.ConfigureGrid();
            level.stages = new LevelStage[7];
            var allEnemies = new System.Collections.Generic.List<DamageableActor>();
            for (int i = 0; i < 7; i++)
            {
                var stageRoot = Group($"Stage {i + 1:00}", root);
                Vector3 center = new Vector3(i * 24, 0, i * 16);
                var stage = stageRoot.gameObject.AddComponent<LevelStage>();
                stage.progression = level;
                level.stages[i] = stage;
                stage.collapseArea = new Bounds(center + Vector3.down * .3f, new Vector3(16, 5, 16));
                stage.exitArea = new Bounds(center + new Vector3(14, 0, 2), new Vector3(4, 5, 4));
                for (int z = 0; z < 8; z++)
                    for (int x = 0; x < 8; x++) Tile(arena, i * 12 + x, i * 8 + z, false);
                for (int x = 8; x < 17; x++)
                    for (int z = 4; z < 6; z++) Tile(arena, i * 12 + x, i * 8 + z, true);
                for (int z = 6; z < 8; z++)
                    for (int x = 15; x < 17; x++) Tile(arena, i * 12 + x, i * 8 + z, true);
                stage.checkpoint = Group("Checkpoint", stageRoot);
                stage.checkpoint.position = i == 0 ? new Vector3(-4, .05f, -3) : center + new Vector3(0, .05f, -10);
                stage.checkpointArea = new Bounds(stage.checkpoint.position, new Vector3(4, 5, 3));
                Cube("Checkpoint beacon", stageRoot, stage.checkpoint.position + Vector3.up * .025f,
                    new Vector3(1.2f, .04f, 1.2f), gold).GetComponent<Collider>().enabled = false;
                var patrolFloor = Cube("Patrol limits", stageRoot, center + Vector3.down * .3f,
                    new Vector3(15, .6f, 15), floorMaterial);
                patrolFloor.GetComponent<Collider>().enabled = false;
                patrolFloor.GetComponent<Renderer>().enabled = false;
                stage.patrolFloor = patrolFloor.GetComponent<Collider>();
                stage.gate = Gate(stageRoot, center + new Vector3(10, 0, 2), i == 6 ? 3 : 2);
                int count = i == 6 ? 3 : 2;
                stage.enemies = new DamageableActor[count];
                for (int n = 0; n < count; n++)
                {
                    var source = n == 1 ? runner : resistant;
                    var clone = (GameObject)PrefabUtility.InstantiatePrefab(source, stageRoot);
                    clone.name = n == 1 ? "Stone Runner - Key" : $"Resistant {n + 1} - Key";
                    clone.transform.position = center + new Vector3(n == 0 ? -3 : 3, .05f, n == 2 ? -3 : 3);
                    clone.transform.rotation = Quaternion.identity;
                    var actor = clone.GetComponent<DamageableActor>();
                    actor.actorId = $"stage-{i + 1}-key-{n + 1}";
                    stage.enemies[n] = actor;
                    allEnemies.Add(actor);
                    var brain = clone.GetComponent<EnemyTaskBrain>();
                    if (brain) { brain.patrolFloor = patrolFloor.GetComponent<Collider>(); brain.patrolRadius = 4; }
                    var stone = clone.GetComponent<StoneRunner>();
                    if (stone) stone.arenaFloor = patrolFloor.GetComponent<Collider>();
                    var fall = clone.GetComponent<ArenaFall>();
                    fall.arena = arena;
                    fall.progression = level;
                    var key = clone.GetComponentInChildren<EnemyKey>(true);
                    key.actor = actor; key.fall = fall; key.gate = stage.gate; key.progression = level;
                    clone.SetActive(i == 0);
                    Undo.RegisterCreatedObjectUndo(clone, "Create stage enemy");
                }
            }
            foreach (var source in sources) source.gameObject.SetActive(false);
            session.enemies = allEnemies.ToArray();
            var playerFall = player.GetComponent<ArenaFall>();
            playerFall.progression = level;
            var controller = player.GetComponent<CharacterController>();
            controller.enabled = false;
            player.transform.position = level.stages[0].checkpoint.position;
            controller.enabled = true;
            CharacterFallAnimationInstaller.Configure(level);
            Undo.RegisterCreatedObjectUndo(root.gameObject, "Author seven island level");
            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        }

        static Transform Group(string name, Transform parent)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            return root;
        }
        static GameObject Cube(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name; cube.transform.SetParent(parent, false);
            cube.transform.position = position; cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;
            return cube;
        }
        static void Tile(CollapsingArena arena, int x, int z, bool permanent)
        {
            var prefab = permanent ? arena.bridgeTilePrefab : arena.defaultTilePrefab;
            if (!prefab) throw new System.InvalidOperationException("Level tile prefabs are required.");
            var tile = (GameObject)PrefabUtility.InstantiatePrefab(prefab, arena.tileRoot);
            tile.transform.position = arena.CellCenter(new Vector2Int(x, z)) + Vector3.down * .3f;
            tile.GetComponent<ArenaTile>().permanent = permanent;
            if (permanent) tile.name = $"Bridge {x} {z}";
        }
        static KeyGate Gate(Transform parent, Vector3 position, int count)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prototype/Prefabs/Level/KeyGate.prefab");
            if (!prefab) throw new System.InvalidOperationException("The key gate prefab is required.");
            var root = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            root.transform.position = position;
            var gate = root.GetComponent<KeyGate>();
            gate.requiredKeys = count;
            gate.counter.text = $"0 / {count} llaves";
            PrefabUtility.RecordPrefabInstancePropertyModifications(gate);
            PrefabUtility.RecordPrefabInstancePropertyModifications(gate.counter);
            return gate;
        }
        static Material MaterialAsset(string name, Color color, bool resource = false)
        {
            string path = "Assets/Prototype/" + (resource ? "Resources/" : "Art/Materials/") + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material) return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.color = color;
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}


