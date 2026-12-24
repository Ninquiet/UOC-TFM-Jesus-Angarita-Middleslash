using UnityEngine;

namespace Aberracion.Thoughts
{
    [CreateAssetMenu(menuName = "MiddleSlash/Thought settings")]
    public sealed class ThoughtSettings : ScriptableObject
    {
        [Min(3)] public int wheelCapacity = 6;
        [Min(1)] public int floatingCapacity = 12;
        [Min(0)] public int initialEnergy = 2;
        [Min(0)] public int storageCost = 2;
        [Min(.1f)] public float flightDuration = 5;
        [Min(.05f)] public float settleDuration = .5f;
        [Tooltip("Segundos que una acción fuera del círculo sigue entera antes de empezar a desvanecerse.")]
        [Min(.1f)] public float looseLifetime = 4;
        [Min(.1f)] public float fadeDuration = 1;
        [Tooltip("Radios del círculo por segundo que recorre una acción dejada fuera.")]
        [Min(.01f)] public float driftSpeed = .14f;
        [Min(.1f)] public float arrivalPressure = 1;
        [Min(0)] public float organizedStabilityBonus = 1;
        [Header("Impulso de una familia")]
        [Range(0, 1)] public float momentumPerUse = .34f;
        [Range(0, 1)] public float rivalLossPerUse = .25f;
        [Min(0)] public float momentumHold = 6;
        [Min(0)] public float momentumDecay = .06f;
        [Min(0)] public float momentumCadence = 1;
        [Range(0, .8f)] public float rivalSlowdown = .35f;
        [Range(0, 1)] public float rivalSuppression = .5f;
        [Min(0)] public float momentumFlight = .8f;
        [Min(0)] public float momentumResistance = 1;
        [Tooltip("Grados que una familia con impulso aparta de sí las llegadas.")]
        [Range(0, 90)] public float momentumDeflection = 20;
        [Min(0)] public float momentumExpansion = 1.4f;
        [Min(.1f)] public float surgeDuration = 1.1f;
        [Header("Círculo")]
        [Min(.05f)] public float expulsionDuration = 1.1f;
        [Min(.1f)] public float kickDuration = .8f;
        [Tooltip("Segundos señalando una acción para cargar cada uso.")]
        [Min(.05f)] public float chargeInterval = .5f;
        [Tooltip("Segundos que tarda en disolverse una distracción al alcanzar la calma.")]
        [Min(.1f)] public float dissolveDuration = 1.2f;
        [Range(1, 45)] public float minimumAngleGap = 30;
        [Range(0, 1)] public float organizationThreshold = 1;
        [Min(10)] public float gestureDistance = 28;
        [Min(.05f)] public float pointerSensitivity = 1;
        [Header("Ayuda al puntero en la revisión")]
        [Tooltip("Distancia a la que una acción atrae al puntero que se dirige hacia ella.")]
        [Min(0)] public float assistRange = 200;
        [Tooltip("Desvío máximo, en grados, entre el movimiento y la acción.")]
        [Range(0, 90)] public float assistAngle = 30;
        [Tooltip("Recorrido necesario para soltarse de una acción.")]
        [Min(0)] public float assistRelease = 34;
        [Min(65)] public float wheelRadius = 210;
        [Min(120)] public float mindRadius = 610;
        [Range(0, 1)] public float idleOpacity = .12f;
        [Range(0, 1)] public float idleIconOpacity = .45f;
        [Range(0, 1)] public float focusOpacity = .75f;
        [Range(0, 1)] public float guidedOpacity = .65f;
        [Min(12)] public float iconRadius = 24;
        [Tooltip("Cuánto crece una acción por cada fusión.")]
        [Range(0, .5f)] public float sizePerUse = .08f;
        [Range(1, 2)] public float maximumSize = 1.9f;
    }
}
