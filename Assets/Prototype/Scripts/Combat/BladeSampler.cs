using UnityEngine;

namespace Aberracion
{
    internal sealed class BladeSampler
    {
        readonly CharacterRigAnimation animation;
        readonly RigSwordAttachment sword;
        readonly MeshFilter blade;

        public bool IsAvailable => animation && sword && blade;
        public Bounds Bounds => blade.sharedMesh.bounds;
        public Vector3 Grip => sword.grip.position;

        public BladeSampler(CharacterActionStateMachine actions)
        {
            if (!actions) return;
            animation = actions.GetComponentInChildren<CharacterRigAnimation>();
            sword = actions.GetComponentInChildren<RigSwordAttachment>();
            Transform visual = sword ? sword.weapon.Find("Greatsword") : null;
            if (visual) blade = visual.GetComponent<MeshFilter>();
        }

        public Matrix4x4 BladeInWeapon => sword.weapon.worldToLocalMatrix * blade.transform.localToWorldMatrix;

        public Matrix4x4 Sample(float strikeProgress, Matrix4x4 bladeInWeapon)
        {
            animation.SampleStrikePose(strikeProgress);
            Vector3 forward = (sword.bladeDirection.position - sword.grip.position).normalized;
            Vector3 up = sword.bladeUp.position - sword.grip.position;
            return Matrix4x4.TRS(sword.grip.position, Quaternion.LookRotation(forward, up), sword.weapon.lossyScale) * bladeInWeapon;
        }
    }
}
