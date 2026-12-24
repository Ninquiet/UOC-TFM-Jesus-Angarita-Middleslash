using System;
using UnityEngine;

namespace Aberracion
{
    public enum GameSound
    {
        Slash, Hit, Charge, ChargeFull, Unleash, Dodge, Jump, Land, Sheathe, Focus, Combine, Refuse, Store, Kick,
        Dissolve, MindEnter, MindExit, Energy, Clash, Lesson, Fall, MenuMove, MenuPick
    }

    [CreateAssetMenu(menuName = "MiddleSlash/Sound bank")]
    public sealed class SoundBank : ScriptableObject
    {
        [Serializable]
        public struct Cue
        {
            public GameSound sound;
            public AudioClip clip;
            [Range(0, 1)] public float volume;
        }

        public Cue[] cues = Array.Empty<Cue>();

        public bool TryFind(GameSound sound, out Cue cue)
        {
            foreach (var candidate in cues)
                if (candidate.sound == sound && candidate.clip) { cue = candidate; return true; }
            cue = default;
            return false;
        }
    }
}
