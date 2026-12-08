using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class CharacterFallAnimationInstaller
    {
        public static void Configure(StageProgression level)
        {
            var player = level.player;
            var animation = player.GetComponentInChildren<CharacterRigAnimation>();
            const string path = "Assets/Prototype/Character/Resources/MiddleSlashFalls.fbx";
            var clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                .Where(c => !c.name.StartsWith("__preview__", StringComparison.Ordinal)).ToArray();
            var fall = animation.GetComponentInChildren<PlayerFallAnimation>(true);
            if (!fall)
            {
                var node = new GameObject("Fall animations");
                node.transform.SetParent(animation.transform, false);
                fall = node.AddComponent<PlayerFallAnimation>();
            }
            fall.actions = player;
            fall.voidFall = clips.Single(c => c.name.EndsWith("|VoidFall", StringComparison.Ordinal));
            fall.deathFall = clips.Single(c => c.name.EndsWith("|DeathFall", StringComparison.Ordinal));
            foreach (var old in player.GetComponents<FallPanicPose>()) Undo.DestroyObjectImmediate(old);
            var death = player.GetComponentInChildren<PlayerDeath>(true);
            if (!death)
            {
                var node = new GameObject("Death");
                node.transform.SetParent(player.transform.Find("Combat"), false);
                death = node.AddComponent<PlayerDeath>();
            }
            death.actor = player.GetComponent<DamageableActor>();
            death.actions = player;
            death.falling = player.GetComponent<ArenaFall>();
            death.progression = level;
            EditorUtility.SetDirty(death);
            EditorUtility.SetDirty(fall);
        }
    }
}
