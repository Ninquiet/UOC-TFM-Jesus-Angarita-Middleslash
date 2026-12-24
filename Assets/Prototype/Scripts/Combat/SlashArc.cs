using System.Collections.Generic;
using UnityEngine;

namespace Aberracion
{
    internal sealed class SlashArc
    {
        const int Samples = 96;
        const float InnerBlade = .8f;
        const float FloorClearance = .07f;
        const float MaximumTilt = 24;
        const float ContactHalfThickness = .15f;

        readonly Vector3[] inner = new Vector3[Samples + 1];
        readonly Vector3[] outer = new Vector3[Samples + 1];
        readonly float[] travelled = new float[Samples + 1];
        Collider[] contacts = new Collider[32];
        int first, last;
        public Mesh Mesh { get; }

        public SlashArc(BladeSampler blade, Transform root, float extension)
        {
            Trace(blade, root, extension);
            SelectFront();
            Mesh = BuildMesh();
        }

        void Trace(BladeSampler blade, Transform root, float extension)
        {
            Matrix4x4 bladeInWeapon = blade.BladeInWeapon;
            Vector3 tipPoint = blade.Bounds.center + Vector3.forward * blade.Bounds.extents.z;
            Vector3 pivot = Vector3.zero, normal = Vector3.zero;
            for (int i = 0; i <= Samples; i++)
            {
                Matrix4x4 matrix = blade.Sample((float)i / Samples, bladeInWeapon);
                Vector3 tip = matrix.MultiplyPoint3x4(tipPoint);
                pivot += root.InverseTransformPoint(blade.Grip) / (Samples + 1);
                inner[i] = root.InverseTransformPoint(Vector3.Lerp(blade.Grip, tip, InnerBlade));
                outer[i] = root.InverseTransformPoint(tip + matrix.rotation * Vector3.forward * extension);
            }
            for (int i = 1; i <= Samples; i++) normal += Vector3.Cross(outer[i - 1] - pivot, outer[i] - pivot);
            if (normal.y < 0) normal = -normal;
            Vector3 readable = Vector3.RotateTowards(Vector3.up, normal.normalized, MaximumTilt * Mathf.Deg2Rad, 0);
            Quaternion lean = Quaternion.FromToRotation(normal, readable);
            for (int i = 0; i <= Samples; i++)
            {
                inner[i] = AboveFloor(pivot + lean * (inner[i] - pivot));
                outer[i] = AboveFloor(pivot + lean * (outer[i] - pivot));
            }
        }

        void SelectFront()
        {
            last = Samples;
            while (first < Samples - 1 && outer[first].z < 0) first++;
            while (last > first + 1 && outer[last].z < 0) last--;
            for (int i = first + 1; i <= last; i++) travelled[i] = travelled[i - 1] + Vector3.Distance(outer[i], outer[i - 1]);
            float length = Mathf.Max(.001f, travelled[last]);
            for (int i = first; i <= Samples; i++) travelled[i] = i > last ? 1 : travelled[i] / length;
        }

        Mesh BuildMesh()
        {
            int segments = last - first;
            var vertices = new Vector3[(segments + 1) * 2];
            var uvs = new Vector2[vertices.Length];
            var triangles = new int[segments * 6];
            for (int i = 0; i <= segments; i++)
            {
                int vertex = i * 2, triangle = i * 6;
                vertices[vertex] = inner[first + i];
                vertices[vertex + 1] = outer[first + i];
                uvs[vertex] = new Vector2(travelled[first + i], 0);
                uvs[vertex + 1] = new Vector2(travelled[first + i], 1);
                if (i == segments) break;
                triangles[triangle] = vertex;
                triangles[triangle + 1] = triangles[triangle + 3] = vertex + 1;
                triangles[triangle + 2] = triangles[triangle + 5] = vertex + 2;
                triangles[triangle + 4] = vertex + 3;
            }
            var mesh = new Mesh { name = "Slash arc", vertices = vertices, uv = uvs, triangles = triangles };
            mesh.RecalculateBounds();
            return mesh;
        }

        public float TravelAt(float strikeProgress)
        {
            float position = Mathf.Clamp01(strikeProgress) * Samples;
            int index = Mathf.Min(Samples - 1, (int)position);
            return Mathf.Lerp(travelled[index], travelled[index + 1], position - index);
        }

        public void Collect(Transform root, float from, float to, List<Collider> results)
        {
            int start = Mathf.Max(first + 1, Mathf.FloorToInt(from * Samples));
            int end = Mathf.Min(last, Mathf.CeilToInt(to * Samples));
            for (int i = start; i <= end; i++)
            {
                Vector3 edge = root.TransformPoint(outer[i]);
                Vector3 body = root.TransformPoint(Vector3.Lerp(outer[i], inner[i], Thickness(travelled[i]))) - edge;
                Vector3 path = edge - root.TransformPoint(outer[i - 1]);
                if (body.sqrMagnitude < .0025f || path.sqrMagnitude < .000001f) continue;
                var halfSize = new Vector3(path.magnitude * .5f + .02f, ContactHalfThickness, body.magnitude * .5f);
                var rotation = Quaternion.LookRotation(body, Vector3.Cross(body, path));
                int count;
                while ((count = Physics.OverlapBoxNonAlloc(edge + body * .5f - path * .5f, halfSize, contacts, rotation,
                    Physics.AllLayers, QueryTriggerInteraction.Ignore)) == contacts.Length)
                    System.Array.Resize(ref contacts, contacts.Length * 2);
                for (int j = 0; j < count; j++)
                    if (!results.Contains(contacts[j])) results.Add(contacts[j]);
            }
        }

        static float Thickness(float travel) => Mathf.Pow(Mathf.Clamp01(Mathf.Sin(Mathf.Pow(travel, 1.35f) * Mathf.PI)), .7f);
        static Vector3 AboveFloor(Vector3 point) => new Vector3(point.x, Mathf.Max(FloorClearance, point.y), point.z);
    }
}
