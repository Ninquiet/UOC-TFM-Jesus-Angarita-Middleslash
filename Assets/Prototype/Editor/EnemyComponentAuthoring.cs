using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class EnemyComponentAuthoring
    {
        public static void Organize()
        {
            const string folder = "Assets/Prototype/Prefabs/Enemies/";
            foreach (string name in new[] { "Resistant", "StoneRunner", "ResistantKey", "StoneRunnerKey" })
            {
                string path = folder + name + ".prefab";
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    Transform combat = Group(root.transform, "Combat");
                    Transform feedback = Group(root.transform, "Feedback");
                    var reaction = combat.GetComponent<EnemyHitReaction>();
                    if (!reaction) reaction = combat.gameObject.AddComponent<EnemyHitReaction>();
                    reaction.actor = root.GetComponent<DamageableActor>();
                    Move<TargetHitVisual>(root, feedback);
                    Move<FloatingDamageNumbers>(root, feedback);
                    Move<EnemyKey>(root, combat);
                    var visual = feedback.GetComponent<TargetHitVisual>();
                    if (visual) visual.pulseScale = false;
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            const string materialPath = "Assets/Prototype/Resources/DamageFlash.mat";
            if (!AssetDatabase.LoadAssetAtPath<Material>(materialPath))
            {
                var material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                material.SetColor("_BaseColor", Color.white);
                AssetDatabase.CreateAsset(material, materialPath);
            }
            var level = Object.FindFirstObjectByType<StageProgression>();
            var actions = level.player;
            var tracking = actions.GetComponentInChildren<FocusFacing>(true);
            if (!tracking)
            {
                var combat = actions.transform.Find("Combat");
                tracking = combat.gameObject.AddComponent<FocusFacing>();
            }
            tracking.actions = actions;
            tracking.focus = level.focus;
            tracking.attack = actions.GetComponentInChildren<MeleeAttack>(true);
            EditorUtility.SetDirty(tracking);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
        }
        static Transform Group(Transform root, string name)
        {
            var child = root.Find(name);
            if (child) return child;
            var group = new GameObject(name).transform;
            group.SetParent(root, false);
            return group;
        }
        static void Move<T>(GameObject root, Transform destination) where T : Component
        {
            var component = root.GetComponent<T>();
            if (!component) return;
            ComponentUtility.CopyComponent(component);
            ComponentUtility.PasteComponentAsNew(destination.gameObject);
            Object.DestroyImmediate(component);
        }
    }
}
