using UnityEditor;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class LearningVisualAuthoring
    {
        const string Folder = "Assets/Prototype/Prefabs/Learning/";
        static Material ink;
        static Material ghost;
        static Material strokeInk;

        public static void PrepareAssets(CharacterActionStateMachine player)
        {
            if (!AssetDatabase.IsValidFolder(Folder.TrimEnd('/')))
                AssetDatabase.CreateFolder("Assets/Prototype/Prefabs", "Learning");
            ink = Material("LessonInk", new Color(.4f, .9f, 1, .75f));
            ghost = Material("LessonGhost", new Color(.4f, .95f, 1, .24f));
            strokeInk = Material("LessonStroke", Color.white);
            var signal = new GameObject("Learning signal");
            var stroke = signal.AddComponent<LineRenderer>();
            stroke.sharedMaterial = strokeInk;
            stroke.widthMultiplier = .045f;
            stroke.numCornerVertices = 4;
            stroke.numCapVertices = 4;
            var cue = signal.AddComponent<LessonSignal>();
            cue.stroke = stroke;
            cue.RefreshGeometry();
            PrefabUtility.SaveAsPrefabAsset(signal, Folder + "LessonSignal.prefab");
            Object.DestroyImmediate(signal);
            CreateGhostPrefab(player);
        }

        static Material Material(string name, Color color)
        {
            string path = Folder + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material) return material;
            material = new Material(Shader.Find(name == "LessonStroke" ? "MiddleSlash/WorldSignal" : "Universal Render Pipeline/Unlit"));
            material.SetColor("_BaseColor", color);
            if (name != "LessonStroke")
            {
                material.SetFloat("_Surface", 1);
                material.SetFloat("_ZWrite", 0);
                material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }
            material.renderQueue = 3000;
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        public static void Signal(StageLesson lesson, LessonSignalKind kind, Vector3 position, float radius, Vector3 heading = default)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "LessonSignal.prefab");
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            var tile = LearningLevelGeometry.FindTile(lesson.stage.progression.arena, position);
            instance.transform.SetParent(tile ? tile.transform : lesson.transform, true);
            instance.transform.position = position;
            if (heading.sqrMagnitude > .01f) instance.transform.rotation = Quaternion.LookRotation(heading);
            var signal = instance.GetComponent<LessonSignal>();
            signal.lesson = lesson;
            signal.kind = kind;
            signal.radius = radius;
            signal.RefreshGeometry();
            PrefabUtility.RecordPrefabInstancePropertyModifications(signal);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
            PrefabUtility.RecordPrefabInstancePropertyModifications(signal.stroke);
        }

        public static void CreateSignals(StageLesson lesson)
        {
            Vector3 center = lesson.stage.collapseArea.center + Vector3.up * .38f;
            if (lesson.kind == StageLessonKind.Traversal)
            {
                foreach (var point in new[] { new Vector3(-5, .08f, -3), new Vector3(-3, .08f, -3),
                    new Vector3(1, .08f, -3), new Vector3(3, .08f, -3), new Vector3(5, .08f, -1), new Vector3(7, .08f, 1) })
                    Signal(lesson, LessonSignalKind.Direction, point, .7f, Vector3.right);
                return;
            }
            Signal(lesson, lesson.kind == StageLessonKind.Calm ? LessonSignalKind.Breath : LessonSignalKind.Target,
                center + Vector3.back * 3, lesson.kind == StageLessonKind.Calm ? 2 : .7f);
            for (int i = 0; i < 3; i++)
                Signal(lesson, LessonSignalKind.Direction, center + new Vector3(3 + i * 2, 0, 1), .6f, Vector3.right);
        }

        static void CreateGhostPrefab(CharacterActionStateMachine player)
        {
            var root = new GameObject("Jump demonstration");
            var source = player.GetComponentInChildren<CharacterRigAnimation>().animator;
            var modelAsset = PrefabUtility.GetCorrespondingObjectFromSource(source.gameObject);
            if (!modelAsset) throw new System.InvalidOperationException("The player model must be a prefab instance.");
            var normalization = new GameObject("Visual scale").transform;
            normalization.SetParent(root.transform, false);
            normalization.localScale = source.transform.lossyScale;
            var model = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset, normalization);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;
            foreach (var renderer in model.GetComponentsInChildren<Renderer>())
            {
                var materials = new Material[renderer.sharedMaterials.Length];
                for (int i = 0; i < materials.Length; i++) materials[i] = ghost;
                renderer.sharedMaterials = materials;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            var demo = root.AddComponent<JumpDemonstration>();
            demo.visual = normalization;
            demo.animator = model.GetComponentInChildren<Animator>();
            PrefabUtility.SaveAsPrefabAsset(root, Folder + "JumpDemonstration.prefab");
            Object.DestroyImmediate(root);
        }

        public static void CreateJumpGhost(StageLesson lesson, CharacterActionStateMachine player)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(
                AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "JumpDemonstration.prefab"), lesson.transform);
            var demo = instance.GetComponent<JumpDemonstration>();
            demo.lesson = lesson;
            demo.launch = new Vector3(-3, .05f, -3);
            demo.landing = new Vector3(1, .05f, -3);
            instance.transform.position = demo.launch;
            PrefabUtility.RecordPrefabInstancePropertyModifications(demo);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
        }

        public static void CreateClock(StageLesson lesson)
        {
            var root = new GameObject("Calm time sculpture");
            root.transform.SetParent(lesson.transform, false);
            root.transform.position = lesson.stage.collapseArea.center + new Vector3(-3, 1.5f, 0);
            var rotor = new GameObject("Orbit").transform;
            rotor.SetParent(root.transform, false);
            for (int i = 0; i < 3; i++)
            {
                var crystal = GameObject.CreatePrimitive(PrimitiveType.Cube);
                crystal.name = "Clock crystal";
                Object.DestroyImmediate(crystal.GetComponent<Collider>());
                crystal.transform.SetParent(rotor, false);
                float angle = i * Mathf.PI * 2 / 3;
                crystal.transform.localPosition = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * 1.2f;
                crystal.transform.localScale = new Vector3(.2f, .8f, .2f);
                crystal.transform.localRotation = Quaternion.Euler(0, 45, 20);
                crystal.GetComponent<Renderer>().sharedMaterial = ink;
            }
            var clock = root.AddComponent<EncounterClockVisual>();
            clock.lesson = lesson;
            clock.rotor = rotor;
        }
    }
}
