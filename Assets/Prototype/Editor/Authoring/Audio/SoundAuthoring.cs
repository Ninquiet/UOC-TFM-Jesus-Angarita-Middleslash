using System;
using Aberracion.Thoughts;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Aberracion.Editor
{
    public static class SoundAuthoring
    {
        const string Folder = "Assets/Prototype/Audio/";
        const string BankPath = Folder + "SoundBank.asset";

        static float VolumeOf(GameSound sound) => sound switch
        {
            GameSound.Focus or GameSound.MenuMove => .22f,
            GameSound.Slash or GameSound.Dodge or GameSound.Sheathe or GameSound.Land => .4f,
            GameSound.Charge or GameSound.Refuse or GameSound.Clash or GameSound.Dissolve => .4f,
            GameSound.Hit or GameSound.Kick => .75f,
            _ => .5f
        };

        public static SoundBank Bank()
        {
            var bank = AssetDatabase.LoadAssetAtPath<SoundBank>(BankPath);
            if (bank) return bank;
            bank = ScriptableObject.CreateInstance<SoundBank>();
            bank.cues = Array.ConvertAll((GameSound[])Enum.GetValues(typeof(GameSound)), sound => new SoundBank.Cue
            {
                sound = sound,
                clip = Clip(sound.ToString()),
                volume = VolumeOf(sound)
            });
            AssetDatabase.CreateAsset(bank, BankPath);
            return bank;
        }

        static AudioClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>(Folder + name + ".wav");

        static SoundPlayer Player()
        {
            var player = Object.FindFirstObjectByType<SoundPlayer>();
            if (!player) player = new GameObject("Sound").AddComponent<SoundPlayer>();
            player.bank = Bank();
            return player;
        }

        static MusicLoop Music(SoundPlayer player, float beat, float mind)
        {
            var music = GetOrAdd<MusicLoop>(player.gameObject);
            music.layers = new[]
            {
                new MusicLoop.Layer { clip = Clip("MusicBeat"), volume = .7f, presence = beat },
                new MusicLoop.Layer { clip = Clip("MusicFight"), volume = .6f },
                new MusicLoop.Layer { clip = Clip("MusicMind"), volume = .8f, presence = mind }
            };
            return music;
        }

        public static void ConnectCombat(GameObject session, MeleeAttack attack, FocusState focus, CharacterActionStateMachine actions)
        {
            var combat = GetOrAdd<CombatAudio>(session);
            combat.sounds = Player();
            combat.attack = attack;
            combat.focus = focus;
            combat.actions = actions;
            EditorUtility.SetDirty(combat);
        }

        public static void InstallCampaign(StageProgression level)
        {
            var player = Player();
            var previous = UnityEngine.Object.FindFirstObjectByType<CombatAudio>(FindObjectsInactive.Include);
            ConnectCombat(level.gameObject, previous.attack, previous.focus, level.player);
            if (level.TryGetComponent(out AudioSource unused)) Object.DestroyImmediate(unused);

            var movement = GetOrAdd<MovementSounds>(player.gameObject);
            movement.sounds = player;
            movement.actions = level.player;
            movement.health = level.player.GetComponent<DamageableActor>();
            movement.progression = level;

            var session = Object.FindFirstObjectByType<ThoughtSession>();
            var interaction = Object.FindFirstObjectByType<ThoughtInteraction>();
            var thoughts = GetOrAdd<ThoughtSounds>(player.gameObject);
            thoughts.sounds = player;
            thoughts.session = session;
            thoughts.interaction = interaction;

            var campaign = GetOrAdd<CampaignMusic>(player.gameObject);
            campaign.music = Music(player, 1, 0);
            campaign.session = session;
            campaign.interaction = interaction;
            campaign.pause = UnityEngine.Object.FindFirstObjectByType<PauseMenu>(FindObjectsInactive.Include);

            var menu = UnityEngine.Object.FindFirstObjectByType<PauseMenuView>(FindObjectsInactive.Include);
            if (menu) { menu.sounds = player; EditorUtility.SetDirty(menu); }
            var opening = Object.FindFirstObjectByType<OpeningCinematic>(FindObjectsInactive.Include);
            if (opening) { opening.sounds = player; EditorUtility.SetDirty(opening); }
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
        }

        public static void InstallTitle(TitleView menu)
        {
            menu.sounds = Player();
            Music(menu.sounds, .55f, 1);
            EditorUtility.SetDirty(menu);
            EditorSceneManager.MarkSceneDirty(menu.gameObject.scene);
        }

        static T GetOrAdd<T>(GameObject owner) where T : Component =>
            owner.TryGetComponent(out T existing) ? existing : owner.AddComponent<T>();
    }
}
