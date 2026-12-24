using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Aberracion.Editor
{
    internal sealed class RigPose
    {
        readonly Transform model;
        readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
        readonly Dictionary<string, (Vector3 center, Vector3 axis)> palms = new Dictionary<string, (Vector3, Vector3)>();

        public RigPose(Transform model)
        {
            this.model = model;
            foreach (var bone in model.Find("Armature").GetComponentsInChildren<Transform>(true)) bones[bone.name] = bone;
        }

        public Transform this[string name] => bones[name];

        public void Lean(string bone, float forward, float side = 0, float turn = 0) =>
            bones[bone].rotation = Quaternion.Euler(forward, turn, side) * bones[bone].rotation;

        public void Reach(string upper, string lower, string end, Vector3 target, Vector3 bend)
        {
            Transform root = bones[upper], middle = bones[lower], tip = bones[end];
            Quaternion held = tip.rotation;
            float first = Vector3.Distance(root.position, middle.position), second = Vector3.Distance(middle.position, tip.position);
            Vector3 line = target - root.position;
            float distance = Mathf.Clamp(line.magnitude, Mathf.Abs(first - second) + .005f, first + second - .002f);
            line.Normalize();
            float along = (first * first - second * second + distance * distance) / (2 * distance);
            float away = Mathf.Sqrt(Mathf.Max(0, first * first - along * along));
            Vector3 joint = root.position + line * along + Vector3.ProjectOnPlane(bend, line).normalized * away;
            Aim(root, middle, joint);
            Aim(middle, tip, root.position + line * distance);
            tip.rotation = held;
        }

        public void MeasurePalm(string side, Vector3 center, Vector3 thumbDirection)
        {
            Transform hand = bones["hand." + side];
            Quaternion toHand = Quaternion.Inverse(hand.rotation);
            palms[side] = (toHand * (center - hand.position), toHand * thumbDirection);
        }

        public void Grasp(string side, Vector3 handle, Vector3 towardBlade, Vector3 bend)
        {
            Transform hand = bones["hand." + side], elbow = bones["forearm." + side];
            var palm = palms[side];
            Quaternion toPalm = Quaternion.Inverse(Quaternion.LookRotation(palm.axis, palm.center));
            for (int i = 0; i < 6; i++)
            {
                hand.rotation = Quaternion.LookRotation(towardBlade, handle - elbow.position) * toPalm;
                Reach("upderarm." + side, "forearm." + side, "hand." + side, handle - hand.rotation * palm.center, bend);
            }
        }

        static void Aim(Transform bone, Transform child, Vector3 target) =>
            bone.rotation = Quaternion.FromToRotation(child.position - bone.position, target - bone.position) * bone.rotation;

        public Quaternion SwordRotation => Quaternion.LookRotation(
            bones["SwordTip"].position - bones["SwordSocket"].position, bones["SwordUp"].position - bones["SwordSocket"].position);

        public void HoldSword(Vector3 grip, Quaternion rotation)
        {
            Transform socket = bones["SwordSocket"];
            socket.rotation = rotation * Quaternion.Inverse(SwordRotation) * socket.rotation;
            socket.position = grip;
        }

        public static AnimationClip Record(string path, bool loop, RigPose pose, params (float time, System.Action pose)[] keys)
        {
            var curves = new Dictionary<(string path, string property), AnimationCurve>();
            foreach (var key in keys)
            {
                key.pose();
                foreach (var bone in pose.bones.Values)
                {
                    string route = AnimationUtility.CalculateTransformPath(bone, pose.model);
                    for (int i = 0; i < 4; i++) Key(route, "m_LocalRotation." + "xyzw"[i], bone.localRotation[i]);
                    for (int i = 0; i < 3; i++) Key(route, "m_LocalPosition." + "xyz"[i], bone.localPosition[i]);
                }
                void Key(string route, string property, float value)
                {
                    if (!curves.TryGetValue((route, property), out var curve)) curves[(route, property)] = curve = new AnimationCurve();
                    curve.AddKey(new Keyframe(key.time, value, 0, 0));
                }
            }
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (!clip) AssetDatabase.CreateAsset(clip = new AnimationClip(), path);
            clip.ClearCurves();
            foreach (var curve in curves) clip.SetCurve(curve.Key.path, typeof(Transform), curve.Key.property, curve.Value);
            clip.EnsureQuaternionContinuity();
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            EditorUtility.SetDirty(clip);
            return clip;
        }
    }
}
