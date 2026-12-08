using UnityEditor;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class BlockingEnemyAuthoring
    {
        public const string SpherePath = "Assets/Prototype/Prefabs/Enemies/BlockingSphere.prefab";
        public const string GatePath = "Assets/Prototype/Prefabs/Level/DefeatGate.prefab";

        public static void Prepare()
        {
            if (!AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Resources/DissolveParticle.mat"))
            {
                var dust = new Material(Shader.Find("MiddleSlash/WorldSignal"));
                dust.SetColor("_BaseColor", Color.white);
                AssetDatabase.CreateAsset(dust, "Assets/Prototype/Resources/DissolveParticle.mat");
            }
            foreach (string type in new[] { "Resistant", "StoneRunner" })
            {
                string path = "Assets/Prototype/Prefabs/Enemies/" + type + ".prefab";
                var root = PrefabUtility.LoadPrefabContents(path);
                AddDissolve(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
                PrefabUtility.UnloadPrefabContents(root);
            }
            if (!AssetDatabase.LoadAssetAtPath<GameObject>(SpherePath)) CreateSphere();
            if (!AssetDatabase.LoadAssetAtPath<GameObject>(GatePath)) CreateGate();
            AssetDatabase.SaveAssets();
        }

        public static void AddDissolve(GameObject root)
        {
            var death = root.GetComponentInChildren<EnemyDissolve>(true);
            if (!death)
            {
                var feedback = new GameObject("Death feedback");
                feedback.transform.SetParent(root.transform, false);
                death = feedback.AddComponent<EnemyDissolve>();
            }
            death.actor = root.GetComponent<DamageableActor>();
            death.fall = root.GetComponent<ArenaFall>();
        }

        static void CreateSphere()
        {
            var root = new GameObject("Blocking sphere");
            var actor = root.AddComponent<DamageableActor>();
            actor.actorId = "blocking-sphere";
            actor.maxHealth = 2;
            var collider = root.AddComponent<SphereCollider>();
            collider.center = Vector3.up * 1.1f;
            collider.radius = 1.1f;
            var fall = root.AddComponent<ArenaFall>();
            fall.actor = actor;
            root.AddComponent<EnemySceneBindings>();
            var visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            visual.name = "Replaceable model";
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = Vector3.up * 1.1f;
            visual.transform.localScale = Vector3.one * 2.2f;
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", new Color(.2f, .4f, .6f));
            AssetDatabase.CreateAsset(material, "Assets/Prototype/Prefabs/Enemies/BlockingSphere.mat");
            var body = visual.GetComponent<Renderer>();
            body.sharedMaterial = material;
            var combat = new GameObject("Combat");
            combat.transform.SetParent(root.transform, false);
            var durability = combat.AddComponent<HitCountDurability>();
            durability.actor = actor;
            durability.requiredHits = 2;
            var feedback = new GameObject("Hit feedback");
            feedback.transform.SetParent(root.transform, false);
            var hit = feedback.AddComponent<TargetHitVisual>();
            hit.actor = actor;
            hit.body = body;
            var numbers = feedback.AddComponent<FloatingDamageNumbers>();
            numbers.actor = actor;
            var outline = root.AddComponent<ChaosOutline>();
            outline.category = OutlineCategory.Enemy;
            AddDissolve(root);
            PrefabUtility.SaveAsPrefabAsset(root, SpherePath);
            Object.DestroyImmediate(root);
        }

        static void CreateGate()
        {
            var root = new GameObject("Defeat gate");
            var gate = root.AddComponent<DefeatGate>();
            gate.barrier = root.AddComponent<BoxCollider>();
            gate.barrier.center = Vector3.up * 2.2f;
            gate.barrier.size = new Vector3(.35f, 4.4f, 6);
            var visual = new GameObject("Gate bars").transform;
            visual.SetParent(root.transform, false);
            gate.visual = visual;
            var material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Prefabs/Learning/LessonStroke.mat");
            for (int i = 0; i < 8; i++)
            {
                var bar = new GameObject("Bar").AddComponent<LineRenderer>();
                bar.transform.SetParent(visual, false);
                bar.sharedMaterial = material;
                bar.useWorldSpace = false;
                bar.widthMultiplier = .06f;
                bar.positionCount = 2;
                float z = Mathf.Lerp(-3, 3, i / 7f);
                bar.SetPosition(0, new Vector3(0, 0, z));
                bar.SetPosition(1, new Vector3(0, 4.4f, z));
                bar.startColor = bar.endColor = new Color(.8f, .45f, 1, .6f);
            }
            PrefabUtility.SaveAsPrefabAsset(root, GatePath);
            Object.DestroyImmediate(root);
        }

        public static DamageableActor Spawn(LevelStage stage, Vector3 point, string id)
        {
            var parent = stage.transform.Find("Actors");
            if (!parent) { parent = new GameObject("Actors").transform; parent.SetParent(stage.transform, false); }
            var root = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(SpherePath), parent);
            root.name = "Blocking sphere - " + id;
            root.transform.position = point;
            var actor = root.GetComponent<DamageableActor>();
            actor.actorId = id;
            root.GetComponent<EnemySceneBindings>().Configure(stage);
            foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
                PrefabUtility.RecordPrefabInstancePropertyModifications(component);
            PrefabUtility.RecordPrefabInstancePropertyModifications(root.transform);
            return actor;
        }

        public static DefeatGate Gate(LevelStage stage, DamageableActor defender, Vector3 point, Vector3 direction)
        {
            var root = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(GatePath), stage.lesson.transform);
            root.name = "Combat gate - " + defender.actorId;
            root.transform.SetPositionAndRotation(point, Quaternion.FromToRotation(Vector3.right, direction));
            var gate = root.GetComponent<DefeatGate>();
            gate.defenders = new[] { defender };
            PrefabUtility.RecordPrefabInstancePropertyModifications(gate);
            PrefabUtility.RecordPrefabInstancePropertyModifications(root.transform);
            return gate;
        }
    }
}
