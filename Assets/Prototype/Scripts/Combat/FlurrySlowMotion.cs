using UnityEngine;

namespace Aberracion
{
    public sealed class FlurrySlowMotion : MonoBehaviour
    {
        public CharacterActionStateMachine actions;
        [Range(.2f, 1)] public float slowScale = .55f;
        [Min(.01f)] public float slowDuration = .12f;
        [Min(.01f)] public float recoverDuration = .4f;
        float slowness;

        void Update()
        {
            if (Time.timeScale == 0) return;
            bool unleashing = actions.IsUnleashingFlurry;
            if (!unleashing && slowness == 0) return;
            float duration = unleashing ? slowDuration : recoverDuration;
            slowness = Mathf.MoveTowards(slowness, unleashing ? 1 : 0, Time.unscaledDeltaTime / duration);
            Time.timeScale = Mathf.Lerp(1, slowScale, Mathf.SmoothStep(0, 1, slowness));
        }

        void OnDisable()
        {
            if (slowness > 0 && Time.timeScale > 0) Time.timeScale = 1;
            slowness = 0;
        }
    }
}
