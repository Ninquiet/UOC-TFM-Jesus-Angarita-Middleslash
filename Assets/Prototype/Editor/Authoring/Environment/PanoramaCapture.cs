using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aberracion.Editor
{
    public static class PanoramaCapture
    {
        const string ImagePath = DesertAuthoring.Folder + "PurpleDesert360.png";
        const int Width = 4096;

        public static void Capture(Camera view)
        {
            var cube = new RenderTexture(Width / 2, Width / 2, 24, RenderTextureFormat.ARGB32) { dimension = TextureDimension.Cube };
            var flat = new RenderTexture(Width, Width / 2, 0, RenderTextureFormat.ARGB32);
            view.RenderToCubemap(cube, 63, Camera.MonoOrStereoscopicEye.Mono);
            cube.ConvertToEquirect(flat);
            RenderTexture.active = flat;
            var image = new Texture2D(Width, Width / 2, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, Width, Width / 2), 0, 0);
            RenderTexture.active = null;
            File.WriteAllBytes(ImagePath, image.EncodeToPNG());
            Object.DestroyImmediate(image);
            Object.DestroyImmediate(cube);
            Object.DestroyImmediate(flat);
            AssetDatabase.ImportAsset(ImagePath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(ImagePath);
            importer.mipmapEnabled = false;
            importer.maxTextureSize = Width;
            importer.wrapModeU = TextureWrapMode.Repeat;
            importer.wrapModeV = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
        }

        public static void Apply(Camera view)
        {
            var sky = DesertAuthoring.Asset("PurpleDesertSky", "MiddleSlash/Panorama Backdrop");
            sky.SetTexture("_Panorama", AssetDatabase.LoadAssetAtPath<Texture2D>(ImagePath));
            KeepAmbientLight();
            RenderSettings.skybox = sky;
            view.clearFlags = CameraClearFlags.Skybox;
            EditorUtility.SetDirty(view);
            EditorSceneManager.MarkSceneDirty(view.gameObject.scene);
        }

        static void KeepAmbientLight()
        {
            if (RenderSettings.ambientMode != AmbientMode.Skybox) return;
            var light = new Color[3];
            RenderSettings.ambientProbe.Evaluate(new[] { Vector3.up, Vector3.right, Vector3.down }, light);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = light[0].gamma;
            RenderSettings.ambientEquatorColor = light[1].gamma;
            RenderSettings.ambientGroundColor = light[2].gamma;
        }
    }
}
