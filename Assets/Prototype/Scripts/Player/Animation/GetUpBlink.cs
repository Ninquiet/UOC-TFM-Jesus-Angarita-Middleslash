using System;
using UnityEngine;

namespace Aberracion
{
    internal sealed class GetUpBlink
    {
        const float Frequency = 8;
        const float HiddenFraction = .2f;
        readonly Renderer[] renderers;
        readonly bool[] originallyHidden;

        public GetUpBlink(Component body)
        {
            renderers = body.GetComponentsInChildren<Renderer>();
            originallyHidden = Array.ConvertAll(renderers, renderer => renderer.forceRenderingOff);
        }

        public void Tick(CharacterActionStateMachine actions) =>
            SetHidden(actions.IsGetUpProtected && Mathf.Repeat(actions.PhaseProgress * Frequency, 1) < HiddenFraction);

        public void Clear() => SetHidden(false);

        void SetHidden(bool hidden)
        {
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i]) renderers[i].forceRenderingOff = originallyHidden[i] || hidden;
        }
    }
}
