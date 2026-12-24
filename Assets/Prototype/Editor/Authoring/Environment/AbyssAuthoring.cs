using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aberracion.Editor
{
    public static class AbyssAuthoring
    {
        public const string ScenePath = "Assets/Scenes/FloatingIslands.unity";
        const int Shapes = 5;

        readonly struct Layer
        {
            public readonly string Name;
            public readonly float Depth, Spacing, Smallest, Largest, Reach, Presence;
            public readonly int Seed;
            public Layer(string name, int seed, float depth, float spacing, float smallest, float largest, float reach, float presence)
            {
                Name = name;
                Seed = seed;
                Depth = depth;
                Spacing = spacing;
                Smallest = smallest;
                Largest = largest;
                Reach = reach;
                Presence = presence;
            }
        }

        static readonly Layer[] Layers =
        {
            new Layer(AbyssCapture.Near, 5, 320, .6f, .035f, .115f, 5, .55f),
            new Layer(AbyssCapture.Middle, 17, 760, .36f, .018f, .06f, 6, .62f),
            new Layer(AbyssCapture.Far, 29, 1700, .24f, .01f, .034f, 6, .6f)
        };

        public static void Create()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Atmosphere();
            Material ground = Surface("AbyssGround", new Color(.135f, .08f, .27f));
            Material rock = Surface("AbyssRock", new Color(.06f, .035f, .13f));
            var shapes = new Mesh[Shapes];
            for (int i = 0; i < Shapes; i++) shapes[i] = DesertAuthoring.Saved(FloatingIslandMeshes.Create(i + 1));
            foreach (var layer in Layers) Scatter(layer, shapes, new[] { ground, rock });
            var view = new GameObject("Abyss camera").AddComponent<Camera>();
            view.transform.rotation = Quaternion.Euler(43, 315, 0);
            view.farClipPlane = 14000;
            view.allowHDR = false;
            view.gameObject.AddComponent<AudioListener>();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        static void Atmosphere()
        {
            var moon = new GameObject("Moonlight").AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.color = new Color(.72f, .72f, 1);
            moon.intensity = 1.6f;
            moon.shadows = LightShadows.None;
            moon.transform.rotation = Quaternion.Euler(38, 205, 0);
            RenderSettings.sun = moon;
            RenderSettings.skybox = DesertAuthoring.Asset("AbyssAir", "MiddleSlash/Abyss Air");
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.16f, .12f, .3f);
            RenderSettings.ambientEquatorColor = new Color(.1f, .06f, .2f);
            RenderSettings.ambientGroundColor = new Color(.1f, .05f, .18f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = AbyssCapture.Haze;
            RenderSettings.fogDensity = .00078f;
        }

        static void Scatter(Layer layer, Mesh[] shapes, Material[] materials)
        {
            var root = new GameObject(layer.Name).transform;
            var random = new System.Random(layer.Seed);
            float Range(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());
            Mesh Shape() => shapes[random.Next(shapes.Length)];
            int cells = Mathf.CeilToInt(layer.Reach / layer.Spacing);
            for (int z = -cells; z <= cells; z++)
                for (int x = -cells; x <= cells; x++)
                {
                    Vector2 cell = new Vector2(x + Range(-.42f, .42f), z + Range(-.42f, .42f)) * layer.Spacing;
                    float radius = Mathf.Lerp(layer.Smallest, layer.Largest, Mathf.Pow(Range(0, 1), 1.8f)) * layer.Depth;
                    bool present = Range(0, 1) < layer.Presence;
                    if (!present || cell.magnitude > layer.Reach) continue;
                    Vector3 position = new Vector3(cell.x, -1 + Range(-.09f, .09f), cell.y) * layer.Depth;
                    Vector3 size = new Vector3(radius, radius * Range(.8f, 1.35f), radius * Range(.65f, 1));
                    Transform island = Place(layer.Name + " island", Shape(), root, position, size, Range(0, 360), materials);
                    AbyssRuins.Raise(island, radius, materials[0], random);
                    for (int i = random.Next(2, 6); i > 0; i--)
                    {
                        Vector3 around = Quaternion.Euler(0, Range(0, 360), 0) * Vector3.forward * radius * Range(1.25f, 1.9f);
                        Place("Fragment", Shape(), root, position + around + Vector3.up * radius * Range(-.7f, .25f),
                            Vector3.one * radius * Range(.05f, .15f), Range(0, 360), materials);
                    }
                }
        }

        static Transform Place(string name, Mesh mesh, Transform parent, Vector3 position, Vector3 size, float yaw, Material[] materials)
        {
            var part = new GameObject(name);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.AddComponent<MeshRenderer>().sharedMaterials = materials;
            part.transform.SetParent(parent, false);
            part.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
            part.transform.localScale = size;
            return part.transform;
        }

        static Material Surface(string name, Color color)
        {
            var material = DesertAuthoring.Asset(name, "Universal Render Pipeline/Lit");
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", .12f);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
