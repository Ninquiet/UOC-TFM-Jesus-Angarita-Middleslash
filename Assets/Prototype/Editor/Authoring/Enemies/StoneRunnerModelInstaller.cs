using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    [InitializeOnLoad]
    public static class StoneRunnerModelInstaller
    {
        const string Folder = "Assets/Prototype/Art/StoneRunner/Resources/";

        static StoneRunnerModelInstaller() => EditorApplication.delayCall += InstallOpenScene;

        public static void InstallOpenScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
                return;
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "StoneRunner.fbx");
            if (!model)
                return;
            foreach (var rig in UnityEngine.Object.FindObjectsByType<StoneRunnerRig>(FindObjectsSortMode.None))
                if (!rig.animator || rig.visualSetupVersion != 2 ||
                    rig.transform.Cast<Transform>().Count(t => t.name == "Stone Runner Visual") > 1)
                    Install(rig, model);
        }

        public static void Install(StoneRunnerRig rig, GameObject model)
        {
            var runner = rig.GetComponent<StoneRunner>();
            bool save = !rig.gameObject.scene.isDirty;
            Undo.RecordObjects(new UnityEngine.Object[] { rig, runner }, "Install Stone Runner model");
            var existingAnimator = rig.animator ? rig.animator : runner.GetComponentInChildren<Animator>(true);
            if (existingAnimator)
            {
                rig.animator = existingAnimator;
                Transform existingVisual = StoneRunnerVisualLayout.Root(runner.transform, existingAnimator);
                foreach (var duplicate in runner.transform.Cast<Transform>().ToArray())
                    if (duplicate != existingVisual && duplicate.name == "Stone Runner Visual")
                        Undo.DestroyObjectImmediate(duplicate.gameObject);
                if (runner.visual && runner.visual != existingVisual)
                {
                    Undo.RecordObject(runner.visual.gameObject, "Hide Stone Runner capsule");
                    runner.visual.gameObject.SetActive(false);
                }
                runner.visual = existingVisual;
                Undo.RecordObject(existingVisual, "Resize Stone Runner visual");
                StoneRunnerVisualLayout.Fit(existingVisual, rig.visualHeight);
                rig.visualSetupVersion = 2;
                Undo.RecordObject(existingAnimator, "Connect Stone Runner animator");
                existingAnimator.applyRootMotion = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(existingAnimator);
                var existingFeedback = runner.GetComponentInChildren<TargetHitVisual>(true);
                if (existingFeedback)
                {
                    Undo.RecordObject(existingFeedback, "Connect Stone Runner hit feedback");
                    existingFeedback.body = existingAnimator.GetComponentInChildren<SkinnedMeshRenderer>();
                    existingFeedback.pulseScale = false;
                }
                EditorSceneManager.MarkSceneDirty(runner.gameObject.scene);
                if (save && !string.IsNullOrEmpty(runner.gameObject.scene.path))
                    EditorSceneManager.SaveScene(runner.gameObject.scene);
                return;
            }
            var wrapper = new GameObject("Stone Runner Visual");
            Undo.RegisterCreatedObjectUndo(wrapper, "Create Stone Runner visual");
            Undo.SetTransformParent(wrapper.transform, runner.transform, "Parent Stone Runner visual");
            wrapper.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model, wrapper.transform);
            Undo.RegisterCreatedObjectUndo(instance, "Install Stone Runner rig");
            var skins = instance.GetComponentsInChildren<SkinnedMeshRenderer>();
            StoneRunnerVisualLayout.Fit(wrapper.transform, rig.visualHeight);
            rig.visualSetupVersion = 2;
            const string path = "Assets/Prototype/Art/StoneRunner/StoneRunner.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "StoneRunner_Albedo.png");
                AssetDatabase.CreateAsset(material, path);
            }
            foreach (var skin in skins)
            {
                Undo.RecordObject(skin, "Assign Stone Runner material");
                skin.sharedMaterials = skin.sharedMaterials.Select(_ => material).ToArray();
                skin.updateWhenOffscreen = true;
                PrefabUtility.RecordPrefabInstancePropertyModifications(skin);
            }
            if (runner.visual)
            {
                Undo.RecordObject(runner.visual.gameObject, "Hide Stone Runner capsule");
                runner.visual.gameObject.SetActive(false);
            }
            runner.visual = wrapper.transform;
            rig.animator = instance.GetComponentInChildren<Animator>();
            rig.animator.applyRootMotion = false;
            PrefabUtility.RecordPrefabInstancePropertyModifications(rig.animator);
            var feedback = runner.GetComponentInChildren<TargetHitVisual>(true);
            if (feedback)
            {
                Undo.RecordObject(feedback, "Connect Stone Runner hit feedback");
                feedback.body = skins[0];
                feedback.pulseScale = false;
            }
            EditorSceneManager.MarkSceneDirty(runner.gameObject.scene);
            if (save && !string.IsNullOrEmpty(runner.gameObject.scene.path))
                EditorSceneManager.SaveScene(runner.gameObject.scene);
        }
    }
}


