using System;
using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtWorldProgress : MonoBehaviour
    {
        [Serializable]
        public struct Reward
        {
            [Min(0)] public int combinations;
            [Min(0)] public int energy;
            [Min(0)] public int notebook;
        }
        public ThoughtSession session;
        [Tooltip("Lo que crece la mente al dejar atrás cada escenario, en orden.")]
        public Reward[] rewards = new Reward[0];
        int completed;
        void Update()
        {
            while (completed < session.progression.CurrentStage) Advance(completed++);
        }
        void Advance(int stage)
        {
            if (stage < rewards.Length) Grow(rewards[stage]);
            session.MarkCheckpoint();
        }
        void Grow(Reward reward)
        {
            session.growth.IncreaseCombinations(reward.combinations);
            session.growth.IncreaseEnergy(reward.energy);
            session.growth.IncreaseNotebook(reward.notebook);
            string news = reward.combinations > 0 ? "Ya puedes combinar hasta " + session.growth.combinationLimit + " acciones iguales" :
                reward.energy > 0 ? "Tu capacidad de energía crece a " + session.growth.energyCapacity :
                reward.notebook > 0 ? "Tu cuadernito tiene " + session.growth.notebookCapacity + " páginas" : null;
            if (news != null) session.Notify(news);
        }
    }
}
