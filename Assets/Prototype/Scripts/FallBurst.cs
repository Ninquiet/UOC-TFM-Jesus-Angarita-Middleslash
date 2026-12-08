using UnityEngine;

namespace Aberracion
{
    public static class FallBurst
    {
        public static void Play(Vector3 position)
        {
            var root = new GameObject("Fall fragments");
            root.transform.position = position;
            var particles = root.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.duration = .6f;
            main.loop = false;
            main.startLifetime = .65f;
            main.startSpeed = 2.5f;
            main.startSize = .13f;
            main.startColor = new Color(.55f, .3f, .85f);
            main.gravityModifier = .3f;
            var emission = particles.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0, 28) });
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = .35f;
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = Resources.Load<Material>("FallFragments");
            particles.Play();
            Object.Destroy(root, 1.5f);
        }
    }
}
