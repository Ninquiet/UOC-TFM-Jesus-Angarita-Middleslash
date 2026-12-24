using UnityEngine;

namespace Aberracion.Thoughts
{
    public static class DaydreamBurst
    {
        const int Hues = 7;

        public static void Play(Vector3 position)
        {
            var root = new GameObject("Daydream petals");
            root.transform.SetPositionAndRotation(position, Quaternion.LookRotation(Vector3.up));
            var particles = root.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.duration = 1.4f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 2.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(.25f, .8f);
            main.startSize = new ParticleSystem.MinMaxCurve(.07f, .19f);
            main.startColor = new ParticleSystem.MinMaxGradient(Pastels()) { mode = ParticleSystemGradientMode.RandomColor };
            main.gravityModifier = -.03f;
            main.stopAction = ParticleSystemStopAction.Destroy;
            var emission = particles.emission;
            emission.rateOverTime = 22;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0, 16) });
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = .45f;
            var velocity = particles.velocityOverLifetime;
            velocity.enabled = true;
            velocity.orbitalX = velocity.orbitalY = new ParticleSystem.MinMaxCurve(0, 0);
            velocity.orbitalZ = new ParticleSystem.MinMaxCurve(1.1f, 2);
            velocity.z = new ParticleSystem.MinMaxCurve(.25f, .7f);
            velocity.x = velocity.y = new ParticleSystem.MinMaxCurve(0, 0);
            var size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, .2f), new Keyframe(.25f, 1), new Keyframe(1, 0)));
            particles.GetComponent<ParticleSystemRenderer>().sharedMaterial = Resources.Load<Material>("DissolveParticle");
            particles.Play();
        }
        static Gradient Pastels()
        {
            var keys = new GradientColorKey[Hues];
            for (int i = 0; i < Hues; i++) keys[i] = new GradientColorKey(ThoughtPalette.Daydream(i / (float)Hues), i / (Hues - 1f));
            var gradient = new Gradient();
            gradient.SetKeys(keys, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) });
            return gradient;
        }
    }
}
