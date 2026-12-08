using System.Collections.Generic;
using UnityEngine;

namespace Aberracion
{
    [DefaultExecutionOrder(150)]
    public sealed class EnemyDissolve : MonoBehaviour
    {
        public DamageableActor actor;
        public ArenaFall fall;
        [Min(.1f)] public float duration = .85f;
        public float Progress { get; private set; }
        public bool IsDissolving { get; private set; }
        public bool HasVanished => Progress >= 1;
        Renderer[] bodies;
        Material[][] originals;
        Material[][] dissolved;
        bool[] visibility;
        Collider[] colliders;
        bool[] collisionStates;
        MaterialPropertyBlock properties;
        ChaosOutline outline;
        ParticleSystem burst;
        static readonly int Amount = Shader.PropertyToID("_Dissolve");

        void Awake()
        {
            var key = actor.GetComponentInChildren<EnemyKey>(true);
            var weakness = actor.GetComponentInChildren<EnemyWeaknessIndicator>(true);
            var stun = actor.GetComponentInChildren<EnemyStunIndicator>(true);
            var renderers = new List<Renderer>();
            foreach (var renderer in actor.GetComponentsInChildren<Renderer>(true))
                if ((renderer is MeshRenderer || renderer is SkinnedMeshRenderer) && !renderer.GetComponent<TextMesh>() &&
                    (!key || !renderer.transform.IsChildOf(key.marker)) &&
                    (!weakness || !renderer.transform.IsChildOf(weakness.drop)) &&
                    (!stun || !renderer.transform.IsChildOf(stun.symbol))) renderers.Add(renderer);
            bodies = renderers.ToArray();
            originals = new Material[bodies.Length][];
            dissolved = new Material[bodies.Length][];
            visibility = new bool[bodies.Length];
            var shader = Resources.Load<Shader>("EnemyDissolve");
            for (int i = 0; i < bodies.Length; i++)
            {
                visibility[i] = bodies[i].enabled;
                originals[i] = bodies[i].sharedMaterials;
                dissolved[i] = new Material[originals[i].Length];
                for (int j = 0; j < originals[i].Length; j++) dissolved[i][j] = CreateMaterial(originals[i][j], shader);
            }
            colliders = actor.GetComponentsInChildren<Collider>(true);
            collisionStates = new bool[colliders.Length];
            for (int i = 0; i < colliders.Length; i++) collisionStates[i] = colliders[i].enabled;
            outline = actor.GetComponentInChildren<ChaosOutline>(true);
            properties = new MaterialPropertyBlock();
        }

        static Material CreateMaterial(Material source, Shader shader)
        {
            var material = new Material(shader);
            if (!source) return material;
            material.SetTexture("_BaseMap", source.HasProperty("_BaseMap") ? source.GetTexture("_BaseMap") : source.mainTexture);
            material.SetColor("_BaseColor", source.HasProperty("_BaseColor") ? source.GetColor("_BaseColor") : Color.white);
            bool clipped = source.IsKeywordEnabled("_ALPHATEST_ON") || source.shader.name == "MiddleSlash/PropVertexLit";
            material.SetFloat("_Cutoff", clipped && source.HasProperty("_Cutoff") ? source.GetFloat("_Cutoff") : 0);
            return material;
        }

        void OnEnable()
        {
            actor.Damaged += OnDamage;
            actor.Restored += Restore;
        }

        void OnDisable()
        {
            actor.Damaged -= OnDamage;
            actor.Restored -= Restore;
            Restore();
        }

        void OnDamage(float amount)
        {
            if (actor.IsAlive || (fall && fall.IsFalling) || IsDissolving) return;
            IsDissolving = true;
            Progress = 0;
            Bounds bounds = new Bounds(actor.transform.position + Vector3.up, Vector3.one * .1f);
            for (int i = 0; i < bodies.Length; i++)
            {
                if (bodies[i].gameObject.activeInHierarchy && visibility[i]) bounds.Encapsulate(bodies[i].bounds);
                bodies[i].SetPropertyBlock(null);
                bodies[i].sharedMaterials = dissolved[i];
            }
            foreach (var collider in colliders) collider.enabled = false;
            burst = DissolveBurst.Play(bounds);
        }

        void Update() => Tick(Time.deltaTime);

        public void Tick(float delta)
        {
            if (!IsDissolving) return;
            Progress = Mathf.Clamp01(Progress + delta / duration);
            if (outline) outline.Visibility = 1 - Progress;
            foreach (var body in bodies)
            {
                body.GetPropertyBlock(properties);
                properties.SetFloat(Amount, Mathf.SmoothStep(0, 1, Progress));
                body.SetPropertyBlock(properties);
                if (Progress >= 1) body.enabled = false;
            }
            if (Progress >= 1) IsDissolving = false;
        }

        void Restore()
        {
            IsDissolving = false;
            Progress = 0;
            if (burst) Destroy(burst.gameObject);
            if (bodies == null) return;
            for (int i = 0; i < bodies.Length; i++)
            {
                bodies[i].sharedMaterials = originals[i];
                bodies[i].SetPropertyBlock(null);
                bodies[i].enabled = visibility[i];
            }
            for (int i = 0; i < colliders.Length; i++) colliders[i].enabled = collisionStates[i];
            if (outline) outline.Visibility = 1;
        }

        void OnDestroy()
        {
            if (dissolved == null) return;
            foreach (var row in dissolved) foreach (var material in row) if (material) Destroy(material);
        }
    }
}
