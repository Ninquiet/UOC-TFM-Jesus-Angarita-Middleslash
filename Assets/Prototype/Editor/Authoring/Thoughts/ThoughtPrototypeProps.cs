using UnityEditor;
using UnityEngine;
using Aberracion.Thoughts;

namespace Aberracion.Editor
{
    public static class ThoughtPrototypeProps
    {
        public static ThoughtInspectable Create(Transform parent, ThoughtSession session,
            ThoughtActionDefinition observe, ThoughtActionDefinition inspiration, Transform player)
        {
            string path = ThoughtPrototypeAssets.Folder + "ThoughtBeacon.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!prefab)
            {
                var root = new GameObject("Thought beacon");
                var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                material.SetColor("_BaseColor", new Color(.12f, .65f, .78f));
                AssetDatabase.CreateAsset(material, ThoughtPrototypeAssets.Folder + "Beacon.mat");
                var mesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
                mesh.name = "Beacon visual";
                mesh.transform.SetParent(root.transform, false);
                mesh.transform.localPosition = Vector3.up;
                mesh.transform.localScale = new Vector3(.8f, 2, .8f);
                mesh.transform.localRotation = Quaternion.Euler(0, 25, 0);
                mesh.GetComponent<Renderer>().sharedMaterial = material;
                var signal = Marker(root.transform);
                root.AddComponent<ThoughtInspectable>().indicator = signal;
                PrefabUtility.SaveAsPrefabAsset(root, path);
                Object.DestroyImmediate(root);
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            }
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.transform.position = new Vector3(-6, .05f, -2);
            var target = instance.GetComponent<ThoughtInspectable>();
            target.session = session;
            target.label = "Un movimiento que podrías intentar";
            target.inspiration = ThoughtPrototypeAssets.Emitter(instance, session, inspiration, 3);
            var proximity = instance.AddComponent<ProximityThoughtStimulus>();
            proximity.observer = player;
            proximity.emitter = ThoughtPrototypeAssets.Emitter(instance, session, observe, 5);
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
            return target;
        }
        public static ThoughtObservationMarker Marker(Transform parent)
        {
            var root = new GameObject("Observation ring");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = Vector3.up * .08f;
            var stroke = root.AddComponent<LineRenderer>();
            stroke.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Prefabs/Learning/LessonStroke.mat");
            stroke.widthMultiplier = .055f;
            return root.AddComponent<ThoughtObservationMarker>();
        }
    }
}
