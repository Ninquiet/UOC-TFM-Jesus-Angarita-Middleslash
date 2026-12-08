using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class CalmFeedbackAuthoring
    {
        const string Folder = "Assets/Prototype/Prefabs/Feedback";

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
                var guidance = stage.lesson.GetComponentInChildren<CalmLessonGuidance>(true);
                if (!guidance)
                {
                    var holder = new GameObject("Calm guidance");
                    holder.transform.SetParent(stage.lesson.transform, false);
                    guidance = holder.AddComponent<CalmLessonGuidance>();
                }
                guidance.lesson = stage.lesson;
                guidance.calm = feedback.calm;
                guidance.player = level.player.transform;
                foreach (var signal in Object.FindObjectsByType<LessonSignal>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                    if (signal.lesson == stage.lesson && signal.kind == LessonSignalKind.Breath) guidance.circle = signal;
                guidance.figure = stage.lesson.GetComponentInChildren<EncounterClockVisual>(true).transform;
                EditorUtility.SetDirty(guidance);
            }
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
            AssetDatabase.SaveAssets();
        }

        static GameObject CreatePrefab(string path)
        {
            var material = new Material(Shader.Find("MiddleSlash/WorldSignal"));
            material.SetColor("_BaseColor", Color.white);
            material.renderQueue = 3000;
            AssetDatabase.CreateAsset(material, Folder + "/CalmWave.mat");
            var root = new GameObject("Calm waves");
            var feedback = root.AddComponent<CalmWaves>();
            feedback.waves = new CalmWave[6];
            for (int i = 0; i < feedback.waves.Length; i++)
            {
                var ring = new GameObject("Wave " + (i + 1));
                ring.transform.SetParent(root.transform, false);
                var stroke = ring.AddComponent<LineRenderer>();
                stroke.sharedMaterial = material;
                stroke.widthMultiplier = .045f;
                stroke.numCornerVertices = 3;
                stroke.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                stroke.receiveShadows = false;
                stroke.enabled = false;
                var wave = ring.AddComponent<CalmWave>();
                wave.stroke = stroke;
                feedback.waves[i] = wave;
            }
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }
    }
}
