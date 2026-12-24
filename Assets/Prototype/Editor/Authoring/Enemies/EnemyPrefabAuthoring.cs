using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class EnemyPrefabAuthoring
    {
        public const string Folder = "Assets/Prototype/Prefabs/Enemies/";

        public static void ConvertCampaign()
        {
            var level = Object.FindFirstObjectByType<StageProgression>();
            var enemies = level.stages.SelectMany(stage => stage.enemies).ToArray();
            if (!AssetDatabase.IsValidFolder("Assets/Prototype/Prefabs"))
                AssetDatabase.CreateFolder("Assets/Prototype", "Prefabs");
            if (!AssetDatabase.IsValidFolder(Folder.TrimEnd('/')))
                AssetDatabase.CreateFolder("Assets/Prototype/Prefabs", "Enemies");
            CreateFamily(enemies.First(e => e.GetComponent<EnemyTaskBrain>() && e.GetComponentInChildren<EnemyKey>(true)), "Resistant", 600);
            CreateFamily(enemies.First(e => e.GetComponent<StoneRunner>() && e.GetComponentInChildren<EnemyKey>(true)), "StoneRunner", 90);
            foreach (var stage in level.stages)
            {
                stage.progression = level;
                stage.patrolFloor = stage.enemies.First(e => e.GetComponent<EnemyTaskBrain>())
                    .GetComponent<EnemyTaskBrain>().patrolFloor;
                var replacements = new DamageableActor[stage.enemies.Length];
                for (int i = 0; i < stage.enemies.Length; i++)
                {
                    var old = stage.enemies[i];
                    string kind = old.GetComponent<StoneRunner>() ? "StoneRunner" : "Resistant";
                    string suffix = old.GetComponentInChildren<EnemyKey>(true) ? "Key" : "";
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + kind + suffix + ".prefab");
                    var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, stage.transform);
                    instance.name = old.name;
                    instance.transform.SetPositionAndRotation(old.transform.position, old.transform.rotation);
                    instance.transform.localScale = old.transform.localScale;
                    instance.SetActive(old.gameObject.activeSelf);
                    var actor = instance.GetComponent<DamageableActor>();
                    actor.actorId = old.actorId;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);
                    replacements[i] = actor;
                    Undo.RegisterCreatedObjectUndo(instance, "Use shared enemy prefab");
                    Undo.DestroyObjectImmediate(old.gameObject);
                }
                stage.enemies = replacements;
                EditorUtility.SetDirty(stage);
            }
            var shortcuts = UnityEngine.Object.FindFirstObjectByType<SessionShortcuts>(FindObjectsInactive.Include);
            shortcuts.enemies = level.stages.SelectMany(stage => stage.enemies).ToArray();
            EditorUtility.SetDirty(shortcuts);
            var legacy = Object.FindObjectsByType<DamageableActor>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(e => e.team == CombatTeam.Enemy && !e.GetComponentInParent<LevelStage>()).ToArray();
            foreach (var enemy in legacy) Undo.DestroyObjectImmediate(enemy.gameObject);
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
            AssetDatabase.SaveAssets();
        }

        static void CreateFamily(DamageableActor source, string name, float health)
        {
            var template = Object.Instantiate(source.gameObject);
            template.name = name;
            template.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var originalKey = template.GetComponentInChildren<EnemyKey>(true);
            Object.DestroyImmediate(originalKey.marker.gameObject);
            Object.DestroyImmediate(originalKey);
            if (!template.GetComponent<EnemySceneBindings>()) template.AddComponent<EnemySceneBindings>();
            var actor = template.GetComponent<DamageableActor>();
            actor.maxHealth = health;
            actor.actorId = name;
            ClearSceneReferences(template);
            template.SetActive(true);
            string basePath = Folder + name + ".prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(template, basePath);
            Object.DestroyImmediate(template);
            var variant = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            variant.name = name + "Key";
            var combat = variant.transform.Find("Combat");
            var key = (combat ? combat.gameObject : variant).AddComponent<EnemyKey>();
            key.actor = variant.GetComponent<DamageableActor>();
            key.fall = variant.GetComponent<ArenaFall>();
            key.marker = Object.Instantiate(source.GetComponentInChildren<EnemyKey>(true).marker, variant.transform);
            key.marker.name = "Carried key";
            PrefabUtility.SaveAsPrefabAsset(variant, Folder + name + "Key.prefab");
            Object.DestroyImmediate(variant);
        }

        static void ClearSceneReferences(GameObject root)
        {
            foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                var serialized = new SerializedObject(component);
                var property = serialized.GetIterator();
                while (property.NextVisible(true))
                {
                    if (property.propertyType != SerializedPropertyType.ObjectReference)
                        continue;
                    Object reference = property.objectReferenceValue;
                    if (!reference || EditorUtility.IsPersistent(reference)) continue;
                    var transform = reference is Component c ? c.transform : (reference as GameObject)?.transform;
                    if (transform && !transform.IsChildOf(root.transform))
                        property.objectReferenceValue = null;
                }
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}

