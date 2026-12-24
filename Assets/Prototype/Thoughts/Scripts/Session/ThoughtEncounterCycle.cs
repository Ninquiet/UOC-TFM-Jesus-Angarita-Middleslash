using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtEncounterCycle : MonoBehaviour
    {
        public DamageableActor enemy;
        public KeyGate gate;
        public ThoughtSession session;
        [Min(1)] public float respawnDelay = 14;
        float defeatedFor;
        void Update()
        {
            if (enemy.IsAlive) { defeatedFor = 0; return; }
            if (session.Blocked) return;
            defeatedFor += Time.deltaTime * session.actions.EncounterTimeScale;
            if (defeatedFor < respawnDelay) return;
            gate.ResetGate();
            enemy.RestoreHealth();
            defeatedFor = 0;
            session.Notify("Un nuevo encuentro");
        }
    }
}
