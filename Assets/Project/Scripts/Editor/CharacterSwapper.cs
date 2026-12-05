using UnityEngine;
using UnityEditor;
using System.IO;

namespace ActionCombat.Editor
{
    /// <summary>
    /// Replaces primitive placeholder GameObjects with Mixamo character prefabs.
    /// Creates prefabs from imported FBX models with the correct components.
    ///
    /// Usage: ActionCombat > Character Setup > Create Character Prefabs
    ///        ActionCombat > Character Setup > Swap Scene Characters
    /// </summary>
    public static class CharacterSwapper
    {
        private const string MixamoPath = "Assets/Project/Art/Mixamo";
        private const string PrefabPath = "Assets/Project/Art/Prefabs";
        private const string MatPath    = "Assets/Project/Art/Materials";

        [MenuItem("ActionCombat/Character Setup/Create Character Prefabs")]
        public static void CreatePrefabs()
        {
            EnsureFolder(PrefabPath);

            CreatePlayerPrefab();
            CreateEnemyPrefab("Mutant",              "HeavyBrute",  1.2f);
            CreateEnemyPrefab("Vampire A Lusth",     "FastRusher",  1.0f);
            CreateEnemyPrefab("Paladin J Nordstrom", "MeleeGrunt",  1.0f);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            UnityEngine.Debug.Log("[CharacterSwapper] All character prefabs created.");
        }

        [MenuItem("ActionCombat/Character Setup/Swap Scene Characters")]
        public static void SwapSceneCharacters()
        {
            SwapPlayer();
            SwapEnemies();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            UnityEngine.Debug.Log("[CharacterSwapper] Scene characters swapped to Mixamo models.");
        }

        // ==================
        //  PLAYER PREFAB
        // ==================
        private static void CreatePlayerPrefab()
        {
            GameObject fbxModel = FindFBXModel("Y Bot");
            if (fbxModel == null)
            {
                UnityEngine.Debug.LogWarning("[CharacterSwapper] Y Bot FBX not found in Mixamo folder.");
                return;
            }

            string prefabPath = PrefabPath + "/Player.prefab";

            // Instantiate the model
            var instance = Object.Instantiate(fbxModel);
            instance.name = "Player";

            // Add required components (preserving existing if upgrading)
            EnsureComponent<CharacterController>(instance, cc =>
            {
                cc.center = new Vector3(0, 0.9f, 0);
                cc.height = 1.8f;
                cc.radius = 0.3f;
            });

            EnsureComponent<ActionCombat.Player.PlayerController>(instance);
            EnsureComponent<ActionCombat.Player.PlayerMovement>(instance);
            EnsureComponent<ActionCombat.Player.PlayerInputHandler>(instance);
            EnsureComponent<ActionCombat.Player.PlayerAnimator>(instance);
            EnsureComponent<ActionCombat.Combat.HealthComponent>(instance);

            // Set animator controller if it exists
            var animator = instance.GetComponent<Animator>();
            if (animator != null)
            {
                var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                    "Assets/Project/Art/Animations/PlayerAnimator.controller");
                if (controller != null)
                    animator.runtimeAnimatorController = controller;
            }

            // Save prefab
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
                AssetDatabase.DeleteAsset(prefabPath);

            PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
            Object.DestroyImmediate(instance);
            UnityEngine.Debug.Log("[CharacterSwapper] Player prefab created.");
        }

        // ==================
        //  ENEMY PREFAB
        // ==================
        private static void CreateEnemyPrefab(string mixamoName, string archetypeName, float scale)
        {
            GameObject fbxModel = FindFBXModel(mixamoName);
            if (fbxModel == null)
            {
                UnityEngine.Debug.LogWarning($"[CharacterSwapper] {mixamoName} FBX not found. Creating placeholder prefab.");
                // Create a capsule placeholder
                fbxModel = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                fbxModel.name = archetypeName;
            }

            string prefabPath = $"{PrefabPath}/{archetypeName}.prefab";
            var instance = Object.Instantiate(fbxModel);
            instance.name = archetypeName;
            instance.transform.localScale = Vector3.one * scale;

            // Tag and layer
            instance.tag = "Enemy";

            EnsureComponent<CharacterController>(instance, cc =>
            {
                cc.center = new Vector3(0, 0.9f * scale, 0);
                cc.height = 1.8f * scale;
                cc.radius = 0.3f * scale;
            });

            EnsureComponent<ActionCombat.Combat.HealthComponent>(instance);
            EnsureComponent<ActionCombat.AI.EnemyController>(instance);

            // Assign enemy data if it exists
            string dataPath = $"Assets/Project/ScriptableObjects/EnemyData_{archetypeName}.asset";
            var data = AssetDatabase.LoadAssetAtPath<ActionCombat.AI.EnemyData>(dataPath);
            if (data != null)
            {
                var enemyCtrl = instance.GetComponent<ActionCombat.AI.EnemyController>();
                // Data is assigned via serialized field — set via SerializedObject
                var so = new SerializedObject(enemyCtrl);
                var dataProp = so.FindProperty("enemyData");
                if (dataProp != null)
                {
                    dataProp.objectReferenceValue = data;
                    so.ApplyModifiedProperties();
                }
            }

            // Set animator controller
            var animator = instance.GetComponent<Animator>();
            if (animator == null) animator = instance.AddComponent<Animator>();
            var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                $"Assets/Project/Art/Animations/{archetypeName}Animator.controller");
            if (controller != null)
                animator.runtimeAnimatorController = controller;

            // Apply enemy material
            var mat = AssetDatabase.LoadAssetAtPath<Material>($"{MatPath}/M_Enemy_{archetypeName}.mat");
            if (mat != null)
            {
                foreach (var rend in instance.GetComponentsInChildren<Renderer>())
                {
                    var mats = rend.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++) mats[i] = mat;
                    rend.sharedMaterials = mats;
                }
            }

            // Hurtbox (child collider)
            if (instance.GetComponentInChildren<ActionCombat.Combat.HurtboxController>() == null)
            {
                var hurtboxGO = new GameObject("Hurtbox");
                hurtboxGO.transform.SetParent(instance.transform);
                hurtboxGO.transform.localPosition = new Vector3(0, 0.9f, 0);
                var col = hurtboxGO.AddComponent<CapsuleCollider>();
                col.height = 1.8f;
                col.radius = 0.4f;
                col.isTrigger = true;
                hurtboxGO.AddComponent<ActionCombat.Combat.HurtboxController>();
                hurtboxGO.layer = LayerMask.NameToLayer("Default");
            }

            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
                AssetDatabase.DeleteAsset(prefabPath);

            PrefabUtility.SaveAsPrefabAsset(instance, prefabPath);
            Object.DestroyImmediate(instance);

            // Also destroy the placeholder if we created one
            if (fbxModel.scene.IsValid())
                Object.DestroyImmediate(fbxModel);

            UnityEngine.Debug.Log($"[CharacterSwapper] {archetypeName} prefab created.");
        }

        // ==================
        //  SCENE SWAPPING
        // ==================
        private static void SwapPlayer()
        {
            var existingPlayer = Object.FindObjectOfType<ActionCombat.Player.PlayerController>();
            if (existingPlayer == null)
            {
                UnityEngine.Debug.LogWarning("[CharacterSwapper] No PlayerController found in scene.");
                return;
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath + "/Player.prefab");
            if (prefab == null)
            {
                UnityEngine.Debug.LogWarning("[CharacterSwapper] Player prefab not found. Run 'Create Character Prefabs' first.");
                return;
            }

            Vector3 pos = existingPlayer.transform.position;
            Quaternion rot = existingPlayer.transform.rotation;

            Object.DestroyImmediate(existingPlayer.gameObject);

            var newPlayer = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            newPlayer.transform.position = pos;
            newPlayer.transform.rotation = rot;

            UnityEngine.Debug.Log("[CharacterSwapper] Player swapped to Mixamo model.");
        }

        private static void SwapEnemies()
        {
            var enemies = Object.FindObjectsOfType<ActionCombat.AI.EnemyController>();
            foreach (var enemy in enemies)
            {
                string archetypeName = "MeleeGrunt"; // default
                var data = enemy.Data;
                if (data != null)
                {
                    string n = data.enemyName.ToLower();
                    if (n.Contains("heavy") || n.Contains("brute") || n.Contains("mutant"))
                        archetypeName = "HeavyBrute";
                    else if (n.Contains("fast") || n.Contains("rush") || n.Contains("vampire"))
                        archetypeName = "FastRusher";
                }

                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabPath}/{archetypeName}.prefab");
                if (prefab == null) continue;

                Vector3 pos = enemy.transform.position;
                Quaternion rot = enemy.transform.rotation;

                Object.DestroyImmediate(enemy.gameObject);

                var newEnemy = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                newEnemy.transform.position = pos;
                newEnemy.transform.rotation = rot;
            }

            UnityEngine.Debug.Log("[CharacterSwapper] Enemies swapped to Mixamo models.");
        }

        // ==================
        //  UTILITY
        // ==================
        private static GameObject FindFBXModel(string searchName)
        {
            string[] guids = AssetDatabase.FindAssets(searchName + " t:Model", new[] { MixamoPath });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string name = Path.GetFileNameWithoutExtension(path).ToLower();
                if (name.Contains(searchName.ToLower()))
                {
                    return AssetDatabase.LoadAssetAtPath<GameObject>(path);
                }
            }
            return null;
        }

        private static T EnsureComponent<T>(GameObject go, System.Action<T> configure = null) where T : Component
        {
            T comp = go.GetComponent<T>();
            if (comp == null) comp = go.AddComponent<T>();
            configure?.Invoke(comp);
            return comp;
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
