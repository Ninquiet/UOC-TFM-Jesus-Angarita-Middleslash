using UnityEditor;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class EnemyStunAuthoring
    {
        const string Folder = "Assets/Prototype/Prefabs/Enemies/";
        public static void Apply()
        {
            var spiral = AssetDatabase.LoadAssetAtPath<Mesh>(Folder + "StunSpiral.asset");
            if (!spiral) spiral = Spiral();
            var star = AssetDatabase.LoadAssetAtPath<Mesh>(Folder + "StunStar.asset");
            if (!star) star = Star();
            var material = AssetDatabase.LoadAssetAtPath<Material>(Folder + "StunSymbol.mat");
            if (!material)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                material.SetColor("_BaseColor", new Color(1, .85f, .12f));
                AssetDatabase.CreateAsset(material, Folder + "StunSymbol.mat");
            }
            foreach (string name in new[] { "Resistant", "StoneRunner" })
            {
                string path = Folder + name + ".prefab";
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var feedback = root.transform.Find("Feedback");
                    var indicator = feedback.GetComponent<EnemyStunIndicator>();
                    if (!indicator) indicator = feedback.gameObject.AddComponent<EnemyStunIndicator>();
                    indicator.actor = root.GetComponent<DamageableActor>();
                    indicator.reaction = root.GetComponentInChildren<EnemyHitReaction>(true);
                    if (!indicator.symbol)
                    {
                        indicator.symbol = new GameObject("Stun symbol").transform;
                        indicator.symbol.SetParent(feedback, false);
                        indicator.symbol.localPosition = new Vector3(-.65f, 2.2f, 0);
                        indicator.spiral = Visual("Spiral", indicator.symbol, spiral, material);
                        indicator.stars = new[] { Visual("Star 1", indicator.symbol, star, material),
                            Visual("Star 2", indicator.symbol, star, material) };
                    }
                    indicator.symbol.gameObject.SetActive(false);
                    PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            AssetDatabase.SaveAssets();
        }
        static Transform Visual(string name, Transform parent, Mesh mesh, Material material)
        {
            var visual = new GameObject(name);
            visual.transform.SetParent(parent, false);
            visual.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = visual.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return visual.transform;
        }
        static Mesh Spiral()
        {
            const int count = 100;
            var vertices = new Vector3[count * 2];
            var triangles = new int[(count - 1) * 12];
            for (int i = 0; i < count; i++)
            {
                float t = i / (count - 1f);
                float angle = t * Mathf.PI * 4.5f;
                float radius = Mathf.Lerp(.025f, .29f, t);
                Vector3 center = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * radius;
                Vector3 tangent = new Vector3(.265f * Mathf.Cos(angle) - radius * Mathf.Sin(angle) * Mathf.PI * 4.5f,
                    .265f * Mathf.Sin(angle) + radius * Mathf.Cos(angle) * Mathf.PI * 4.5f, 0).normalized;
                Vector3 width = new Vector3(-tangent.y, tangent.x, 0) * .022f;
                vertices[i * 2] = center + width;
                vertices[i * 2 + 1] = center - width;
                if (i == count - 1) continue;
                int a = i * 2, j = i * 12;
                int[] face = { a, a+2, a+1, a+1, a+2, a+3, a+1, a+2, a, a+3, a+2, a+1 };
                System.Array.Copy(face, 0, triangles, j, face.Length);
            }
            return Save("StunSpiral", vertices, triangles);
        }
        static Mesh Star()
        {
            var vertices = new Vector3[11];
            var triangles = new int[60];
            for (int i = 0; i < 10; i++)
            {
                float angle = Mathf.PI * .5f + i * Mathf.PI / 5;
                vertices[i + 1] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * (i % 2 == 0 ? .11f : .045f);
                int j = i * 6, next = (i + 1) % 10 + 1;
                triangles[j] = 0; triangles[j+1] = i+1; triangles[j+2] = next;
                triangles[j+3] = 0; triangles[j+4] = next; triangles[j+5] = i+1;
            }
            return Save("StunStar", vertices, triangles);
        }
        static Mesh Save(string name, Vector3[] vertices, int[] triangles)
        {
            var mesh = new Mesh { name = name, vertices = vertices, triangles = triangles };
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, Folder + name + ".asset");
            return mesh;
        }
    }
}
