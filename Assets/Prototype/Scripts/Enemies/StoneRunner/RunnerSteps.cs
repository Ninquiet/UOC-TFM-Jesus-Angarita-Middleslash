using UnityEngine;

namespace Aberracion
{
    internal sealed class RunnerSteps
    {
        readonly Transform body;
        readonly CapsuleTravel travel;
        readonly float turnSpeed;
        public float Speed { get; private set; }

        public RunnerSteps(CapsuleCollider capsule, float degreesPerSecond)
        {
            body = capsule.transform;
            travel = new CapsuleTravel(capsule);
            turnSpeed = degreesPerSecond;
        }

        public void Rest() => Speed = 0;

        public float Advance(Vector3 direction, float step, float speed, float delta)
        {
            float allowed = travel.Limit(body.position, direction, step);
            Take(direction, allowed, speed * (step > 0 ? allowed / step : 0), delta);
            return allowed;
        }

        public void Flee(Vector3 threat, float step, float delta)
        {
            Vector3 away = threat.sqrMagnitude > .001f ? -threat.normalized : body.forward;
            Vector3 direction = away;
            float allowed = travel.Limit(body.position, direction, step);
            if (allowed < step)
            {
                Vector3 side = Vector3.Cross(Vector3.up, away);
                float left = travel.Limit(body.position, side, step);
                float right = travel.Limit(body.position, -side, step);
                if (Mathf.Max(left, right) > allowed)
                {
                    direction = left >= right ? side : -side;
                    allowed = Mathf.Max(left, right);
                }
            }
            Take(direction, allowed, delta > 0 ? allowed / delta : 0, delta);
        }

        void Take(Vector3 direction, float distance, float speed, float delta)
        {
            body.position += direction * distance;
            Speed = speed;
            Face(direction, delta);
        }

        public void Face(Vector3 direction, float delta)
        {
            if (direction.sqrMagnitude > .001f)
                body.rotation = Quaternion.RotateTowards(body.rotation, Quaternion.LookRotation(direction), turnSpeed * delta);
        }
    }
}
