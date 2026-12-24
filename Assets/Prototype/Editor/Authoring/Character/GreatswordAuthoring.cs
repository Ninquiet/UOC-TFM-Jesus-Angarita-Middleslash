using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class GreatswordAuthoring
    {
        const string Folder = "Assets/Prototype/Art/Weapons";
        static readonly Vector3 BladeCenter = new Vector3(0, 0, 1.54f);
        static readonly Vector3 BladeSize = new Vector3(.54f, .16f, 2.88f);

        public static void Dress(CharacterActionStateMachine player)
        {
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Prototype/Art", "Weapons");
            Transform weapon = player.GetComponentInChildren<RigSwordAttachment>(true).weapon;
            Material steel = Lit("SwordSteel", new Color(.27f, .25f, .4f), .65f, .5f);
            Material edge = Lit("SwordEdge", new Color(.83f, .88f, 1), .35f, .6f);
            Material metal = Lit("SwordHilt", new Color(.52f, .47f, .63f), .55f, .45f);
            Material wrap = Lit("SwordWrap", new Color(.2f, .13f, .17f), 0, .15f);
            Material glow = Glow("SwordGlow", new Color(.35f, .85f, 1) * 1.7f);
            Part(weapon.Find("Greatsword"), GreatswordShape.Blade(), BladeCenter, BladeSize, steel, edge, glow);
            Part(weapon.Find("Guard"), GreatswordShape.Hilt(), Vector3.zero, Vector3.one, metal, wrap, glow);
            var light = weapon.GetComponent<SwordGlow>();
            if (!light) light = weapon.gameObject.AddComponent<SwordGlow>();
            light.actions = player;
            light.parts = new[] { weapon.Find("Greatsword").GetComponent<Renderer>(), weapon.Find("Guard").GetComponent<Renderer>() };
            light.glowMaterial = glow;
            EditorUtility.SetDirty(light);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        }

        static void Part(Transform part, FacetedMesh shape, Vector3 center, Vector3 size, params Material[] materials)
        {
            string path = Folder + "/" + part.name + ".asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!mesh)
            {
                mesh = new Mesh { name = part.name };
                AssetDatabase.CreateAsset(mesh, path);
            }
            shape.Write(mesh, center, size);
            EditorUtility.SetDirty(mesh);
            part.localPosition = center;
            part.localScale = size;
            part.GetComponent<MeshFilter>().sharedMesh = mesh;
            part.GetComponent<MeshRenderer>().sharedMaterials = materials;
            EditorUtility.SetDirty(part.gameObject);
        }

        static Material Lit(string name, Color color, float metallic, float smoothness)
        {
            var material = Load(name, "Universal Render Pipeline/Lit");
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        static Material Glow(string name, Color color)
        {
            var material = Load(name, "Universal Render Pipeline/Unlit");
            material.SetColor("_BaseColor", color);
            return material;
        }

        static Material Load(string name, string shader)
        {
            string path = Folder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material) return material;
            material = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
