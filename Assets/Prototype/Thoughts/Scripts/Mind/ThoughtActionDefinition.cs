using UnityEngine;

namespace Aberracion.Thoughts
{
    public enum ThoughtActionKind { Attack, Dodge, Observe, Sheathe, Jump, Run, Break, Gather, Flower, Insect, Hum }
    public enum ThoughtCategory { Combat, Movement, Interaction, Distraction }
    [CreateAssetMenu(menuName = "MiddleSlash/Thought action")]
    public sealed class ThoughtActionDefinition : ScriptableObject
    {
        public ThoughtActionKind action;
        public ThoughtCategory category;
        public string label;
        public string unavailableMessage = "Espera a terminar el movimiento actual";
        public Color color = Color.white;
        public ThoughtShape shape;
        [Tooltip("Mantenerla señalada carga varios usos que se lanzan juntos.")]
        public bool chargeable;
        public Sprite icon;
        [Tooltip("Segundos de viaje hasta el círculo. 0: valor general de Thought settings.")]
        [Min(0)] public float flightDuration;
        [Min(1)] public float lifetime = 28;
        [Min(0)] public float lifetimePerRank = 16;
        [Min(.1f)] public float stability = 1;
        [Min(0)] public float stabilityPerRank = 1;
        [Min(1)] public int maximumRank = 8;
        public float LifetimeFor(int rank) => Mathf.Max(1, lifetime + lifetimePerRank * (rank - 1));
        public float StabilityFor(int rank) => Mathf.Max(.1f, stability + stabilityPerRank * (rank - 1));
    }
}
