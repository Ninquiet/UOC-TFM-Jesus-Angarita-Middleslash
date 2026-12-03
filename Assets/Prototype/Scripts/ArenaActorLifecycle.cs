using UnityEngine;

namespace Aberracion
{
    internal sealed class ArenaActorLifecycle
    {
        readonly Transform root;
        readonly CharacterActionStateMachine player;
        readonly PrototypePlayer input;
        readonly CharacterController controller;
        readonly CapsuleCollider capsule;
        readonly EnemyActivities activities;
        readonly Quaternion spawnRotation;
        Vector3 spawn;

        public bool IsEnemyAirborne => activities.IsAirborne;

        public ArenaActorLifecycle(Transform root, CharacterActionStateMachine player)
        {
            this.root = root;
            this.player = player;
            input = root.GetComponent<PrototypePlayer>();
            controller = root.GetComponent<CharacterController>();
            capsule = root.GetComponent<CapsuleCollider>();
            activities = new EnemyActivities(root.gameObject);
            spawn = root.position;
            spawnRotation = root.rotation;
        }

        public void SetSpawn(Vector3 point) => spawn = point;

        public void BeginFall()
        {
            if (player)
            {
                input.AcceptInput = false;
                controller.enabled = false;
                player.BeginFalling();
            }
            activities.SetEnabled(false);
        }

        public void Disappear()
        {
            if (capsule) capsule.enabled = false;
            FallBurst.Play(root.position + Vector3.up * .6f);
            SetHidden(true);
        }

        public void Restore()
        {
            SetHidden(false);
            if (capsule) capsule.enabled = true;
            if (controller) controller.enabled = false;
            root.position = spawn;
            if (!player) root.rotation = spawnRotation;
            if (player)
            {
                player.enabled = true;
                player.ResetAtCheckpoint();
                controller.enabled = true;
                input.AcceptInput = true;
            }
            activities.SetEnabled(true);
        }

        void SetHidden(bool hidden)
        {
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                renderer.forceRenderingOff = hidden;
        }
    }
}
