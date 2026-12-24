using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aberracion.Editor
{
    public static class AbyssCapture
    {
        public const string Near = "Near", Middle = "Middle", Far = "Far";
        public static readonly Color Haze = new Color(.105f, .055f, .2f);
        const int FaceSize = 4096;
        const int Width = 8192;

        public static void Capture(Camera view)
        {
            view.transform.position = Vector3.zero;
            foreach (string layer in new[] { Far, Middle, Near })
            {
                foreach (string other in new[] { Far, Middle, Near })
                    Root(view, other).SetActive(other == layer);
                bool backdrop = layer == Far;
                view.clearFlags = backdrop ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
                view.backgroundColor = new Color(Haze.r, Haze.g, Haze.b, 0);
                Photograph(view, Path(layer), backdrop ? 1 : 2);
            }
            foreach (string layer in new[] { Far, Middle, Near }) Root(view, layer).SetActive(true);
            view.clearFlags = CameraClearFlags.Skybox;
        }

        static string Path(string layer) => DesertAuthoring.Folder + "Abyss" + layer + ".png";

        static GameObject Root(Camera view, string name)
        {
            foreach (var root in view.gameObject.scene.GetRootGameObjects()) if (root.name == name) return root;
            return null;
        }

        static void Photograph(Camera view, string path, int hemispheres)
        {
            bool lowerHalf = hemispheres == 2;
            int width = lowerHalf ? Width : Width / 2;
            var cube = new RenderTexture(FaceSize, FaceSize, 24, RenderTextureFormat.ARGB32) { dimension = TextureDimension.Cube };
            var flat = new RenderTexture(width, width / 2, 0, RenderTextureFormat.ARGB32);
            view.RenderToCubemap(cube, 63, Camera.MonoOrStereoscopicEye.Mono);
            cube.ConvertToEquirect(flat);
            RenderTexture.active = flat;
            int height = lowerHalf ? width / 4 : width / 2;
            var image = new Texture2D(width, height, lowerHalf ? TextureFormat.RGBA32 : TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            RenderTexture.active = null;
            File.WriteAllBytes(path, image.EncodeToPNG());
            Object.DestroyImmediate(image);
            Object.DestroyImmediate(cube);
            Object.DestroyImmediate(flat);
            Import(path, width);
        }

        static void Import(string path, int width)
        {
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.mipmapEnabled = false;
            importer.maxTextureSize = width;
            importer.wrapModeU = TextureWrapMode.Repeat;
            importer.wrapModeV = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }

        public static void Apply(Camera view, Bounds journey)
        {
            var sky = DesertAuthoring.Asset("AbyssSky", "MiddleSlash/Abyss Skybox");
            foreach (string layer in new[] { Far, Middle, Near })
                sky.SetTexture("_" + layer, AssetDatabase.LoadAssetAtPath<Texture2D>(Path(layer)));
            sky.SetVector("_JourneyCenter", journey.center);
            EditorUtility.SetDirty(sky);
            RenderSettings.skybox = sky;
            view.clearFlags = CameraClearFlags.Skybox;
            EditorUtility.SetDirty(view);
            EditorSceneManager.MarkSceneDirty(view.gameObject.scene);
        }
    }
}
