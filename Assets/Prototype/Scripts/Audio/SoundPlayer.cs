using UnityEngine;

namespace Aberracion
{
    public sealed class SoundPlayer : MonoBehaviour
    {
        const int Voices = 8;
        public SoundBank bank;
        AudioSource[] sources;
        int next;

        void Awake()
        {
            sources = new AudioSource[Voices];
            for (int i = 0; i < Voices; i++)
            {
                sources[i] = gameObject.AddComponent<AudioSource>();
                sources[i].playOnAwake = false;
            }
        }

        public void Play(GameSound sound, float pitch = 1)
        {
            if (sources == null || !bank.TryFind(sound, out var cue)) return;
            var source = sources[next];
            next = (next + 1) % Voices;
            source.clip = cue.clip;
            source.volume = cue.volume;
            source.pitch = pitch;
            source.Play();
        }
    }
}
