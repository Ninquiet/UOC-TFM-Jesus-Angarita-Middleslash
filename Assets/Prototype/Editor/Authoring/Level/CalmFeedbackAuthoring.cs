using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class CalmFeedbackAuthoring
    {
        const string Folder = "Assets/Prototype/Prefabs/Feedback";
        const float AuraRadius = 2.4f;

        public static void Configure()
        {
            if (Application.isPlaying) throw new System.InvalidOperationException("Calm feedback must be authored in Edit Mode.");
            var level = Object.FindFirstObjectByType<StageProgression>();
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Prototype/Prefabs", "Feedback");
            string path = Folder + "/CalmWaves.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!prefab) prefab = CreatePrefab(path);
            var feedback = level.player.GetComponentInChildren<CalmWaves>(true);
            if (!feedback)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, level.player.transform);
                instance.name = "Calm feedback";
                feedback = instance.GetComponent<CalmWaves>();
                Undo.RegisterCreatedObjectUndo(instance, "Add Calm waves");
            }
            feedback.calm = level.player.GetComponentInChildren<Calm>(true);
            feedback.center = level.player.transform;
            feedback.actor = level.player.GetComponent<DamageableActor>();
            PrefabUtility.RecordPrefabInstancePropertyModifications(feedback);
            foreach (var stage in level.stages)
            {
                if (!stage.lesson || stage.lesson.kind != StageLessonKind.Calm) continue;
                var guidance = CalmSanctuaryAuthoring.Create(stage.lesson, feedback.calm, level.player);
                EditorUtility.SetDirty(guidance);
            }
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
            AssetDatabase.SaveAssets();
        }

        static GameObject CreatePrefab(string path)
        {
            var root = new GameObject("Calm waves");
            BuildAura(root.AddComponent<CalmWaves>());
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        public static void BuildAura(CalmWaves feedback)
        {
            feedback.aura = Layer(feedback.transform, "Aura", "CalmAura");
            feedback.aura.transform.localRotation = Quaternion.Euler(90, 0, 0);
            feedback.aura.transform.localScale = Vector3.one * AuraRadius * 2 * feedback.aura.sharedMaterial.GetFloat("_Extent");
            feedback.motes = Layer(feedback.transform, "Motes", "CalmMotes");
            feedback.motes.gameObject.AddComponent<CalmMotes>();
        }

        static Renderer Layer(Transform parent, string name, string shader)
        {
            var layer = GameObject.CreatePrimitive(PrimitiveType.Quad);
            layer.name = name;
            Object.DestroyImmediate(layer.GetComponent<Collider>());
            layer.transform.SetParent(parent, false);
            layer.AddComponent<OutlineExempt>();
            var renderer = layer.GetComponent<Renderer>();
            renderer.sharedMaterial = Material(shader);
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.enabled = false;
            return renderer;
        }

        static Material Material(string name)
        {
            string path = Folder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material) return material;
            material = new Material(Shader.Find("MiddleSlash/" + name));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
