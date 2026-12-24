using UnityEngine;

namespace Aberracion
{
    [DefaultExecutionOrder(120)]
    public sealed class SwordCutVfx : MonoBehaviour
    {
        [Min(0)] public float slashDuration = .24f;
        [Min(0)] public float impactDuration = .24f;
        public Color color = new Color(.45f, .9f, 1f, 1f);

        MeleeAttack attack;
        CharacterActionStateMachine actions;
        SwordSlashVisual slash;
        Material material;

        void Awake()
        {
            attack = GetComponent<MeleeAttack>();
            actions = GetComponentInParent<CharacterActionStateMachine>();
            material = new Material(Resources.Load<Shader>("SwordCut"));
            slash = SwordSlashVisual.Create(color);
        }

        void OnEnable() => attack.Hit += Impact;

        void OnDisable()
        {
            attack.Hit -= Impact;
            if (slash) slash.Hide();
        }

        void OnDestroy()
        {
            if (slash) Destroy(slash.gameObject);
            Destroy(material);
        }

        void LateUpdate()
        {
            var arc = attack.CurrentArc;
            if (actions.Phase == CharacterActionPhase.Strike && arc != null)
                slash.Follow(arc, actions.transform, AttackMotion.Progress(actions.PhaseProgress), slashDuration);
            else
                slash.Release(Time.deltaTime);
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
