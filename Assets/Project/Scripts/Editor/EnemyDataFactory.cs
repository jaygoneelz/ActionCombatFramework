using UnityEngine;
using UnityEditor;
using System.IO;

namespace ActionCombat.Editor
{
    /// <summary>
    /// Creates EnemyData ScriptableObjects for each archetype
    /// with balanced, portfolio-ready combat stats.
    /// </summary>
    public static class EnemyDataFactory
    {
        private const string OutputPath = "Assets/Project/ScriptableObjects";

        [MenuItem("ActionCombat/Create Enemy Data Assets")]
        public static void CreateAll()
        {
            EnsureFolder(OutputPath);

            // === HeavyBrute (Mutant) ===
            // Slow, tanky, hits hard — teaches player to dodge
            CreateData("HeavyBrute", new Color(0.5f, 0.15f, 0.1f),
                maxHealth: 120f,
                moveSpeed: 2.5f,
                rotationSpeed: 5f,
                detectionRange: 12f,
                attackRange: 2.5f,
                attackCooldown: 2.5f,
                attackDamage: 30f,
                attackStagger: 0.8f);

            // === FastRusher (Vampire) ===
            // Quick, fragile, aggressive — tests reaction time
            CreateData("FastRusher", new Color(0.15f, 0.1f, 0.3f),
                maxHealth: 40f,
                moveSpeed: 6f,
                rotationSpeed: 12f,
                detectionRange: 15f,
                attackRange: 1.8f,
                attackCooldown: 0.8f,
                attackDamage: 12f,
                attackStagger: 0.2f);

            // === MeleeGrunt (Paladin) ===
            // Balanced, predictable — the "training dummy" enemy
            CreateData("MeleeGrunt", new Color(0.25f, 0.25f, 0.2f),
                maxHealth: 60f,
                moveSpeed: 3.5f,
                rotationSpeed: 8f,
                detectionRange: 10f,
                attackRange: 2f,
                attackCooldown: 1.5f,
                attackDamage: 15f,
                attackStagger: 0.4f);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            UnityEngine.Debug.Log("[EnemyDataFactory] All enemy data assets created.");
        }

        private static void CreateData(string name, Color color,
            float maxHealth, float moveSpeed, float rotationSpeed,
            float detectionRange, float attackRange, float attackCooldown,
            float attackDamage, float attackStagger)
        {
            string assetPath = $"{OutputPath}/EnemyData_{name}.asset";

            // Check if already exists
            var existing = AssetDatabase.LoadAssetAtPath<ActionCombat.AI.EnemyData>(assetPath);
            if (existing != null)
            {
                UnityEngine.Debug.Log($"[EnemyDataFactory] {name} already exists, updating values.");
                existing.enemyName = name;
                existing.bodyColor = color;
                existing.maxHealth = maxHealth;
                existing.moveSpeed = moveSpeed;
                existing.rotationSpeed = rotationSpeed;
                existing.detectionRange = detectionRange;
                existing.attackRange = attackRange;
                existing.attackCooldown = attackCooldown;
                existing.attackDamage = attackDamage;
                existing.attackStagger = attackStagger;
                EditorUtility.SetDirty(existing);
                return;
            }

            var data = ScriptableObject.CreateInstance<ActionCombat.AI.EnemyData>();
            data.enemyName = name;
            data.bodyColor = color;
            data.maxHealth = maxHealth;
            data.moveSpeed = moveSpeed;
            data.rotationSpeed = rotationSpeed;
            data.detectionRange = detectionRange;
            data.attackRange = attackRange;
            data.attackCooldown = attackCooldown;
            data.attackDamage = attackDamage;
            data.attackStagger = attackStagger;

            AssetDatabase.CreateAsset(data, assetPath);
            UnityEngine.Debug.Log($"[EnemyDataFactory] Created {name} at {assetPath}");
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
