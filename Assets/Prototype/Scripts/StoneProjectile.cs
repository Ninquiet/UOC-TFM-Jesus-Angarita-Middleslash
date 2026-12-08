using UnityEngine;

namespace Aberracion
{
    public sealed class StoneProjectile : MonoBehaviour
    {
        const float Speed = 5.5f;
        const float Radius = .09f;
        const float Damage = 8f;
        const float Lifetime = 2.5f;

        readonly RaycastHit[] hits = new RaycastHit[16];
        Transform owner;
        CharacterActionStateMachine player;
        Vector3 direction;
        float age;

        internal static StoneProjectile Launch(
            Vector3 origin, Vector3 aim, Transform owner, CharacterActionStateMachine player)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "Stone";
            cube.GetComponent<Collider>().enabled = false;
            cube.transform.position = origin;
            cube.transform.localScale = Vector3.one * (Radius * 2f);
            var projectile = cube.AddComponent<StoneProjectile>();
            projectile.owner = owner;
            projectile.player = player;
            projectile.direction = (aim - origin).normalized;
            return projectile;
        }

        void Update()
        {
            float deltaTime = Time.deltaTime * (player ? player.EncounterTimeScale : 1f);
            float distance = Speed * Mathf.Min(deltaTime, Lifetime - age);
            age += deltaTime;
            int count = Physics.SphereCastNonAlloc(transform.position, Radius, direction, hits, distance,
                Physics.AllLayers, QueryTriggerInteraction.Ignore);
            Collider obstacle = null;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = hits[i];
                if (!hit.collider || hit.collider.transform.IsChildOf(owner) || hit.distance > distance)
                    continue;
                distance = hit.distance;
                obstacle = hit.collider;
            }

            transform.position += direction * distance;
            transform.Rotate(220f * deltaTime, 180f * deltaTime, 0);
            if (obstacle)
            {
                var vitals = obstacle.GetComponentInParent<PlayerCombatVitals>();
                if (vitals)
                    vitals.ReceivePunch(Damage, owner ? owner.position : transform.position - direction,
                        owner ? owner.GetComponent<Collider>() : null);
            }
            if (obstacle || age >= Lifetime)
                Destroy(gameObject);
        }
    }
}
