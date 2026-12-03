using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class LevelPrefabAuthoring
    {
        public static void ConvertCampaign()
        {
            var level = Object.FindFirstObjectByType<StageProgression>();
            var arena = level.arena;
            const string folder = "Assets/Prototype/Prefabs/Level";
            if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets/Prototype/Prefabs", "Level");
            var tiles = arena.tileRoot.GetComponentsInChildren<ArenaTile>();
            var template = Object.Instantiate(tiles.First(t => !t.permanent).gameObject);
            template.name = "ArenaTile";
            template.transform.position = new Vector3(0, -.3f, 0);
            arena.defaultTilePrefab = PrefabUtility.SaveAsPrefabAsset(template, folder + "/ArenaTile.prefab");
            Object.DestroyImmediate(template);
            var bridge = (GameObject)PrefabUtility.InstantiatePrefab(arena.defaultTilePrefab);
            bridge.name = "BridgeTile";
            bridge.GetComponent<ArenaTile>().permanent = true;
            arena.bridgeTilePrefab = PrefabUtility.SaveAsPrefabAsset(bridge, folder + "/BridgeTile.prefab");
            Object.DestroyImmediate(bridge);
            arena.tilePalette = new[] { arena.bridgeTilePrefab };
            foreach (var tile in tiles)
            {
                var prefab = tile.permanent ? arena.bridgeTilePrefab : arena.defaultTilePrefab;
                var placed = (GameObject)PrefabUtility.InstantiatePrefab(prefab, arena.tileRoot);
                placed.name = tile.name;
                placed.transform.SetPositionAndRotation(tile.transform.position, tile.transform.rotation);
                placed.transform.localScale = tile.transform.localScale;
                Undo.RegisterCreatedObjectUndo(placed, "Use shared tile prefab");
                Undo.DestroyObjectImmediate(tile.gameObject);
            }
            var gateTemplate = Object.Instantiate(level.stages[0].gate.gameObject);
            gateTemplate.name = "KeyGate";
            gateTemplate.transform.position = Vector3.zero;
            var gatePrefab = PrefabUtility.SaveAsPrefabAsset(gateTemplate, folder + "/KeyGate.prefab");
            Object.DestroyImmediate(gateTemplate);
            foreach (var stage in level.stages)
            {
                var old = stage.gate;
                var placed = (GameObject)PrefabUtility.InstantiatePrefab(gatePrefab, stage.transform);
                placed.transform.SetPositionAndRotation(old.transform.position, old.transform.rotation);
                stage.gate = placed.GetComponent<KeyGate>();
                stage.gate.requiredKeys = old.requiredKeys;
                stage.gate.counter.text = $"0 / {old.requiredKeys} llaves";
                PrefabUtility.RecordPrefabInstancePropertyModifications(stage.gate);
                PrefabUtility.RecordPrefabInstancePropertyModifications(stage.gate.counter);
                Undo.RegisterCreatedObjectUndo(placed, "Use shared gate prefab");
                Undo.DestroyObjectImmediate(old.gameObject);
                EditorUtility.SetDirty(stage);
            }
            EditorUtility.SetDirty(arena);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
        }
    }
}
