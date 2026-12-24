using UnityEditor;
using UnityEngine;
using Aberracion.Thoughts;

namespace Aberracion.Editor
{
    public static class ThoughtPrototypeAssets
    {
        public const string Folder = "Assets/Prototype/Thoughts/";
        public static ThoughtSettings Settings()
        {
            var settings = AssetDatabase.LoadAssetAtPath<ThoughtSettings>(Folder + "ThoughtSettings.asset");
            if (settings) return settings;
            settings = ScriptableObject.CreateInstance<ThoughtSettings>();
            AssetDatabase.CreateAsset(settings, Folder + "ThoughtSettings.asset");
            return settings;
        }
        public static ThoughtActionDefinition Action(ThoughtActionKind kind, ThoughtCategory category, string label, Color color)
        {
            string path = Folder + kind + ".asset";
            var definition = AssetDatabase.LoadAssetAtPath<ThoughtActionDefinition>(path);
            if (definition) return definition;
            definition = ScriptableObject.CreateInstance<ThoughtActionDefinition>();
            definition.action = kind;
            definition.label = label;
            definition.color = color;
            definition.category = category;
            AssetDatabase.CreateAsset(definition, path);
            return definition;
        }
        public static ThoughtSceneBindings Systems(ThoughtSettings settings, ThoughtActionDefinition[] definitions)
        {
            var root = new GameObject("Thought systems");
            var bindings = root.AddComponent<ThoughtSceneBindings>();
            var session = Child(root, "Inventory and energy").AddComponent<ThoughtSession>();
            session.settings = settings;
            session.growth = Child(root, "Growth").AddComponent<ThoughtGrowth>();
            session.startingActions = definitions;
            var executor = Child(root, "Action execution").AddComponent<ThoughtActionExecutor>();
            var observation = executor.gameObject.AddComponent<ThoughtObservation>();
            executor.observation = observation;
            session.executor = executor;
            var interaction = Child(root, "Pointer interaction").AddComponent<ThoughtInteraction>();
            interaction.session = session;
            var view = Child(root, "Radial presentation").AddComponent<ThoughtWheelView>();
            view.session = session;
            view.interaction = interaction;
            var notebook = Child(root, "Notebook presentation").AddComponent<ThoughtNotebookView>();
            notebook.session = session;
            notebook.interaction = interaction;
            view.notebook = notebook;
            SheatheStimulus(root, session);
            bindings.session = session;
            bindings.executor = executor;
            bindings.observation = observation;
            bindings.interaction = interaction;
            PrefabUtility.SaveAsPrefabAssetAndConnect(root, Folder + "ThoughtSystems.prefab", InteractionMode.AutomatedAction);
            return bindings;
        }
        static void SheatheStimulus(GameObject root, ThoughtSession session)
        {
            var stimulus = Child(root, "Sheathe stimulus").AddComponent<SheatheThoughtStimulus>();
            var emitter = stimulus.gameObject.AddComponent<ThoughtEmitter>();
            emitter.session = session;
            emitter.definition = Action(ThoughtActionKind.Sheathe, ThoughtCategory.Movement, "Enfundar", new Color(.25f, .65f, 1));
            emitter.maximumOwned = 1;
            emitter.cooldown = .1f;
            stimulus.session = session;
            stimulus.emitter = emitter;
        }
        static GameObject Child(GameObject parent, string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent.transform, false);
            return child;
        }
        public static ThoughtEmitter Emitter(GameObject root, ThoughtSession session, ThoughtActionDefinition action, float cooldown)
        {
            var child = new GameObject(action.label + " stimulus");
            child.transform.SetParent(root.transform, false);
            var emitter = child.AddComponent<ThoughtEmitter>();
            emitter.session = session;
            emitter.definition = action;
            emitter.cooldown = cooldown;
            return emitter;
        }
    }
}
