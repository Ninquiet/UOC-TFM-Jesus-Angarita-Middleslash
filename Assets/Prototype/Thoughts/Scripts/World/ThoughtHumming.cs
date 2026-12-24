using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtHumming : ThoughtTarget
    {
        public string[] melodies = { "Tarareas una melodía que ya no recuerdas", "La misma canción, otra vez", "Silbas bajito" };
        int next;
        public override bool Available => true;
        public override Vector3 Point => session.actions.transform.position + Vector3.up * 2;
        public override bool Perform(CharacterActionStateMachine performer)
        {
            DaydreamBurst.Play(Point);
            session.Notify(melodies[next++ % melodies.Length]);
            return true;
        }
    }
}
