using System;
using System.IO;
using System.Linq;
using MedievalRTS.Visuals;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace MedievalRTS.Editor
{
    public static class ToonyRtsAnimationControllerBuilder
    {
        private const string AnimationRoot = ToonyRtsVisualLibrary.AssetRoot + "animation/";
        private const string OutputRoot = "Assets/Resources/ToonyRts/Animation";

        private readonly struct UnitAnimationSet
        {
            public readonly string UnitKey;
            public readonly string PrefabPath;
            public readonly string Folder;
            public readonly string Idle;
            public readonly string Walk;
            public readonly string Attack;
            public readonly string Hit;
            public readonly string Death;

            public UnitAnimationSet(string unitKey, string prefabPath, string folder,
                string idle, string walk, string attack, string hit, string death)
            {
                UnitKey = unitKey;
                PrefabPath = ToonyRtsVisualLibrary.AssetRoot + prefabPath;
                Folder = AnimationRoot + folder + "/";
                Idle = idle;
                Walk = walk;
                Attack = attack;
                Hit = hit;
                Death = death;
            }
        }

        [MenuItem("MadDragon/Rebuild Toony RTS Unit Animations")]
        public static void BuildAll()
        {
            Directory.CreateDirectory(OutputRoot);
            var sets = new[]
            {
                new UnitAnimationSet("Knight", "prefabs/TT_Swordman.prefab", "animation_infantry/TwoHanded",
                    "twohanded_01_idle", "twohanded_02_walk", "twohanded_04_attack_A", "twohanded_05_damage", "twohanded_06_death_A"),
                new UnitAnimationSet("Archer", "prefabs/TT_Archer.prefab", "animation_infantry/Archer",
                    "archer_01_idle", "archer_02_walk", "archer_04_attack_A", "archer_05_damage", "archer_06_death_A"),
                new UnitAnimationSet("Mage", "prefabs/TT_Mage.prefab", "animation_infantry/Staff",
                    "staff_01_idle", "staff_02_walk", "staff_04_attack_A", "staff_05_damage", "staff_06_death_A"),
                new UnitAnimationSet("Scout", "prefabs/TT_Scout.prefab", "animation_infantry/Infantry",
                    "infantry_01_idle", "infantry_02_walk", "infantry_04_attack_A", "infantry_05_damage", "infantry_06_death_A"),
                new UnitAnimationSet("Cavalry", "prefabs/TT_Light_Cavalry.prefab", "animation_cavalry/cavalry_spear_A",
                    "cav_spear_A_01_idle", "cav_spear_A_02_walk", "cav_spear_A_04_attack", "cav_spear_A_05_damage", "cav_spear_A_06_death_A"),
                new UnitAnimationSet("Catapult", "prefabs/machines/TT_Catapult_lvl1.prefab", "animation_machines/Catapult",
                    "catapult_01_idle", "catapult_02_move", "catapult_03_attack", "catapult_04_damage", "catapult_05_death"),
            };

            foreach (var set in sets) BuildOne(set);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Built and assigned six Toony RTS unit animation controllers.");
        }

        private static void BuildOne(UnitAnimationSet set)
        {
            var clips = new[]
            {
                LoadClip(set.Folder + set.Idle + ".FBX", set.Idle),
                LoadClip(set.Folder + set.Walk + ".FBX", set.Walk),
                LoadClip(set.Folder + set.Attack + ".FBX", set.Attack),
                LoadClip(set.Folder + set.Hit + ".FBX", set.Hit),
                LoadClip(set.Folder + set.Death + ".FBX", set.Death),
            };
            if (clips.Any(clip => clip == null))
                throw new InvalidOperationException($"Missing imported animation clip for {set.UnitKey}: {set.Folder}");

            var controllerPath = $"{OutputRoot}/{set.UnitKey}.controller";
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath) != null)
                AssetDatabase.DeleteAsset(controllerPath);
            var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Death", AnimatorControllerParameterType.Trigger);

            var machine = controller.layers[0].stateMachine;
            var idle = machine.AddState("Idle");
            machine.defaultState = idle;
            idle.motion = clips[0];
            var walk = machine.AddState("Walk");
            walk.motion = clips[1];
            var attack = machine.AddState("Attack");
            attack.motion = clips[2];
            var hit = machine.AddState("Hit");
            hit.motion = clips[3];
            var death = machine.AddState("Death");
            death.motion = clips[4];

            AddConditionTransition(idle, walk, AnimatorConditionMode.If, "IsMoving");
            AddConditionTransition(walk, idle, AnimatorConditionMode.IfNot, "IsMoving");
            AddAnyTransition(machine, death, "Death");
            AddAnyTransition(machine, hit, "Hit");
            AddAnyTransition(machine, attack, "Attack");
            AddReturnTransitions(attack, idle, walk);
            AddReturnTransitions(hit, idle, walk);

            var prefabRoot = PrefabUtility.LoadPrefabContents(set.PrefabPath);
            try
            {
                var animator = prefabRoot.GetComponentInChildren<Animator>(true);
                if (animator == null) throw new InvalidOperationException($"No Animator found in {set.PrefabPath}");
                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, set.PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }
        }

        private static AnimationClip LoadClip(string path, string name)
        {
            if (!File.Exists(path)) return null;
            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                .FirstOrDefault(clip => clip.name.Equals(name, StringComparison.OrdinalIgnoreCase))
                ?? AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                    .FirstOrDefault(clip => !clip.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase));
        }

        private static void AddConditionTransition(AnimatorState from, AnimatorState to, AnimatorConditionMode mode, string parameter)
        {
            var transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.duration = 0.08f;
            transition.AddCondition(mode, 0f, parameter);
        }

        private static void AddAnyTransition(AnimatorStateMachine machine, AnimatorState to, string trigger)
        {
            var transition = machine.AddAnyStateTransition(to);
            transition.hasExitTime = false;
            transition.duration = 0.05f;
            transition.canTransitionToSelf = false;
            transition.AddCondition(AnimatorConditionMode.If, 0f, trigger);
        }

        private static void AddReturnTransitions(AnimatorState from, AnimatorState idle, AnimatorState walk)
        {
            var moving = from.AddTransition(walk);
            moving.hasExitTime = true;
            moving.exitTime = 0.92f;
            moving.duration = 0.08f;
            moving.AddCondition(AnimatorConditionMode.If, 0f, "IsMoving");

            var stationary = from.AddTransition(idle);
            stationary.hasExitTime = true;
            stationary.exitTime = 0.92f;
            stationary.duration = 0.08f;
            stationary.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsMoving");
        }
    }
}
