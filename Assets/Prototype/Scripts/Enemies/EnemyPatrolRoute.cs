using UnityEngine;

namespace Aberracion
{
    internal sealed class EnemyPatrolRoute
    {
        const float ArrivalDistance = .4f;
        const float ArenaInset = 1f;
        readonly Vector3 home;
        readonly EnemyGroundAwareness awareness;
        Vector3? destination;

        public EnemyPatrolRoute(Vector3 home, EnemyGroundAwareness awareness = null)
        {
            this.home = home;
            this.awareness = awareness;
        }

        public Vector3 OffsetFrom(Vector3 position, float radius, Collider arenaFloor, float speed = 2, float dwell = 0)
        {
            float safeSpeed = Mathf.Max(.1f, speed);
            if (destination.HasValue && awareness && !awareness.CanReach(position, destination.Value,
                PlanarOffset(position, destination.Value).magnitude / safeSpeed, dwell))
                destination = null;

            if (!destination.HasValue || PlanarOffset(position, destination.Value).sqrMagnitude <= ArrivalDistance * ArrivalDistance)
            {
                destination = null;
                for (int attempt = 0; attempt < 24; attempt++)
                {
                    Vector2 sample = Random.insideUnitCircle * radius;
                    Vector3 point = home + new Vector3(sample.x, 0, sample.y);
                    if (arenaFloor)
                    {
                        Bounds bounds = arenaFloor.TryGetComponent(out Renderer surface) ? surface.bounds : arenaFloor.bounds;
                        point.x = Mathf.Clamp(point.x, bounds.min.x + ArenaInset, bounds.max.x - ArenaInset);
                        point.z = Mathf.Clamp(point.z, bounds.min.z + ArenaInset, bounds.max.z - ArenaInset);
                    }
                    float arrival = PlanarOffset(position, point).magnitude / safeSpeed;
                    if (awareness && !awareness.CanReach(position, point, arrival, dwell)) continue;
                    destination = point;
                    break;
                }
            }
            return destination.HasValue ? PlanarOffset(position, destination.Value) : Vector3.zero;
        }

        public void Clear() => destination = null;
        static Vector3 PlanarOffset(Vector3 from, Vector3 to) => Vector3.ProjectOnPlane(to - from, Vector3.up);
    }
}
