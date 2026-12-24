using System;
using System.Collections;
using UnityEngine;

namespace Aberracion
{
    public sealed class OpeningCinematic : MonoBehaviour
    {
        public HeroPerformer performer;
        public SwordSummoning summoning;
        public SoundPlayer sounds;
        public ShaderEffect landing;
        public LineRenderer fallTrail;
        public AnimationClip falling, power, standing, summon, sheathe;
        [Min(1)] public float fallHeight = 13;
        [Min(.1f)] public float fallDuration = 1.05f;

        Transform hero;
        OpeningCamera lens;
        float facing;

        internal void Prepare(Transform performerRoot, OpeningCamera camera)
        {
            hero = performerRoot;
            lens = camera;
            facing = hero.eulerAngles.y;
            landing.transform.position = hero.position + Vector3.up * .04f;
        }

        OpeningShot Shot(float turn, float elevation, float size, float fieldOfView, float height, float ahead = 0) => new OpeningShot
        {
            azimuth = facing + turn, elevation = elevation, size = size, fieldOfView = fieldOfView,
            focus = hero.position + Vector3.up * height + hero.forward * ahead
        };

        public IEnumerator Play()
        {
            summoning.SetVisible(false);
            yield return Fall();
            yield return CloseUp();
            yield return SummonSword();
            yield return Withdraw();
        }

        IEnumerator Fall()
        {
            OpeningShot wide = Shot(165, 34, 4.4f, 40, 1.3f), near = Shot(20, 12, 1.5f, 32, .7f);
            const float Orbit = 3.2f;
            performer.Play(falling, 0);
            sounds.Play(GameSound.Fall);
            yield return Span(fallDuration, t =>
            {
                float height = fallHeight * (1 - t * t);
                performer.Height = height;
                DrawTrail(height, 1);
                lens.Show(OpeningShot.Blend(wide, near, t * fallDuration / Orbit), Time.deltaTime);
            });
            performer.Height = 0;
            performer.Play(power, .05f);
            FallBurst.Play(hero.position + Vector3.up * .15f);
            lens.Shake(.5f);
            sounds.Play(GameSound.Hit, .6f);
            sounds.Play(GameSound.Land, .7f);
            yield return Span(Orbit - fallDuration, t =>
            {
                float seconds = t * (Orbit - fallDuration);
                landing.Show(Mathf.Clamp01(seconds / 1.5f), 1 - Mathf.InverseLerp(1.2f, 2.1f, seconds));
                DrawTrail(0, 1 - Mathf.Clamp01(seconds / .45f));
                lens.Show(OpeningShot.Blend(wide, near, (fallDuration + seconds) / Orbit), Time.deltaTime);
            });
        }

        IEnumerator CloseUp()
        {
            OpeningShot from = lens.Current, face = Shot(4, 3, .68f, 24, 1.28f), closer = Shot(-3, 1, .54f, 22, 1.27f);
            performer.Play(standing, 1);
            yield return Span(1.2f, t => lens.Show(OpeningShot.Blend(from, face, t), Time.deltaTime));
            yield return Span(1.1f, t => lens.Show(OpeningShot.Blend(face, closer, t), Time.deltaTime));
        }

        IEnumerator SummonSword()
        {
            OpeningShot side = Shot(62, 8, 1.9f, 34, 1.32f, .8f), drift = Shot(50, 5, 1.72f, 34, 1.28f, .72f);
            const float Forming = 2, Flight = .4f, Hold = .9f;
            performer.Play(summon, .45f);
            summoning.Begin();
            sounds.Play(GameSound.MindEnter, .7f);
            float elapsed = 0;
            void Move()
            {
                elapsed += Time.deltaTime;
                lens.Show(OpeningShot.Blend(side, drift, elapsed / (Forming + Flight + Hold)), Time.deltaTime);
            }
            yield return Span(Forming, t => { summoning.Form(t); Move(); });
            yield return Span(Flight, t => { summoning.Deliver(t); Move(); });
            lens.Shake(.16f);
            sounds.Play(GameSound.ChargeFull);
            sounds.Play(GameSound.Hit);
            yield return Span(Hold, t => { summoning.Seize(t); Move(); });
            summoning.Complete();
        }

        IEnumerator Withdraw()
        {
            OpeningShot from = lens.Current, game = lens.GameShot;
            bool stowed = false;
            yield return Span(2.2f, t =>
            {
                if (t > .3f && !stowed)
                {
                    stowed = true;
                    sounds.Play(GameSound.Sheathe);
                    performer.Play(sheathe, .15f);
                }
                if (t > .3f + sheathe.length / 2.2f) performer.Play(standing, .2f);
                lens.Show(OpeningShot.Blend(from, game, t), Time.deltaTime);
            });
        }

        void DrawTrail(float height, float strength)
        {
            fallTrail.enabled = strength > .01f;
            Vector3 body = hero.position + Vector3.up * (height + 1.1f);
            fallTrail.SetPosition(0, body);
            fallTrail.SetPosition(1, body + Vector3.up * 14);
            fallTrail.widthMultiplier = .34f * strength;
        }

        internal void Finish()
        {
            StopAllCoroutines();
            fallTrail.enabled = false;
            landing.Show(0, 0);
            summoning.Complete();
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
