using UnityEngine;

namespace Aberracion
{
    internal static class AttackMotion
    {
        static readonly AnimationCurve timing = new AnimationCurve(
            new Keyframe(0, 0, 0, 0),
            new Keyframe(.5f, .75f, 1.2f, 1.2f),
            new Keyframe(1, 1, 0, 0));

        public static float Progress(float time) => Mathf.Clamp01(timing.Evaluate(Mathf.Clamp01(time)));
    }
}
