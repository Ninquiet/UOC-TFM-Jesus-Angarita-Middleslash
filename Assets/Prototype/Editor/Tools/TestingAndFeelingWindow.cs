using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public sealed class TestingAndFeelingWindow : EditorWindow
    {
        Chaos chaos;
        ChaosPresentation presentation;
        ChaosOutlineRegistry outlines;
        [SerializeField] bool keepPlayChanges;
        [SerializeField] bool pendingChanges;
        [SerializeField] float fullChaosSeconds;
        [SerializeField] float glassThreshold;
        [SerializeField] float outlineThreshold;
        [SerializeField] float outlineColorSpeed = 1;
        [SerializeField] float lensThreshold;

        [MenuItem("TFM/Testing & Feeling")]
        public static void Open() => GetWindow<TestingAndFeelingWindow>("Testing & Feeling");

        void OnEnable()
        {
            minSize = new Vector2(600, 460);
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            EditorApplication.hierarchyChanged += FindTargets;
            FindTargets();
        }

        void OnDisable()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.hierarchyChanged -= FindTargets;
        }

        void FindTargets()
        {
            chaos = FindFirstObjectByType<Chaos>(FindObjectsInactive.Include);
            presentation = FindFirstObjectByType<ChaosPresentation>(FindObjectsInactive.Include);
            outlines = FindFirstObjectByType<ChaosOutlineRegistry>(FindObjectsInactive.Include);
            Repaint();
        }

        void OnInspectorUpdate() => Repaint();

        void OnGUI()
        {
            float previousWidth = EditorGUIUtility.labelWidth;
            EditorGUIUtility.labelWidth = 235;
            try { DrawControls(); }
            finally { EditorGUIUtility.labelWidth = previousWidth; }
        }

        void DrawControls()
        {
            if (!chaos || !presentation || !outlines)
            {
                EditorGUILayout.HelpBox("Abre una escena con Chaos, su presentación y sus outlines.", MessageType.Info);
                if (GUILayout.Button("Buscar en la escena")) FindTargets();
                return;
            }

            EditorGUILayout.LabelField("Chaos", EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            float seconds = EditorGUILayout.Slider("Segundos hasta 100%", 1 / Mathf.Max(.0001f, chaos.growthPerSecond), 5, 180);
            float glass = EditorGUILayout.Slider("Inicio del vidrio (%)", presentation.fracturesStartAt * 100, 0, 95) / 100;
            float colors = EditorGUILayout.Slider("Color máximo del outline (%)", outlines.fullColorChaosAt * 100, 10, 100) / 100;
            float colorSpeed = EditorGUILayout.Slider(new GUIContent("Velocidad de colores (x)", "0 congela la variación de tonos; 1 es la velocidad actual; valores mayores cambian más rápido."), outlines.colorChangeSpeed, 0, 5);
            float lens = EditorGUILayout.Slider("Inicio ojo de pescado (%)", presentation.fisheyeStartAt * 100, 0, 95) / 100;
            if (EditorGUI.EndChangeCheck())
            {
                fullChaosSeconds = seconds;
                glassThreshold = glass;
                outlineThreshold = colors;
                outlineColorSpeed = colorSpeed;
                lensThreshold = lens;
                ApplySettings();
                pendingChanges = Application.isPlaying && keepPlayChanges;
            }

            EditorGUILayout.Space();
            bool preserve = EditorGUILayout.ToggleLeft("Conservar ajustes al salir de Play", keepPlayChanges);
            if (preserve != keepPlayChanges)
            {
                keepPlayChanges = preserve;
                pendingChanges = Application.isPlaying && preserve;
                CaptureSettings();
            }
            EditorGUILayout.HelpBox(Application.isPlaying && !keepPlayChanges
                ? "Los cambios son temporales. Activa la opción anterior para conservarlos."
                : "Los ajustes se guardan en la escena al guardarla normalmente.", MessageType.Info);

            float duration = 1 / Mathf.Max(.0001f, chaos.growthPerSecond);
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Desde Chaos 0, sin completar Calm", EditorStyles.boldLabel);
            DrawDuration("Chaos completo", duration, 1);
            DrawDuration("Empieza el vidrio", duration, presentation.fracturesStartAt);
            DrawDuration("Color máximo del outline", duration, outlines.fullColorChaosAt);
            DrawDuration("Empieza ojo de pescado", duration, presentation.fisheyeStartAt);
            EditorGUILayout.HelpBox("El vidrio aparece gradualmente después del umbral. Calm completo y la muerte reinician Chaos; las transiciones pausan su carga.", MessageType.None);

            if (Application.isPlaying)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Chaos actual", $"{chaos.Progress:P0}");
                EditorGUILayout.LabelField("Carga actual", $"{chaos.EffectiveGrowthPerSecond * 100:F2}% / s");
            }
        }

        void DrawDuration(string label, float duration, float fraction)
        {
            float normal = duration * fraction;
            string focused = chaos.focusedGrowthMultiplier > 0
                ? $"{normal / chaos.focusedGrowthMultiplier:F1} s con Focus" : "sin avance con Focus";
            EditorGUILayout.LabelField(label, $"{normal:F1} s normal · {focused}");
        }

        void CaptureSettings()
        {
            fullChaosSeconds = 1 / Mathf.Max(.0001f, chaos.growthPerSecond);
            glassThreshold = presentation.fracturesStartAt;
            outlineThreshold = outlines.fullColorChaosAt;
            outlineColorSpeed = outlines.colorChangeSpeed;
            lensThreshold = presentation.fisheyeStartAt;
        }

        public void ApplySettings()
        {
            Undo.RecordObjects(new Object[] { chaos, presentation, outlines }, "Ajustar Chaos");
            chaos.growthPerSecond = 1 / Mathf.Max(5, fullChaosSeconds);
            presentation.fracturesStartAt = glassThreshold;
            presentation.fisheyeStartAt = lensThreshold;
            outlines.fullColorChaosAt = outlineThreshold;
            outlines.colorChangeSpeed = outlineColorSpeed;
            if (Application.isPlaying) return;
            foreach (var target in new Object[] { chaos, presentation, outlines })
                EditorUtility.SetDirty(target);
            EditorSceneManager.MarkSceneDirty(chaos.gameObject.scene);
        }

        void OnPlayModeChanged(PlayModeStateChange state)
        {
            FindTargets();
            if (state != PlayModeStateChange.EnteredEditMode || !pendingChanges) return;
            if (chaos && presentation && outlines) ApplySettings();
            pendingChanges = false;
        }
    }
}
