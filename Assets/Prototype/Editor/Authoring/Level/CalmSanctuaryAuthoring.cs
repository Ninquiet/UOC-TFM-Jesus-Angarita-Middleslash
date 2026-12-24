using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class CalmSanctuaryAuthoring
    {
        const string Folder = "Assets/Prototype/Prefabs/Learning/";
        const float Radius = 2;
        const float GroundExtent = 1.7f;

        public static CalmLessonGuidance Create(StageLesson lesson, Calm calm, CharacterActionStateMachine player)
        {
            var guidance = lesson.GetComponentInChildren<CalmLessonGuidance>(true);
            if (!guidance)
            {
                guidance = new GameObject("Calm guidance").AddComponent<CalmLessonGuidance>();
                guidance.transform.SetParent(lesson.transform, false);
            }
            Vector3 center = lesson.stage.collapseArea.center;
            guidance.transform.position = new Vector3(center.x, .07f, center.z);
            guidance.lesson = lesson;
            guidance.calm = calm;
            guidance.player = player.transform;
            guidance.radius = Radius;
            lesson.sanctuary = guidance;
            RemoveOldCircle(lesson);
            guidance.exitSignals = Signals(lesson).Where(signal => signal.kind == LessonSignalKind.Direction).ToArray();
            guidance.ground = Shape(guidance.transform, "Calm ground", PrimitiveType.Quad, "CalmGround");
            guidance.ground.transform.localRotation = Quaternion.Euler(90, 0, 0);
            guidance.ground.transform.localScale = Vector3.one * Radius * 2 * GroundExtent;
            guidance.lightShaft = Shape(guidance.transform, "Calm light", PrimitiveType.Cylinder, "CalmLight");
            guidance.lightShaft.transform.localPosition = Vector3.up * 1.5f;
            guidance.lightShaft.transform.localScale = new Vector3(Radius * 2, 1.5f, Radius * 2);
            guidance.silhouette = Silhouette(guidance.transform, player);
            guidance.figure = Orbit(lesson, guidance.transform);
            EditorUtility.SetDirty(lesson);
            return guidance;
        }

        static LessonSignal[] Signals(StageLesson lesson) =>
            Object.FindObjectsByType<LessonSignal>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(signal => signal.lesson == lesson).ToArray();

        static void RemoveOldCircle(StageLesson lesson)
        {
            foreach (var signal in Signals(lesson))
                if (signal.kind == LessonSignalKind.Breath) Undo.DestroyObjectImmediate(signal.gameObject);
        }

        static Renderer Shape(Transform parent, string name, PrimitiveType type, string shader)
        {
            var existing = parent.Find(name);
            if (existing) return existing.GetComponent<Renderer>();
            var shape = GameObject.CreatePrimitive(type);
            shape.name = name;
            Object.DestroyImmediate(shape.GetComponent<Collider>());
            shape.transform.SetParent(parent, false);
            var renderer = shape.GetComponent<Renderer>();
            renderer.sharedMaterial = Material(shader);
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return renderer;
        }

        static Material Material(string name)
        {
            string path = Folder + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material) return material;
            material = new Material(Shader.Find("MiddleSlash/" + name));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        static Material SilhouetteMaterial()
        {
            const string path = Folder + "CalmSilhouette.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material) return material;
            material = new Material(AssetDatabase.LoadAssetAtPath<Material>(Folder + "LessonGhost.mat"));
            material.SetColor("_BaseColor", new Color(.8f, .98f, 1, .7f));
            material.SetFloat("_ZWrite", 1);
            material.renderQueue = 3002;
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        static Transform Silhouette(Transform parent, CharacterActionStateMachine player)
        {
            var existing = parent.GetComponentInChildren<IdleSilhouette>(true);
            if (existing) return existing.transform;
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "JumpDemonstration.prefab").GetComponent<JumpDemonstration>();
            var root = new GameObject("Calm silhouette").transform;
            root.SetParent(parent, false);
            root.localRotation = Quaternion.Euler(0, 180, 0);
            var body = Object.Instantiate(source.visual.gameObject, root);
            body.name = "Body";
            body.SetActive(true);
            var glow = SilhouetteMaterial();
            foreach (var renderer in body.GetComponentsInChildren<Renderer>(true))
                renderer.sharedMaterials = Enumerable.Repeat(glow, renderer.sharedMaterials.Length).ToArray();
            var pose = root.gameObject.AddComponent<IdleSilhouette>();
            pose.animator = body.GetComponentInChildren<Animator>(true);
            pose.pose = player.GetComponentInChildren<CharacterRigAnimation>(true).defensiveIdle;
            return root;
        }

        static Transform Orbit(StageLesson lesson, Transform sanctuary)
        {
            var clock = lesson.GetComponentInChildren<EncounterClockVisual>(true);
            clock.transform.position = sanctuary.position + Vector3.up * .55f;
            clock.degreesPerSecond = 45;
            for (int i = 0; i < clock.rotor.childCount; i++)
            {
                float angle = i * Mathf.PI * 2 / clock.rotor.childCount;
                var crystal = clock.rotor.GetChild(i);
                crystal.localPosition = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * (Radius + .15f);
                crystal.localScale = new Vector3(.13f, .42f, .13f);
            }
            EditorUtility.SetDirty(clock);
            return clock.transform;
        }
    }
}
