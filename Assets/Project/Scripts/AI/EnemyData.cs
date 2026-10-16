using UnityEngine;

namespace ActionCombat.AI
{
    /// <summary>
    /// Data-driven enemy configuration. Create one per enemy archetype.
    /// Separates data from behaviour — balancing becomes asset editing, not code changes.
    /// </summary>
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "ActionCombat/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("Identity")]
        public string enemyName = "Enemy";
        public Color bodyColor = Color.red;

        [Header("Health")]
        public float maxHealth = 50f;

        [Header("Movement")]
        public float moveSpeed = 3.5f;
        public float rotationSpeed = 8f;

        [Header("Detection")]
        public float detectionRange = 10f;

        [Header("Combat")]
        public float attackRange = 2f;
        public float attackCooldown = 1.5f;
        public float attackDamage = 15f;
        public float attackStagger = 0.4f;
    }
}
