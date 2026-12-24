using System.Collections.Generic;
using UnityEngine;

namespace Aberracion
{
    internal sealed class SwordHitSweep
    {
        readonly CharacterActionStateMachine actions;
        readonly BladeSampler blade;
        readonly Dictionary<int, SlashArc> arcs = new Dictionary<int, SlashArc>();
        Collider[] contacts = new Collider[32];

        public bool IsAvailable => blade.IsAvailable;

        public SwordHitSweep(CharacterActionStateMachine actions)
        {
            this.actions = actions;
            blade = new BladeSampler(actions);
        }

        public SlashArc CurrentArc => arcs.TryGetValue(actions.MoveIndex, out var arc) ? arc : null;

        public void PrepareArc(float extension)
        {
            if (!arcs.ContainsKey(actions.MoveIndex))
                arcs[actions.MoveIndex] = new SlashArc(blade, actions.transform, extension);
        }

        public void Release()
        {
            foreach (var arc in arcs.Values) Object.Destroy(arc.Mesh);
            arcs.Clear();
        }

        public void Collect(float from, float to, Vector3 startingPosition, List<Collider> results)
        {
            results.Clear();
            Physics.SyncTransforms();
            Matrix4x4 bladeInWeapon = blade.BladeInWeapon;
            Bounds bounds = blade.Bounds;
            int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(to - from) * 240f));
            for (int i = 0; i <= steps; i++)
            {
                float fraction = (float)i / steps;
                Vector3 rootOffset = Vector3.Lerp(startingPosition, actions.transform.position, fraction) -
                    actions.transform.position;
                Matrix4x4 matrix = blade.Sample(Mathf.Lerp(from, to, fraction), bladeInWeapon);
                Vector3 center = matrix.MultiplyPoint3x4(bounds.center) + rootOffset;
                Vector3 scale = matrix.lossyScale;
                Vector3 halfSize = Vector3.Scale(bounds.extents,
                    new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
                int count;
                while (true)
                {
                    count = Physics.OverlapBoxNonAlloc(center, halfSize + Vector3.one * .025f, contacts,
                        matrix.rotation, Physics.AllLayers, QueryTriggerInteraction.Ignore);
                    if (count < contacts.Length)
                        break;
                    System.Array.Resize(ref contacts, contacts.Length * 2);
                }
                for (int j = 0; j < count; j++)
                    if (!results.Contains(contacts[j]))
                        results.Add(contacts[j]);
            }
            CurrentArc?.Collect(actions.transform, from, to, results);
        }
    }
}
