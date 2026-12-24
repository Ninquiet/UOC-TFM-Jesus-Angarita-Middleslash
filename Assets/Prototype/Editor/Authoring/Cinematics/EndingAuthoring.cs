using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class EndingAuthoring
    {
        public static GameEnding Create(StageProgression level)
        {
            var existing = Object.FindFirstObjectByType<GameEnding>(FindObjectsInactive.Include);
            if (existing) Object.DestroyImmediate(existing.gameObject);
            var opening = Object.FindFirstObjectByType<GameOpening>(FindObjectsInactive.Include);
            var root = new GameObject("Ending");
            root.transform.SetParent(level.transform.parent, false);
            root.transform.position = Vector3.zero;

            var performer = root.AddComponent<HeroPerformer>();
            performer.rig = opening.cinematic.performer.rig;
            performer.enabled = false;
            var ending = root.AddComponent<GameEnding>();
            ending.level = level;
            ending.follow = opening.follow;
            ending.hiddenInterfaces = opening.hiddenInterfaces;
            ending.frame = root.AddComponent<CinematicFrame>();

            var cinematic = ending.cinematic = root.AddComponent<EndingCinematic>();
            cinematic.performer = performer;
            cinematic.sounds = opening.cinematic.sounds;
            cinematic.standing = opening.cinematic.standing;
            cinematic.holding = opening.cinematic.summon;
            cinematic.card = root.AddComponent<EndingCard>();
            cinematic.ring = OpeningEffects.Effect(root, "Farewell ring", "LandingShock", new Vector2(5.5f, 5.5f), true);
            cinematic.summoning = OpeningAuthoring.Summoning(root, level.player);
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
            return ending;
        }
    }
}
