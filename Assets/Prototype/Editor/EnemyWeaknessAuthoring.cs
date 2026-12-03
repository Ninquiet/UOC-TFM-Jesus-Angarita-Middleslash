using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class EnemyWeaknessAuthoring
    {
        public static void Apply()
        {
            const string meshPath = "Assets/Prototype/Prefabs/Enemies/WeaknessDrop.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if (!mesh)
            {
                mesh = new Mesh { name = "Weakness drop" };
                mesh.vertices = new[] { new Vector3(0,-.02f,0), new Vector3(0,.32f,0),
                    new Vector3(.19f,.02f,0), new Vector3(.18f,-.13f,0), new Vector3(.1f,-.22f,0),
                    new Vector3(0,-.25f,0), new Vector3(-.1f,-.22f,0), new Vector3(-.18f,-.13f,0),
                    new Vector3(-.19f,.02f,0) };
                var triangles = new int[48];
                for (int i = 0; i < 8; i++)
                {
                    int next = (i + 1) % 8 + 1;
                    int index = i * 6;
                    triangles[index] = 0; triangles[index + 1] = i + 1; triangles[index + 2] = next;
                    triangles[index + 3] = 0; triangles[index + 4] = next; triangles[index + 5] = i + 1;
                }
                mesh.triangles = triangles;
                mesh.RecalculateNormals(); mesh.RecalculateBounds();
                AssetDatabase.CreateAsset(mesh, meshPath);
            }
            const string materialPath = "Assets/Prototype/Prefabs/Enemies/WeaknessDrop.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (!material)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                material.SetColor("_BaseColor", new Color(.15f, .85f, 1));
                AssetDatabase.CreateAsset(material, materialPath);
            }
            foreach (string name in new[] { "Resistant", "StoneRunner" })
            {
                string path = "Assets/Prototype/Prefabs/Enemies/" + name + ".prefab";
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var combat = root.transform.Find("Combat");
                    var weakness = combat.GetComponent<EnemyWeaknessWindow>();
                    if (!weakness) weakness = combat.gameObject.AddComponent<EnemyWeaknessWindow>();
                    weakness.actor = root.GetComponent<DamageableActor>();
                    weakness.reaction = combat.GetComponent<EnemyHitReaction>();
                    weakness.resistant = root.GetComponent<EnemyTaskBrain>();
                    weakness.runner = root.GetComponent<StoneRunner>();
                    var feedback = root.transform.Find("Feedback");
                    var indicator = feedback.GetComponent<EnemyWeaknessIndicator>();
                    if (!indicator) indicator = feedback.gameObject.AddComponent<EnemyWeaknessIndicator>();
                    indicator.weakness = weakness;
                    if (!indicator.drop)
                    {
                        indicator.drop = new GameObject("Weakness drop").transform;
                        indicator.drop.SetParent(feedback, false);
                        indicator.drop.localPosition = new Vector3(.65f, 2.15f, 0);
                        indicator.drop.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
                        indicator.drop.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
                    }
                    indicator.drop.gameObject.SetActive(false);
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            AssetDatabase.SaveAssets();
            var level = Object.FindFirstObjectByType<StageProgression>();
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
            EditorSceneManager.SaveScene(level.gameObject.scene);
        }
    }
}
