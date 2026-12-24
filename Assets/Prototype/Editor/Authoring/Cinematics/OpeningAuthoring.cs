using System.Linq;
using Aberracion.Thoughts;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class OpeningAuthoring
    {
        const string Model = "Assets/Prototype/Art/Character/Resources/";

        public static GameOpening Create(StageProgression level)
        {
            var existing = Object.FindFirstObjectByType<GameOpening>(FindObjectsInactive.Include);
            if (existing) Object.DestroyImmediate(existing.gameObject);
            var player = level.player;
            var root = new GameObject("Opening");
            root.transform.SetParent(level.transform.parent, false);
            root.transform.position = Vector3.zero;

            var performer = root.AddComponent<HeroPerformer>();
            performer.rig = player.GetComponentInChildren<CharacterRigAnimation>(true);
            performer.enabled = false;

            var opening = root.AddComponent<GameOpening>();
            opening.level = level;
            opening.follow = Object.FindFirstObjectByType<IsometricCamera>();
            opening.frame = root.AddComponent<CinematicFrame>();
            opening.cinematic = Cinematic(root, performer, player);
            var pause = Object.FindFirstObjectByType<PauseMenu>();
            opening.hiddenInterfaces = new Behaviour[]
            {
                Object.FindFirstObjectByType<ScreenOverlayStack>(), Object.FindFirstObjectByType<ThoughtWheelView>(),
                Object.FindFirstObjectByType<FloatingDamageNumbers>(), pause
            }.Where(view => view).ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
            return opening;
        }

        internal static SwordSummoning Summoning(GameObject root, CharacterActionStateMachine player)
        {
            var summoning = root.AddComponent<SwordSummoning>();
            summoning.sword = player.GetComponentInChildren<RigSwordAttachment>(true);
            summoning.glow = player.GetComponentInChildren<SwordGlow>(true);
            summoning.formingShader = AssetDatabase.LoadAssetAtPath<Shader>(OpeningEffects.Folder + "SwordForming.shader");
            summoning.circle = OpeningEffects.Effect(root, "Summon circle", "SummonCircle", new Vector2(2.2f, 2.2f), true);
            summoning.rift = OpeningEffects.Effect(root, "Summon rift", "SummonRift", new Vector2(2.4f, 3.4f), false);
            summoning.flash = OpeningEffects.Effect(root, "Summon flash", "SummonFlash", new Vector2(3.4f, 3.4f), false);
            summoning.motes = OpeningEffects.Motes(root, "Summon motes", 1.5f, 2.4f, .1f, 40);
            return summoning;
        }

        static OpeningCinematic Cinematic(GameObject root, HeroPerformer performer, CharacterActionStateMachine player)
        {
            var cinematic = root.AddComponent<OpeningCinematic>();
            cinematic.performer = performer;
            cinematic.sounds = Object.FindFirstObjectByType<SoundPlayer>();
            cinematic.summoning = Summoning(root, player);
            cinematic.landing = OpeningEffects.Effect(root, "Landing shock", "LandingShock", new Vector2(5.5f, 5.5f), true);
            cinematic.fallTrail = Trail(root);
            cinematic.falling = Clip("PlayerJump.fbx", "JumpFallSheathed");
            cinematic.power = Pose("PowerLanding");
            cinematic.summon = Pose("SwordSummon");
            cinematic.standing = performer.rig.defensiveIdle;
            cinematic.sheathe = performer.rig.sheathe;
            return cinematic;
        }

        static LineRenderer Trail(GameObject root)
        {
            var trail = new GameObject("Fall trail");
            trail.transform.SetParent(root.transform, false);
            var line = trail.AddComponent<LineRenderer>();
            OpeningEffects.Prepare(line, OpeningEffects.Material("FallTrail", "MiddleSlash/SwordCut"));
            line.positionCount = 2;
            line.widthCurve = new AnimationCurve(new Keyframe(0, 1), new Keyframe(1, .15f));
            line.startColor = new Color(.6f, .95f, 1, .9f);
            line.endColor = new Color(.6f, .4f, 1, 0);
            line.enabled = false;
            return line;
        }

        internal static AnimationClip Pose(string name) =>
            AssetDatabase.LoadAssetAtPath<AnimationClip>(OpeningPoseAuthoring.Folder + "/" + name + ".anim");
        static AnimationClip Clip(string file, string name) => AssetDatabase.LoadAllAssetsAtPath(Model + file)
            .OfType<AnimationClip>().First(clip => !clip.name.StartsWith("__") && clip.name.EndsWith(name));
    }
}
