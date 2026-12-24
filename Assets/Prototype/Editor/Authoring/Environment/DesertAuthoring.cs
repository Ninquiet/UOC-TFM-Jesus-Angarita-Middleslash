using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class DesertAuthoring
    {
        public const string ScenePath = "Assets/Scenes/PurpleDesert.unity";
        public const string Folder = "Assets/Prototype/Art/Sky/";
        const float EyeHeight = 13;
        const float PyramidDistance = 1.12f;
        static readonly Vector3 MoonDirection = new Vector3(-.47f, .225f, .85f);

        public static void Create()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Atmosphere();
            Material sand = Surface("Sand", new Color(.2f, .04f, .33f), .1f);
            Material stone = Surface("PyramidStone", new Color(.24f, .08f, .4f), .2f);
            Material ruin = Surface("RuinStone", new Color(.22f, .15f, .36f), .15f);
            Material light = Asset("PyramidLight", "Universal Render Pipeline/Unlit");
            light.SetColor("_BaseColor", new Color(.55f, .95f, 1));
            Place("Dunes", Saved(DesertMeshes.Dunes()), sand, null, Vector3.zero, Vector3.one, 0);
            Pyramids(stone, light);
            Ruins(ruin);
            var view = new GameObject("Panorama camera").AddComponent<Camera>();
            view.transform.position = Vector3.up * (DesertMeshes.DuneHeight(0, 0) + EyeHeight);
            view.farClipPlane = 2500;
            view.fieldOfView = 70;
            view.allowHDR = false;
            view.gameObject.AddComponent<AudioListener>();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        static void Atmosphere()
        {
            var moon = new GameObject("Moonlight").AddComponent<Light>();
            moon.type = LightType.Directional;
            moon.color = new Color(.78f, .7f, 1);
            moon.intensity = 1.5f;
            moon.shadows = LightShadows.Soft;
            moon.transform.rotation = Quaternion.LookRotation(-new Vector3(MoonDirection.x, .3f, MoonDirection.z * .25f));
            var sky = Asset("NightSky", "MiddleSlash/Night Sky");
            sky.SetVector("_MoonDirection", MoonDirection);
            RenderSettings.skybox = sky;
            RenderSettings.sun = moon;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.1f, .07f, .2f);
            RenderSettings.ambientEquatorColor = new Color(.13f, .06f, .22f);
            RenderSettings.ambientGroundColor = new Color(.06f, .025f, .1f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(.13f, .05f, .22f);
            RenderSettings.fogDensity = .00125f;
        }

        static void Pyramids(Material stone, Material light)
        {
            var root = new GameObject("Pyramids").transform;
            Mesh smooth = Saved(DesertMeshes.Pyramid("Pyramid", 1, 0));
            Mesh cut = Saved(DesertMeshes.Pyramid("CutPyramid", 1, .16f));
            Mesh stepped = Saved(DesertMeshes.Pyramid("SteppedPyramid", 9, .1f));
            (float azimuth, float distance, float width, float height, int kind)[] places =
            {
                (318, 470, 330, 205, 1), (340, 640, 260, 160, 0), (297, 560, 210, 128, 0), (4, 430, 190, 112, 2),
                (28, 600, 300, 190, 0), (48, 380, 130, 80, 0), (70, 560, 280, 175, 1), (104, 460, 210, 125, 2),
                (140, 620, 300, 185, 0), (172, 500, 220, 130, 1), (208, 580, 270, 165, 0), (238, 430, 180, 105, 2), (268, 610, 280, 175, 1)
            };
            foreach (var place in places)
            {
                Vector3 position = Quaternion.Euler(0, place.azimuth, 0) * Vector3.forward * place.distance * PyramidDistance + Vector3.down * 6;
                Mesh mesh = place.kind == 0 ? smooth : place.kind == 1 ? cut : stepped;
                Place("Pyramid", mesh, stone, root, position, new Vector3(place.width, place.height, place.width), place.azimuth + 32);
                if (place.kind != 1) continue;
                float cap = place.width * .16f;
                Place("Floating capstone", smooth, light, root, position + Vector3.up * place.height * 1.07f,
                    new Vector3(cap, place.height * .16f, cap), place.azimuth + 32);
            }
        }

        static void Ruins(Material stone)
        {
            var root = new GameObject("Ruins").transform;
            Mesh obelisk = Saved(DesertMeshes.Obelisk());
            Mesh block = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            Mesh column = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
            var random = new System.Random(11);
            float Range(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());
            for (int i = 0; i < 14; i++)
            {
                Vector3 position = OnSand(i * 25.7f + Range(-8, 8), Range(190, 330));
                float height = Range(16, 34);
                Place("Obelisk", obelisk, stone, root, position + Vector3.down * 3, new Vector3(height * .17f, height, height * .17f), Range(0, 90), Range(-7, 7));
            }
            for (int i = 0; i < 6; i++)
            {
                float azimuth = i * 60 + 22, distance = Range(130, 210), facing = azimuth + Range(-30, 30), height = Range(9, 16);
                Vector3 side = Quaternion.Euler(0, facing, 0) * Vector3.right * height * .42f, position = OnSand(azimuth, distance);
                Place("Column", column, stone, root, position - side + Vector3.up * height * .4f, new Vector3(2.6f, height * .55f, 2.6f), facing);
                Place("Column", column, stone, root, position + side + Vector3.up * height * .4f, new Vector3(2.6f, height * .55f, 2.6f), facing);
                if (i % 3 != 2) Place("Lintel", block, stone, root, position + Vector3.up * height, new Vector3(height * 1.25f, 2.4f, 3.4f), facing);
                else Place("Fallen lintel", block, stone, root, position + side * 1.9f + Vector3.up * .8f, new Vector3(height, 2.2f, 3), facing + 35, 14);
            }
        }

        static Vector3 OnSand(float azimuth, float distance)
        {
            Vector3 position = Quaternion.Euler(0, azimuth, 0) * Vector3.forward * distance;
            position.y = DesertMeshes.DuneHeight(position.x, position.z);
            return position;
        }

        static void Place(string name, Mesh mesh, Material material, Transform parent, Vector3 position, Vector3 scale, float yaw, float lean = 0)
        {
            var part = new GameObject(name);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial = material;
            part.transform.SetParent(parent, false);
            part.transform.SetPositionAndRotation(position, Quaternion.Euler(lean, yaw, 0));
            part.transform.localScale = scale;
        }

        internal static Mesh Saved(Mesh mesh)
        {
            string path = Folder + mesh.name + ".asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!existing) { AssetDatabase.CreateAsset(mesh, path); return mesh; }
            EditorUtility.CopySerialized(mesh, existing);
            Object.DestroyImmediate(mesh);
            return existing;
        }

        static Material Surface(string name, Color color, float smoothness)
        {
            var material = Asset(name, "Universal Render Pipeline/Lit");
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        internal static Material Asset(string name, string shader)
        {
            string path = Folder + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material) return material;
            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
