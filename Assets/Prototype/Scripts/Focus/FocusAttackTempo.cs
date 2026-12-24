using UnityEngine;
namespace Aberracion
{
    public sealed class FocusAttackTempo : MonoBehaviour
    {
        public FocusState focus;
        [Min(1)] public float maximumMultiplier = 2;
        public float Multiplier => isActiveAndEnabled ? Mathf.Lerp(1,maximumMultiplier,focus?focus.Progress:0) : 1;
    }
}
