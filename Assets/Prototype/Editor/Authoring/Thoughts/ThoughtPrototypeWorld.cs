using UnityEditor;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class ThoughtPrototypeWorld
    {
        public static LevelStage Create(StageProgression level, CharacterActionStateMachine player, GameObject[] palette)
        {
            var environment = new GameObject("Environment");
            var ground = Cube("Arena footprint", environment.transform, new Vector3(0, -.3f, 1), new Vector3(24, .6f, 20));
            var arena = environment.AddComponent<CollapsingArena>();
            arena.player = player;
            arena.originalFloor = ground.GetComponent<Collider>();
            ground.GetComponent<Renderer>().enabled = false;
            arena.originalFloor.enabled = false;
            arena.tileRoot = new GameObject("Authored tiles").transform;
            arena.tileRoot.SetParent(environment.transform, false);
            arena.defaultTilePrefab = palette[0];
            arena.mossTilePrefab = palette[1];
            arena.vegetationTilePrefab = palette[2];
            for (int z = 0; z < 10; z++)
                for (int x = 0; x < 12; x++)
                {
                    int index = (x * 7 + z * 3) % 10;
                    var prefab = index < 5 ? palette[0] : index < 8 ? palette[1] : palette[2];
                    var tile = (GameObject)PrefabUtility.InstantiatePrefab(prefab, arena.tileRoot);
                    tile.name = "Tile " + x + " " + z;
                    tile.transform.position = new Vector3(-11 + x * 2, -.3f, -8 + z * 2);
                    tile.GetComponent<ArenaTile>().permanent = true;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(tile.transform);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(tile.GetComponent<ArenaTile>());
                }
            var walls = new GameObject("Arena boundaries").transform;
            walls.SetParent(environment.transform, false);
            Cube("South wall", walls, new Vector3(0, .7f, -9.5f), new Vector3(25, 2, 1));
            Cube("North wall", walls, new Vector3(0, .7f, 11.5f), new Vector3(25, 2, 1));
            Cube("West wall", walls, new Vector3(-12.5f, .7f, 1), new Vector3(1, 2, 20));
            Cube("East wall", walls, new Vector3(12.5f, .7f, 1), new Vector3(1, 2, 20));
            var stage = new GameObject("Thought practice arena").AddComponent<LevelStage>();
            stage.transform.SetParent(environment.transform, false);
            stage.progression = level;
            stage.collapseArea = new Bounds(new Vector3(0, -.3f, 1), new Vector3(24, 5, 20));
            stage.checkpoint = new GameObject("Checkpoint").transform;
            stage.checkpoint.SetParent(stage.transform, false);
            stage.checkpoint.position = new Vector3(0, .05f, -6);
            stage.checkpointArea = new Bounds(stage.checkpoint.position, new Vector3(4, 5, 4));
            stage.checkpointFloorArea = new Bounds(new Vector3(1000, 0, 0), Vector3.zero);
            stage.exitArea = new Bounds(new Vector3(1000, 0, 0), Vector3.one);
            var patrol = new GameObject("Patrol area").AddComponent<BoxCollider>();
            patrol.transform.SetParent(stage.transform, false);
            patrol.center = Vector3.up;
            patrol.size = new Vector3(21, 4, 16);
            patrol.isTrigger = true;
            stage.patrolFloor = patrol;
            var gate = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Prototype/Prefabs/Level/KeyGate.prefab"), stage.transform);
            gate.transform.position = new Vector3(6, 0, 6);
            stage.gate = gate.GetComponent<KeyGate>();
            stage.gate.requiredKeys = 1;
            PrefabUtility.RecordPrefabInstancePropertyModifications(stage.gate);
            PrefabUtility.RecordPrefabInstancePropertyModifications(gate.transform);
            level.stages = new[] { stage };
            level.arena = arena;
            player.GetComponent<ArenaFall>().arena = arena;
            return stage;
        }
        static GameObject Cube(string name, Transform parent, Vector3 position, Vector3 scale)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent, false);
            cube.transform.position = position;
            cube.transform.localScale = scale;
            string path = ThoughtPrototypeAssets.Folder + "ArenaStone.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.SetColor("_BaseColor", new Color(.12f, .19f, .24f));
                AssetDatabase.CreateAsset(material, path);
            }
            cube.GetComponent<Renderer>().sharedMaterial = material;
            return cube;
        }
    }
}
