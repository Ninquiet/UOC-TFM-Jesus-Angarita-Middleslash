using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class TileAtlasAuthoring
    {
        const string Folder = "Assets/Prototype/Art/Environment/Tiles/";
        public static void Configure()
        {
            var color = Texture("TileAtlas_BaseColor", true, false);
            var normal = Texture("TileAtlas_Normal", false, true);
            var mask = Texture("TileAtlas_Mask", false, false);
            string path = Folder + "TileAtlas.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetTexture("_BaseMap", color);
            material.SetColor("_BaseColor", Color.white);
            material.SetTexture("_BumpMap", normal);
            material.SetFloat("_BumpScale", 1);
            material.SetTexture("_MetallicGlossMap", mask);
            material.SetTexture("_OcclusionMap", mask);
            material.SetFloat("_OcclusionStrength", 1);
            material.SetFloat("_Metallic", 1);
            material.SetFloat("_Smoothness", 1);
            material.SetFloat("_SmoothnessTextureChannel", 0);
            material.SetFloat("_Surface", 0);
            material.SetFloat("_AlphaClip", 1);
            material.SetFloat("_Cutoff", .43f);
            material.SetFloat("_Cull", 0);
            material.EnableKeyword("_NORMALMAP");
            material.EnableKeyword("_METALLICSPECGLOSSMAP");
            material.EnableKeyword("_OCCLUSIONMAP");
            material.EnableKeyword("_ALPHATEST_ON");
            material.SetOverrideTag("RenderType", "TransparentCutout");
            material.renderQueue = 2450;
            material.enableInstancing = true;
            EditorUtility.SetDirty(material);
            string modelPath = Folder + "TileVariants.fbx";
            AssetDatabase.ImportAsset(modelPath);
            var importer = (ModelImporter)AssetImporter.GetAtPath(modelPath);
            importer.importAnimation = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.SaveAndReimport();
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            var preview = (GameObject)PrefabUtility.InstantiatePrefab(model);
            var palette = new GameObject[4];
            try
            {
                string[] sources = { "Tile_Clean", "Tile_Moss", "Tile_Rune", "Tile_Vegetation" };
                string[] names = { "LosaLimpia", "LosaMusgo", "LosaRuna", "LosaVegetacion" };
                for (int i = 0; i < sources.Length; i++)
                {
                    var source = preview.GetComponentsInChildren<Transform>().Single(t => t.name == sources[i]);
                    var root = new GameObject(names[i]);
                    try
                    {
                        var visual = Object.Instantiate(source.gameObject, root.transform, false);
                        visual.name = "Visual";
                        visual.transform.localRotation = source.rotation;
                        visual.transform.localScale = source.lossyScale;
                        foreach (var renderer in visual.GetComponentsInChildren<Renderer>()) renderer.sharedMaterial = material;
                        var stone = visual.GetComponentsInChildren<MeshRenderer>().Single(r => r.name.EndsWith("_Stone"));
                        float scale = 2 / stone.bounds.size.x;
                        visual.transform.localScale *= scale;
                        Bounds bounds = stone.bounds;
                        visual.transform.localPosition += new Vector3(-bounds.center.x, .3f - bounds.max.y, -bounds.center.z);
                        var collider = root.AddComponent<BoxCollider>();
                        collider.size = new Vector3(2, bounds.size.y, 2);
                        collider.center = new Vector3(0, .3f - bounds.size.y * .5f, 0);
                        root.AddComponent<ArenaTile>();
                        root.transform.position = Vector3.down * .3f;
                        palette[i] = PrefabUtility.SaveAsPrefabAsset(root, Folder + names[i] + ".prefab");
                    }
                    finally { Object.DestroyImmediate(root); }
                }
            }
            finally { Object.DestroyImmediate(preview); }
            var arena = Object.FindFirstObjectByType<CollapsingArena>();
            Undo.RecordObject(arena, "Add atlas tiles to palette");
            arena.tilePalette = (arena.tilePalette ?? new GameObject[0]).Concat(palette).Distinct().ToArray();
            EditorUtility.SetDirty(arena);
            EditorSceneManager.MarkSceneDirty(arena.gameObject.scene);
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(arena.gameObject.scene);
        }
        static Texture2D Texture(string name, bool srgb, bool normal)
        {
            string path = Folder + "Textures/" + name + ".png";
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.sRGBTexture = srgb;
            importer.maxTextureSize = 2048;
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 4;
            importer.alphaIsTransparency = srgb;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
