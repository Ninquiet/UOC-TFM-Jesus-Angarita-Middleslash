using System.Collections.Generic;
using UnityEngine;

namespace Aberracion
{
    internal sealed class SwordHitSweep
    {
        readonly CharacterActionStateMachine actions;
        readonly CharacterRigAnimation animation;
        readonly RigSwordAttachment sword;
        readonly MeshFilter blade;
        Collider[] contacts = new Collider[32];

        public bool IsAvailable => animation && sword && blade;

        public SwordHitSweep(CharacterActionStateMachine actions)
        {
            this.actions = actions;
            if (!actions)
                return;
            animation = actions.GetComponentInChildren<CharacterRigAnimation>();
            sword = actions.GetComponentInChildren<RigSwordAttachment>();
            if (sword)
            {
                Transform visual = sword.weapon.Find("Greatsword");
                if (visual)
                    blade = visual.GetComponent<MeshFilter>();
            }
        }

        public void Collect(float from, float to, Vector3 startingPosition, List<Collider> results)
        {
            results.Clear();
            Physics.SyncTransforms();
            Matrix4x4 bladeInWeapon = sword.weapon.worldToLocalMatrix * blade.transform.localToWorldMatrix;
            Bounds bounds = blade.sharedMesh.bounds;
            int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(to - from) * 240f));
            for (int i = 0; i <= steps; i++)
            {
                float fraction = (float)i / steps;
                float time = Mathf.Lerp(from, to, fraction);
                animation.SampleStrikePose(time);
                Vector3 forward = (sword.bladeDirection.position - sword.grip.position).normalized;
                Vector3 up = sword.bladeUp.position - sword.grip.position;
                Quaternion rotation = Quaternion.LookRotation(forward, up);
                Vector3 rootOffset = Vector3.Lerp(startingPosition, actions.transform.position, fraction) -
                    actions.transform.position;
                Matrix4x4 weaponMatrix = Matrix4x4.TRS(sword.grip.position + rootOffset, rotation,
                    sword.weapon.lossyScale);
                Matrix4x4 matrix = weaponMatrix * bladeInWeapon;
                Vector3 center = matrix.MultiplyPoint3x4(bounds.center);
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
        }
    }
}
