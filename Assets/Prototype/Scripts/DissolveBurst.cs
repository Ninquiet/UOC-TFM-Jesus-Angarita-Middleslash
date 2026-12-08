using UnityEngine;

namespace Aberracion
{
    public static class DissolveBurst
    {
        public static ParticleSystem Play(Bounds bounds)
        {
            var root = new GameObject("Dissolving fragments");
            root.transform.position = bounds.center;
            var particles = root.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.duration = .7f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(.55f, 1.1f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(.3f, 1.1f);
            main.startSize = new ParticleSystem.MinMaxCurve(.025f, .07f);
            main.startColor = new Color(.75f, .7f, 1);
            main.gravityModifier = -.15f;
            main.stopAction = ParticleSystemStopAction.Destroy;
            var emission = particles.emission;
            emission.rateOverTime = 45;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0, 18) });
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = bounds.size;
            var size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));
            var colors = particles.colorOverLifetime;
            colors.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(new Color(.8f, .6f, 1), 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(.8f, 0), new GradientAlphaKey(0, 1) });
            colors.color = gradient;
            particles.GetComponent<ParticleSystemRenderer>().sharedMaterial = Resources.Load<Material>("DissolveParticle");
            particles.Play();
            return particles;
        }
    }
}
