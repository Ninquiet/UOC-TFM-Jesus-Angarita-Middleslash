using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class OpeningPoseAuthoring
    {
        public const string Folder = "Assets/Prototype/Art/Character/Opening";

        public static void Create(CharacterActionStateMachine player)
        {
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Prototype/Art/Character", "Opening");
            var stand = Object.Instantiate(player.gameObject);
            try
            {
                stand.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                Transform model = stand.GetComponentInChildren<Animator>(true).transform;
                var rig = player.GetComponentInChildren<CharacterRigAnimation>(true);
                var pose = new RigPose(model);
                void Base(AnimationClip clip) => clip.SampleAnimation(model.gameObject, 0);
                Base(rig.defensiveIdle);
                MeasurePalm(pose, "l", -1);
                MeasurePalm(pose, "r", 1);
                RigPose.Record(Folder + "/PowerLanding.anim", false, pose,
                    (0, () => { Base(rig.defensiveIdle); Landing(pose, .04f); }),
                    (.22f, () => { Base(rig.defensiveIdle); Landing(pose, 0); }),
                    (1.6f, () => { Base(rig.defensiveIdle); Landing(pose, -.015f); }));
                RigPose.Record(Folder + "/SwordSummon.anim", true, pose,
                    (0, () => { Base(rig.defensiveIdle); Summon(pose, 0); }),
                    (.9f, () => { Base(rig.defensiveIdle); Summon(pose, 1); }),
                    (1.8f, () => { Base(rig.defensiveIdle); Summon(pose, 0); }));
                RigPose.Record(Folder + "/TitleGuard.anim", true, pose,
                    (0, () => { Base(rig.offensiveIdle); Guard(pose, 0); }),
                    (1.7f, () => { Base(rig.offensiveIdle); Guard(pose, 1); }),
                    (3.4f, () => { Base(rig.offensiveIdle); Guard(pose, 0); }));
            }
            finally { Object.DestroyImmediate(stand); }
            AssetDatabase.SaveAssets();
        }

        static void Landing(RigPose pose, float sink)
        {
            Quaternion leftFoot = pose["hip.l.003"].rotation, rightFoot = pose["hip.r.003"].rotation;
            pose["Bone"].position = new Vector3(.02f, .3f - sink, -.1f);
            pose.Lean("Bone", 34, 0, -8);
            pose.Lean("Bone.001", 24);
            pose.Lean("Bone.002", -14);
            pose.Lean("Bone.003", -22 + sink * 300);
            pose.Reach("hip.l.001", "hip.l.002", "hip.l.003", new Vector3(-.17f, .08f, .16f), new Vector3(-.5f, .5f, 1));
            pose.Reach("hip.r.001", "hip.r.002", "hip.r.003", new Vector3(.2f, .1f, -.42f), new Vector3(.4f, -.4f, 1));
            pose["hip.l.003"].rotation = leftFoot;
            pose["hip.r.003"].rotation = Quaternion.Euler(48, 0, 0) * rightFoot;
            pose.Reach("upderarm.r", "forearm.r", "hand.r", pose["upderarm.r"].position + new Vector3(.03f, -1, .16f), new Vector3(1, 0, -.4f));
            pose.Reach("upderarm.l", "forearm.l", "hand.l", pose["upderarm.l"].position + new Vector3(-.24f, .16f, -.24f), new Vector3(-.3f, .2f, -1));
        }

        static void Summon(RigPose pose, float breath)
        {
            pose.Lean("Bone", -5 - breath, 0, -14);
            pose.Lean("Bone.001", -4 - breath * 2, 0, -8);
            pose.Lean("Bone.003", -4 + breath * 2, 0, 16);
            pose.Reach("hip.l.001", "hip.l.002", "hip.l.003", new Vector3(-.12f, .08f, -.18f), Vector3.forward);
            pose.Reach("hip.r.001", "hip.r.002", "hip.r.003", new Vector3(.18f, .08f, .16f), Vector3.forward);
            Quaternion sword = Quaternion.LookRotation(new Vector3(.12f, .86f, .5f), new Vector3(1, 0, -.2f));
            Vector3 blade = sword * Vector3.forward, grip = pose["upderarm.r"].position + new Vector3(.08f, .1f + breath * .015f, .4f);
            pose.HoldSword(grip, sword);
            pose.Grasp("r", grip - blade * .08f, blade, new Vector3(1, -.5f, 0));
            pose.Reach("upderarm.l", "forearm.l", "hand.l", pose["upderarm.l"].position + new Vector3(-.17f, -.24f, -.12f), new Vector3(-.4f, 0, -1));
        }

        static void Guard(RigPose pose, float breath)
        {
            pose.Lean("Bone.001", -1.5f * breath, 0, 6);
            pose.Lean("Bone.003", 1.5f * breath, 4, 10);
            Quaternion sword = Quaternion.LookRotation(new Vector3(-.74f, .64f + breath * .012f, .12f), new Vector3(.1f, -.12f, 1));
            Vector3 blade = sword * Vector3.forward, grip = new Vector3(.03f, .65f + breath * .012f, .215f);
            pose.HoldSword(grip, sword);
            pose.Grasp("l", grip - blade * .06f, blade, new Vector3(-1, -.6f, -.2f));
            pose.Grasp("r", grip - blade * .2f, blade, new Vector3(1, .1f, -.6f));
        }

        static void MeasurePalm(RigPose pose, string side, int outward) =>
            pose.MeasurePalm(side, pose["hand." + side].position + new Vector3(outward * -.036f, -.117f, 0), Vector3.forward);
    }
}
