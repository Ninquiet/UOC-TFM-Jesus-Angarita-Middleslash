using System.Collections.Generic;
using System.Linq;
using Aberracion.Thoughts;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Aberracion.Editor
{
    public static class TitleAuthoring
    {
        public const string ScenePath = "Assets/Scenes/Title.unity";
        const float IslandRadius = 6.5f;

        public static void Create(StageProgression level)
        {
            EditorSceneManager.SaveScene(level.gameObject.scene, ScenePath, true);
            var scene = EditorSceneManager.OpenScene(ScenePath);
            level = Object.FindFirstObjectByType<StageProgression>();
            var view = Object.FindFirstObjectByType<IsometricCamera>().GetComponent<Camera>();
            Transform hero = Hero(level.player);
            Transform island = Island(level.arena.tileRoot, hero.position);
            var lighting = GameObject.Find("Lighting");
            view.transform.SetParent(null, true);
            StripScripts(view.gameObject);
            view.orthographic = false;
            var rendering = view.GetUniversalAdditionalCameraData();
            rendering.renderPostProcessing = true;
            rendering.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            rendering.antialiasingQuality = AntialiasingQuality.High;
            foreach (var root in scene.GetRootGameObjects())
                if (root != lighting && root.transform != hero && root.transform != island && root != view.gameObject) Object.DestroyImmediate(root);
            SoundAuthoring.InstallTitle(Compose(view, hero));
            EditorSceneManager.SaveScene(scene);
            Register();
        }

        static Transform Hero(CharacterActionStateMachine player)
        {
            var hero = new GameObject("Hero").transform;
            hero.SetPositionAndRotation(player.transform.position, player.transform.rotation);
            var sword = player.GetComponentInChildren<RigSwordAttachment>(true);
            var animator = player.GetComponentInChildren<CharacterRigAnimation>(true).animator;
            if (PrefabUtility.IsPartOfPrefabInstance(player))
                PrefabUtility.UnpackPrefabInstance(PrefabUtility.GetOutermostPrefabInstanceRoot(player), PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            Transform visual = animator.transform;
            while (visual.parent != player.transform) visual = visual.parent;
            Transform weapon = sword.weapon, grip = sword.grip, direction = sword.bladeDirection, up = sword.bladeUp;
            visual.SetParent(hero, true);
            weapon.SetParent(hero, true);
            StripScripts(visual.gameObject);
            StripScripts(weapon.gameObject);
            var held = hero.gameObject.AddComponent<RigSwordAttachment>();
            held.weapon = weapon;
            held.grip = grip;
            held.bladeDirection = direction;
            held.bladeUp = up;
            var pose = hero.gameObject.AddComponent<IdleSilhouette>();
            pose.animator = animator;
            pose.pose = OpeningAuthoring.Pose("TitleGuard");
            return hero;
        }

        static Transform Island(Transform tiles, Vector3 center)
        {
            var island = new GameObject("Island").transform;
            foreach (var tile in tiles.Cast<Transform>().Where(tile => Vector3.Distance(tile.position, center) < IslandRadius).ToArray())
            {
                if (PrefabUtility.IsPartOfPrefabInstance(tile))
                    PrefabUtility.UnpackPrefabInstance(PrefabUtility.GetOutermostPrefabInstanceRoot(tile), PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                tile.SetParent(island, true);
                StripScripts(tile.gameObject);
            }
            return island;
        }

        static void StripScripts(GameObject root)
        {
            var remaining = new Queue<Component>(root.GetComponentsInChildren<Component>(true).Reverse()
                .Where(part => part is Collider || part is MonoBehaviour && part.GetType().Namespace?.StartsWith("Aberracion") == true));
            for (int attempts = remaining.Count * 4; remaining.Count > 0 && attempts > 0; attempts--)
            {
                var part = remaining.Dequeue();
                if (!part) continue;
                if (part.GetComponents<Component>().Any(other => other && other != part && Requires(other, part))) remaining.Enqueue(part);
                else Object.DestroyImmediate(part);
            }
        }

        static bool Requires(Component dependent, Component part) =>
            dependent.GetType().GetCustomAttributes(typeof(RequireComponent), true).Cast<RequireComponent>()
                .Any(need => new[] { need.m_Type0, need.m_Type1, need.m_Type2 }.Any(type => type != null && type.IsInstanceOfType(part)));

        static TitleView Compose(Camera view, Transform hero)
        {
            var root = new GameObject("Title");
            var title = root.AddComponent<TitleScene>();
            title.view = view;
            title.hero = hero;
            title.halo = OpeningEffects.Effect(root, "Title halo", "SummonCircle", new Vector2(3.6f, 3.6f), false);
            var motes = OpeningEffects.Motes(root, "Title motes", 2.6f, 2.6f, .06f, 48);
            motes.transform.position = hero.position;
            title.motes = motes.GetComponent<ShaderEffect>();
            title.menu = root.AddComponent<TitleView>();
            title.frame = root.AddComponent<CinematicFrame>();
            return title.menu;
        }

        static void Register()
        {
            var scenes = EditorBuildSettings.scenes.Where(scene => scene.path != ScenePath).ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
