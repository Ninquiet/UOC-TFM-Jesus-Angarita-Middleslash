using UnityEngine;

namespace Aberracion.Thoughts
{
    internal sealed class ThoughtPlacement
    {
        readonly ThoughtSession session;
        readonly ThoughtUiLayout layout;
        readonly System.Action<ThoughtToken, ThoughtToken, Vector2> refuse;

        public ThoughtPlacement(ThoughtSession owner, ThoughtUiLayout positions, System.Action<ThoughtToken, ThoughtToken, Vector2> onRefused)
        {
            session = owner;
            layout = positions;
            refuse = onRefused;
        }

        public void Drop(ThoughtToken token, Vector2 pointer)
        {
            if (layout.Notebook.Contains(pointer)) Store(token);
            else if (!TryMerge(token, pointer)) Place(token, pointer);
        }

        public void Kick(Vector2 pointer)
        {
            var token = layout.Hit(pointer);
            if (token != null) session.Inventory.Kick(token, (layout.Position(token) - layout.Center) / layout.Radius);
        }

        void Store(ThoughtToken token)
        {
            if (token.Location == ThoughtLocation.Notebook) return;
            session.Notify(session.Inventory.Store(token) ? "Guardado en el cuadernito" : "Sin espacio o energía suficiente");
        }

        bool TryMerge(ThoughtToken token, Vector2 pointer)
        {
            var target = layout.Hit(pointer, token);
            if (target == null) return false;
            if (session.Inventory.Evaluate(target, token) == ThoughtMerge.LimitReached)
            {
                session.Notify("Máximo " + session.Inventory.CombinationLimit(token.Definition) + " por acción");
                refuse(target, token, pointer);
                return true;
            }
            if (!session.Inventory.Merge(target, token)) return false;
            session.Notify(target.UsesRemaining + " usos  ·  Duración renovada");
            return true;
        }

        void Place(ThoughtToken token, Vector2 pointer)
        {
            bool forgotten = !layout.InMind(pointer);
            bool inWheel = layout.InWheel(pointer);
            bool placed = session.Inventory.Place(token, layout.Angle(pointer), layout.Distance(pointer), inWheel, forgotten);
            session.Notify(forgotten ? "El pensamiento se desvanece" : !placed ? "El círculo resiste la inserción" :
                inWheel ? "Acción reubicada" : "Vuelve despacio al círculo");
        }
    }
}
