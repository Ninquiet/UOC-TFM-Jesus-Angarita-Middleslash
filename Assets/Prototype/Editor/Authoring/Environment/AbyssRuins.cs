using UnityEditor;
using UnityEngine;

namespace Aberracion.Editor
{
    internal static class AbyssRuins
    {
        public static void Raise(Transform island, float radius, Material stone, System.Random random)
        {
            float Range(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());
            double kind = random.NextDouble();
            if (kind < .3)
                Add(island, "SteppedPyramid", stone, Vector2.zero, new Vector2(Range(.6f, .85f), Range(.35f, .55f)) * radius, Range(0, 90));
            else if (kind < .45)
            {
                Vector2 size = new Vector2(Range(.6f, .8f), Range(.45f, .65f)) * radius;
                Add(island, "CutPyramid", stone, Vector2.zero, size, 30);
                Add(island, "Pyramid", DesertAuthoring.Asset("PyramidLight", "Universal Render Pipeline/Unlit"), Vector2.zero, size * .17f, 30, size.y * 1.12f);
            }
            else if (kind < .8)
                for (int i = random.Next(2, 6); i > 0; i--)
                {
                    float height = Range(.25f, .6f) * radius;
                    Vector2 spot = new Vector2(Range(-.5f, .5f), Range(-.5f, .5f)) * radius;
                    Add(island, "Obelisk", stone, spot, new Vector2(height * .2f, height), Range(0, 90));
                }
        }

        static void Add(Transform island, string mesh, Material material, Vector2 spot, Vector2 size, float yaw, float lift = 0)
        {
            var ruin = new GameObject(mesh);
            ruin.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(DesertAuthoring.Folder + mesh + ".asset");
            ruin.AddComponent<MeshRenderer>().sharedMaterial = material;
            ruin.transform.SetPositionAndRotation(island.position + new Vector3(spot.x, lift, spot.y), Quaternion.Euler(0, yaw, 0));
            ruin.transform.localScale = new Vector3(size.x, size.y, size.x);
            ruin.transform.SetParent(island.parent, true);
        }
    }
}
