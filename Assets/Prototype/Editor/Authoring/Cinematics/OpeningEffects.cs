using Aberracion.Thoughts;
using UnityEditor;
using UnityEngine;

namespace Aberracion.Editor
{
    internal static class OpeningEffects
    {
        public const string Folder = "Assets/Prototype/Art/Opening/";

        public static ShaderEffect Effect(GameObject root, string name, string shader, Vector2 size, bool flat)
        {
            var plane = GameObject.CreatePrimitive(PrimitiveType.Quad);
            plane.name = name;
            Object.DestroyImmediate(plane.GetComponent<Collider>());
            plane.transform.SetParent(root.transform, false);
            plane.transform.localScale = new Vector3(size.x, size.y, 1);
            if (flat) plane.transform.localRotation = Quaternion.Euler(90, 0, 0);
            Prepare(plane.GetComponent<Renderer>(), Material(shader, "MiddleSlash/" + shader));
            return plane.AddComponent<ShaderEffect>();
        }

        public static CalmMotes Motes(GameObject root, string name, float reach, float height, float size, int count)
        {
            var motes = new GameObject(name);
            motes.transform.SetParent(root.transform, false);
            motes.AddComponent<MeshFilter>();
            var material = Material(name.Replace(" ", ""), "MiddleSlash/OpeningMotes");
            material.SetFloat("_Reach", reach);
            material.SetFloat("_Height", height);
            material.SetFloat("_Size", size);
            Prepare(motes.AddComponent<MeshRenderer>(), material);
            var cloud = motes.AddComponent<CalmMotes>();
            cloud.count = count;
            motes.AddComponent<ShaderEffect>();
            return cloud;
        }

        public static void Prepare(Renderer renderer, Material material)
        {
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        public static Material Material(string name, string shader)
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
