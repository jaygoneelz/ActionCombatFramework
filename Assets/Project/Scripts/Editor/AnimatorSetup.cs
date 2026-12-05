using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;

namespace ActionCombat.Editor
{
    /// <summary>
    /// Creates Animator Controllers for Player and Enemy characters.
    /// Maps Mixamo animations to the correct states and transitions.
    ///
    /// Usage: After importing Mixamo animations, run ActionCombat > Build Animator Controllers
    /// </summary>
    public static class AnimatorSetup
    {
        private const string AnimPath = "Assets/Project/Art/Mixamo";
        private const string OutputPath = "Assets/Project/Art/Animations";

        [MenuItem("ActionCombat/Build Animator Controllers/Build All")]
        public static void BuildAll()
        {
            EnsureFolder(OutputPath);
            BuildPlayerAnimator();
            BuildEnemyAnimator("Mutant", "HeavyBrute");
            BuildEnemyAnimator("Vampire", "FastRusher");
            BuildEnemyAnimator("Paladin", "MeleeGrunt");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            UnityEngine.Debug.Log("[AnimatorSetup] All Animator Controllers built.");
        }

        [MenuItem("ActionCombat/Build Animator Controllers/Player Only")]
        public static void BuildPlayerOnly()
        {
            EnsureFolder(OutputPath);
            BuildPlayerAnimator();
            AssetDatabase.SaveAssets();
            UnityEngine.Debug.Log("[AnimatorSetup] Player Animator Controller built.");
        }

        private static void BuildPlayerAnimator()
        {
            string controllerPath = OutputPath + "/PlayerAnimator.controller";
            var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

            // Add parameters matching PlayerAnimator.cs
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("VerticalVelocity", AnimatorControllerParameterType.Float);
            controller.AddParameter("AttackIndex", AnimatorControllerParameterType.Int);
            controller.AddParameter("TriggerAttack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("TriggerDodge", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("IsBlocking", AnimatorControllerParameterType.Bool);
            controller.AddParameter("TriggerHit", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("TriggerDeath", AnimatorControllerParameterType.Trigger);

            var rootStateMachine = controller.layers[0].stateMachine;

            // --- States ---
            var idle = CreateState(rootStateMachine, "Idle", FindClip("Idle", "Sword"));
            var run = CreateState(rootStateMachine, "Run", FindClip("Run", "Sword"));
            var jump = CreateState(rootStateMachine, "Jump", null); // no Mixamo jump clip yet

            // 3-step combo: LightAttackState expects LightAttack1/2/3
            var slashClip = FindClip("Shield", "Slash");
            var lightAttack1 = CreateState(rootStateMachine, "LightAttack1", slashClip);
            var lightAttack2 = CreateState(rootStateMachine, "LightAttack2", slashClip);
            var lightAttack3 = CreateState(rootStateMachine, "LightAttack3", slashClip);

            var heavyAttack = CreateState(rootStateMachine, "HeavyAttack", FindClip("Great Sword", "Slash"));
            var dodge = CreateState(rootStateMachine, "Dodge", FindClip("Dodge", ""));
            var block = CreateState(rootStateMachine, "Block", FindClip("Block", ""));
            var hitReact = CreateState(rootStateMachine, "HitReact", FindClip("React", ""));
            var death = CreateState(rootStateMachine, "Death", FindClip("Dying", ""));

            rootStateMachine.defaultState = idle;

            // --- Transitions ---
            // Idle <-> Run
            var idleToRun = idle.AddTransition(run);
            idleToRun.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            idleToRun.hasExitTime = false;
            idleToRun.duration = 0.15f;

            var runToIdle = run.AddTransition(idle);
            runToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
            runToIdle.hasExitTime = false;
            runToIdle.duration = 0.15f;

            // LightAttack combo states use CrossFadeInFixedTime directly,
            // but add exit-time fallback transitions back to Idle
            var la1ToIdle = lightAttack1.AddTransition(idle);
            la1ToIdle.hasExitTime = true;
            la1ToIdle.exitTime = 0.9f;
            la1ToIdle.duration = 0.15f;

            var la2ToIdle = lightAttack2.AddTransition(idle);
            la2ToIdle.hasExitTime = true;
            la2ToIdle.exitTime = 0.9f;
            la2ToIdle.duration = 0.15f;

            var la3ToIdle = lightAttack3.AddTransition(idle);
            la3ToIdle.hasExitTime = true;
            la3ToIdle.exitTime = 0.9f;
            la3ToIdle.duration = 0.15f;

            // Any -> HeavyAttack (TriggerAttack, AttackIndex = 1)
            var anyToHeavy = rootStateMachine.AddAnyStateTransition(heavyAttack);
            anyToHeavy.AddCondition(AnimatorConditionMode.If, 0, "TriggerAttack");
            anyToHeavy.AddCondition(AnimatorConditionMode.Equals, 1, "AttackIndex");
            anyToHeavy.hasExitTime = false;
            anyToHeavy.duration = 0.1f;

            var heavyToIdle = heavyAttack.AddTransition(idle);
            heavyToIdle.hasExitTime = true;
            heavyToIdle.exitTime = 0.9f;
            heavyToIdle.duration = 0.15f;

            // Any -> Dodge
            var anyToDodge = rootStateMachine.AddAnyStateTransition(dodge);
            anyToDodge.AddCondition(AnimatorConditionMode.If, 0, "TriggerDodge");
            anyToDodge.hasExitTime = false;
            anyToDodge.duration = 0.1f;

            var dodgeToIdle = dodge.AddTransition(idle);
            dodgeToIdle.hasExitTime = true;
            dodgeToIdle.exitTime = 0.85f;
            dodgeToIdle.duration = 0.15f;

            // Any -> Block
            var anyToBlock = rootStateMachine.AddAnyStateTransition(block);
            anyToBlock.AddCondition(AnimatorConditionMode.If, 0, "IsBlocking");
            anyToBlock.hasExitTime = false;
            anyToBlock.duration = 0.15f;

            var blockToIdle = block.AddTransition(idle);
            blockToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsBlocking");
            blockToIdle.hasExitTime = false;
            blockToIdle.duration = 0.15f;

            // Any -> HitReact
            var anyToHit = rootStateMachine.AddAnyStateTransition(hitReact);
            anyToHit.AddCondition(AnimatorConditionMode.If, 0, "TriggerHit");
            anyToHit.hasExitTime = false;
            anyToHit.duration = 0.05f;

            var hitToIdle = hitReact.AddTransition(idle);
            hitToIdle.hasExitTime = true;
            hitToIdle.exitTime = 0.9f;
            hitToIdle.duration = 0.15f;

            // Any -> Death
            var anyToDeath = rootStateMachine.AddAnyStateTransition(death);
            anyToDeath.AddCondition(AnimatorConditionMode.If, 0, "TriggerDeath");
            anyToDeath.hasExitTime = false;
            anyToDeath.duration = 0.1f;

            // Jump -> Idle (exit time)
            var jumpToIdle = jump.AddTransition(idle);
            jumpToIdle.hasExitTime = true;
            jumpToIdle.exitTime = 0.9f;
            jumpToIdle.duration = 0.15f;

            UnityEngine.Debug.Log("[AnimatorSetup] Player controller created at " + controllerPath);
        }

        private static void BuildEnemyAnimator(string characterName, string archetypeName)
        {
            string controllerPath = $"{OutputPath}/{archetypeName}Animator.controller";
            var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

            // Enemy parameters
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("TriggerAttack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("TriggerHit", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("TriggerDeath", AnimatorControllerParameterType.Trigger);

            var rootSM = controller.layers[0].stateMachine;

            // Mutant uses Generic rig — humanoid fallback clips won't retarget to it.
            // Only use character-specific clips for Mutant; other enemies can use humanoid fallbacks.
            bool isMutant = characterName.ToLower().Contains("mutant");

            var idle = CreateState(rootSM, "Idle",
                FindClip("Idle", characterName) ?? (isMutant ? null : FindClip("Idle", "")));
            var walk = CreateState(rootSM, "Walk",
                FindClip("Walk", characterName) ?? (isMutant ? null : FindClip("Walk", "")));
            var attack = CreateState(rootSM, "Attack",
                FindClip("Punch", characterName) ??
                FindClip("Attack", characterName) ??
                FindClip("Slash", characterName) ??
                (isMutant ? null : FindClip("Punch", "")));
            var hit = CreateState(rootSM, "HitReact",
                FindClip("Hit", characterName) ?? (isMutant ? null : FindClip("React", "")));
            var death = CreateState(rootSM, "Death",
                FindClip("Dying", characterName) ??
                FindClip("Death", characterName) ??
                (isMutant ? null : FindClip("Dying", "")));

            rootSM.defaultState = idle;

            // Idle -> Walk
            var idleToWalk = idle.AddTransition(walk);
            idleToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            idleToWalk.hasExitTime = false;
            idleToWalk.duration = 0.2f;

            // Walk -> Idle
            var walkToIdle = walk.AddTransition(idle);
            walkToIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
            walkToIdle.hasExitTime = false;
            walkToIdle.duration = 0.2f;

            // Any -> Attack
            var anyToAttack = rootSM.AddAnyStateTransition(attack);
            anyToAttack.AddCondition(AnimatorConditionMode.If, 0, "TriggerAttack");
            anyToAttack.hasExitTime = false;
            anyToAttack.duration = 0.1f;

            // Attack -> Idle
            var attackToIdle = attack.AddTransition(idle);
            attackToIdle.hasExitTime = true;
            attackToIdle.exitTime = 0.9f;
            attackToIdle.duration = 0.2f;

            // Any -> HitReact
            var anyToHit = rootSM.AddAnyStateTransition(hit);
            anyToHit.AddCondition(AnimatorConditionMode.If, 0, "TriggerHit");
            anyToHit.hasExitTime = false;
            anyToHit.duration = 0.05f;

            // HitReact -> Idle
            var hitToIdle = hit.AddTransition(idle);
            hitToIdle.hasExitTime = true;
            hitToIdle.exitTime = 0.9f;
            hitToIdle.duration = 0.2f;

            // Any -> Death
            var anyToDeath = rootSM.AddAnyStateTransition(death);
            anyToDeath.AddCondition(AnimatorConditionMode.If, 0, "TriggerDeath");
            anyToDeath.hasExitTime = false;
            anyToDeath.duration = 0.1f;

            UnityEngine.Debug.Log($"[AnimatorSetup] {archetypeName} controller created at {controllerPath}");
        }

        // --- Utility Methods ---

        private static AnimatorState CreateState(AnimatorStateMachine sm, string name, AnimationClip clip)
        {
            var state = sm.AddState(name);
            if (clip != null)
                state.motion = clip;
            else
                UnityEngine.Debug.LogWarning($"[AnimatorSetup] No clip found for state '{name}'. Assign manually.");
            return state;
        }

        /// <summary>
        /// Searches the Mixamo folder for an animation clip matching the keywords.
        /// </summary>
        private static AnimationClip FindClip(string keyword1, string keyword2)
        {
            string[] guids = AssetDatabase.FindAssets("t:AnimationClip", new[] { AnimPath });
            AnimationClip bestMatch = null;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);

                // Load all sub-assets (clips are embedded in FBX)
                Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(path);
                foreach (Object sub in subAssets)
                {
                    if (!(sub is AnimationClip clip)) continue;
                    if (clip.name.StartsWith("__preview__")) continue;

                    string clipNameLower = clip.name.ToLower();
                    string pathLower = path.ToLower();
                    string combined = clipNameLower + " " + pathLower;

                    bool match1 = string.IsNullOrEmpty(keyword1) || combined.Contains(keyword1.ToLower());
                    bool match2 = string.IsNullOrEmpty(keyword2) || combined.Contains(keyword2.ToLower());

                    if (match1 && match2)
                    {
                        bestMatch = clip;
                        break;
                    }
                }

                if (bestMatch != null) break;
            }

            return bestMatch;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string folderName = Path.GetFileName(path);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
