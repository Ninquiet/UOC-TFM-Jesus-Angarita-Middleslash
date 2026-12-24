using System;
using UnityEngine;

namespace Aberracion
{
    public enum MusicLayer { Beat, Fight, Mind }

    public sealed class MusicLoop : MonoBehaviour
    {
        const double StartDelay = .1;

        [Serializable]
        public struct Layer
        {
            public AudioClip clip;
            [Range(0, 1)] public float volume;
            [Range(0, 1)] public float presence;
        }

        [Tooltip("En orden: base, combate y mente. Deben durar lo mismo para sonar a la vez.")]
        public Layer[] layers = new Layer[3];
        [Range(0, 1)] public float master = .5f;
        [Min(.05f)] public float blendDuration = 1.2f;
        public float Attenuation { get; set; } = 1;
        AudioSource[] sources;

        void Start()
        {
            sources = new AudioSource[layers.Length];
            double start = AudioSettings.dspTime + StartDelay;
            for (int i = 0; i < layers.Length; i++)
            {
                sources[i] = gameObject.AddComponent<AudioSource>();
                sources[i].clip = layers[i].clip;
                sources[i].loop = true;
                sources[i].volume = 0;
                sources[i].PlayScheduled(start);
            }
        }

        public void Blend(MusicLayer layer, float presence) => layers[(int)layer].presence = presence;

        void Update()
        {
            float step = Time.unscaledDeltaTime / blendDuration;
            for (int i = 0; i < sources.Length; i++)
                sources[i].volume = Mathf.MoveTowards(sources[i].volume,
                    layers[i].presence * layers[i].volume * master * Attenuation, step * layers[i].volume * master);
        }
    }
}
