using UnityEngine;

namespace Aberracion
{
    [DefaultExecutionOrder(120)]
    public sealed class SwordCutVfx : MonoBehaviour
    {
        [Min(0)] public float trailDuration = .14f;
        [Min(0)] public float impactDuration = .24f;
        public Color color = new Color(.45f, .9f, 1f, 1f);

        MeleeAttack attack;
        CharacterActionStateMachine actions;
        RigSwordAttachment sword;
        TrailRenderer trail;
        Material material;
        bool striking;

        void Awake()
        {
            attack = GetComponent<MeleeAttack>();
            actions = GetComponentInParent<CharacterActionStateMachine>();
            sword = actions.GetComponentInChildren<RigSwordAttachment>();
            material = new Material(Resources.Load<Shader>("SwordCut"));
            var tip = new GameObject("Sword trail");
            tip.transform.SetParent(sword.weapon, false);
            var blade=sword.weapon.Find("Greatsword").GetComponent<MeshFilter>();
            tip.transform.position=blade.transform.TransformPoint(blade.sharedMesh.bounds.center+
                Vector3.forward*blade.sharedMesh.bounds.extents.z);
            trail = tip.AddComponent<TrailRenderer>();
            trail.sharedMaterial = material;
            trail.time = trailDuration;
            trail.minVertexDistance = .035f;
            trail.widthMultiplier = .22f;
            trail.widthCurve = AnimationCurve.EaseInOut(0, 1, 1, 0);
            trail.startColor = color;
            trail.endColor = new Color(color.r, color.g, color.b, 0);
            trail.numCapVertices = 4;
            trail.emitting = false;
        }

        void OnEnable() => attack.Hit += Impact;

        void OnDisable()
        {
            attack.Hit -= Impact;
            trail.emitting = false;
            trail.Clear();
            striking = false;
        }

        void OnDestroy()
        {
            if (trail)
                Destroy(trail.gameObject);
            Destroy(material);
        }

        void LateUpdate()
        {
            bool active = actions.Phase == CharacterActionPhase.Strike;
            if (active && !striking)
                trail.Clear();
            trail.emitting = active;
            striking = active;
        }

        void Impact(DamageableActor target, float damage)
        {
            var body = target.GetComponent<Collider>();
            Vector3 point = body ? body.ClosestPoint(actions.transform.position + Vector3.up) :
                target.transform.position + Vector3.up * .6f;
            Vector3 axis = actions.MoveIndex == 1 ? actions.transform.right :
                (actions.transform.right * .45f + Vector3.up).normalized;
            var mark = new GameObject("Impact cut");
            mark.transform.position = point;
            var line = mark.AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.positionCount = 3;
            line.SetPositions(new[] { point - axis * .65f, point, point + axis * .65f });
            line.widthMultiplier = .12f;
            line.widthCurve = new AnimationCurve(new Keyframe(0, 0), new Keyframe(.5f, 1), new Keyframe(1, 0));
            line.numCapVertices = 4;
            mark.AddComponent<CutAfterimage>().Initialize(line, color, impactDuration);
        }
    }
}
