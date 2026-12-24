using System;
using System.Collections;
using UnityEngine;

namespace Aberracion
{
    public sealed class EndingCinematic : MonoBehaviour
    {
        const float LastFoothold = 2.3f;
        public HeroPerformer performer;
        public SwordSummoning summoning;
        public SoundPlayer sounds;
        public ShaderEffect ring;
        public EndingCard card;
        public AnimationClip standing, holding;
        [Min(1)] public float finalSize = 7.5f;

        Transform hero;
        OpeningCamera lens;
        CollapsingArena arena;
        float facing;

        internal void Prepare(Transform performerRoot, OpeningCamera camera, CollapsingArena ground)
        {
            hero = performerRoot;
            lens = camera;
            arena = ground;
            facing = hero.eulerAngles.y;
            ring.transform.position = hero.position + Vector3.up * .04f;
            summoning.Prepare(hero, lens.View);
        }

        OpeningShot Shot(float turn, float elevation, float size, float fieldOfView, float height, float ahead = 0) => new OpeningShot
        {
            azimuth = facing + turn, elevation = elevation, size = size, fieldOfView = fieldOfView,
            focus = hero.position + Vector3.up * height + hero.forward * ahead
        };

        public IEnumerator Play(Action hidden)
        {
            yield return Approach();
            hidden();
            yield return LetGo();
            yield return Dissolve();
        }

        IEnumerator Approach()
        {
            OpeningShot game = lens.GameShot, near = Shot(26, 10, 1.5f, 34, .95f), face = Shot(5, 3, .62f, 26, 1.27f);
            game.azimuth = facing + 26 + Mathf.DeltaAngle(facing + 26, game.azimuth);
            performer.Play(standing, .3f);
            yield return Span(2.4f, t => lens.Show(OpeningShot.Blend(game, near, t), Time.deltaTime));
            sounds.Play(GameSound.Focus);
            yield return Span(2.6f, t =>
            {
                ring.Show(t, 1 - Mathf.InverseLerp(.5f, 1, t));
                lens.Show(OpeningShot.Blend(near, face, t), Time.deltaTime);
            });
        }

        IEnumerator LetGo()
        {
            OpeningShot side = Shot(62, 8, 1.95f, 34, 1.3f, .5f), drift = Shot(46, 4, 1.75f, 34, 1.3f, .4f);
            performer.Play(holding, 0);
            yield return Span(1.1f, t => lens.Show(OpeningShot.Blend(side, drift, t * .3f), Time.deltaTime));
            summoning.Begin();
            sounds.Play(GameSound.MindExit, .7f);
            yield return Span(2.8f, t =>
            {
                summoning.Dismiss(t);
                lens.Show(OpeningShot.Blend(side, drift, .3f + t * .7f), Time.deltaTime);
            });
        }

        IEnumerator Dissolve()
        {
            OpeningShot from = lens.Current, high = Shot(24, 38, finalSize, 40, 1.6f), farther = Shot(14, 42, finalSize * 1.3f, 40, 1.9f);
            performer.Play(standing, .7f);
            sounds.Play(GameSound.Fall, .6f);
            float reach = finalSize * 4;
            yield return Span(6, t =>
            {
                arena.CollapseBeyond(hero.position, Mathf.Lerp(reach, LastFoothold, Mathf.InverseLerp(.12f, .8f, t)));
                if (t > .62f) card.Show();
                lens.Show(OpeningShot.Blend(from, high, t), Time.deltaTime);
            });
            for (float time = 0; ; time += Time.deltaTime)
            {
                lens.Show(OpeningShot.Blend(high, farther, time / 14), Time.deltaTime);
                yield return null;
            }
        }

        static IEnumerator Span(float duration, Action<float> step)
        {
            for (float time = 0; time < duration; time += Time.deltaTime)
            {
                step(time / duration);
                yield return null;
            }
            step(1);
        }
    }
}
