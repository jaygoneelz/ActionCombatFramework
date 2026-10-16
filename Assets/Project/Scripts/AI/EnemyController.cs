using ActionCombat.Combat;
using ActionCombat.Core.StateMachine;
using UnityEngine;
using SM = ActionCombat.Core.StateMachine.StateMachine;

namespace ActionCombat.AI
{
    /// <summary>
    /// Enemy orchestrator. Uses data-driven EnemyData ScriptableObjects
    /// for per-archetype configuration. Same FSM pattern as player.
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    public class EnemyController : MonoBehaviour
    {
        [Header("Data Configuration")]
        [SerializeField] private EnemyData enemyData;

        [Header("References")]
        [SerializeField] private HitboxController hitbox;

        // Properties — use EnemyData values with fallback defaults
        public float DetectionRange => enemyData != null ? enemyData.detectionRange : 10f;
        public float AttackRange => enemyData != null ? enemyData.attackRange : 2f;
        public float MoveSpeed => enemyData != null ? enemyData.moveSpeed : 3.5f;
        public float RotationSpeed => enemyData != null ? enemyData.rotationSpeed : 8f;
        public float AttackCooldown => enemyData != null ? enemyData.attackCooldown : 1.5f;
        public float AttackDamage => enemyData != null ? enemyData.attackDamage : 15f;
        public float AttackStagger => enemyData != null ? enemyData.attackStagger : 0.4f;
        public HitboxController Hitbox => hitbox;
        public HealthComponent Health { get; private set; }
        public Transform Target { get; set; }
        public CharacterController CharController { get; private set; }
        public SM DebugStateMachine => stateMachine;
        public EnemyData Data => enemyData;

        private SM stateMachine;

        // States
        public EnemyIdleState IdleState { get; private set; }
        public EnemyChaseState ChaseState { get; private set; }
        public EnemyAttackState AttackState { get; private set; }
        public EnemyStaggerState StaggerState { get; private set; }
        public EnemyDeathState DeathState { get; private set; }

        // Shared timers
        public float LastAttackTime { get; set; }

        private void Awake()
        {
            Health = GetComponent<HealthComponent>();
            CharController = GetComponent<CharacterController>();

            // Apply data-driven health
            if (enemyData != null)
            {
                Health.SetMaxHealth(enemyData.maxHealth);
                gameObject.name = enemyData.enemyName;
            }

            Health.OnDamaged += OnDamaged;
            Health.OnDeath += OnDeath;

            ApplyBodyColor();
            InitialiseStateMachine();
        }

        private void Start()
        {
            var player = FindObjectOfType<ActionCombat.Player.PlayerController>();
            if (player != null)
                Target = player.transform;
        }

        /// <summary>
        /// Apply body colour from EnemyData to the child renderer.
        /// Creates a new material instance to avoid shared material issues.
        /// </summary>
        private void ApplyBodyColor()
        {
            if (enemyData == null) return;

            Renderer rend = GetComponentInChildren<Renderer>();
            if (rend != null)
            {
                // Create instance so we don't modify the shared material
                Material mat = new Material(rend.sharedMaterial);
                mat.color = enemyData.bodyColor;
                rend.material = mat;
            }
        }

        private void InitialiseStateMachine()
        {
            stateMachine = new SM();

            IdleState = new EnemyIdleState(stateMachine, this);
            ChaseState = new EnemyChaseState(stateMachine, this);
            AttackState = new EnemyAttackState(stateMachine, this);
            StaggerState = new EnemyStaggerState(stateMachine, this);
            DeathState = new EnemyDeathState(stateMachine, this);

            // Idle: detect player -> chase
            IdleState.AddTransition(new Transition(
                "Idle->Chase", ChaseState,
                () => Target != null && DistanceToTarget() < DetectionRange));

            // Chase: in range -> attack, lost target -> idle
            ChaseState.AddTransition(new Transition(
                "Chase->Attack", AttackState,
                () => DistanceToTarget() < AttackRange &&
                      Time.time - LastAttackTime > AttackCooldown));

            ChaseState.AddTransition(new Transition(
                "Chase->Idle", IdleState,
                () => Target == null || DistanceToTarget() > DetectionRange * 1.5f));

            // Attack: complete -> chase
            AttackState.AddTransition(new Transition(
                "Attack->Chase", ChaseState,
                () => AttackState.IsComplete));

            // Stagger: complete -> chase
            StaggerState.AddTransition(new Transition(
                "Stagger->Chase", ChaseState,
                () => StaggerState.IsComplete && Health.IsAlive));

            stateMachine.Initialise(IdleState);
        }

        private void Update()
        {
            if (!Health.IsAlive) return;
            stateMachine.Update();
        }

        public float DistanceToTarget()
        {
            if (Target == null) return float.MaxValue;
            return Vector3.Distance(transform.position, Target.position);
        }

        public void RotateTowardsTarget()
        {
            if (Target == null) return;
            Vector3 direction = (Target.position - transform.position);
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f) return;

            Quaternion targetRot = Quaternion.LookRotation(direction.normalized);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, targetRot, RotationSpeed * Time.deltaTime);
        }

        public void MoveTowardsTarget()
        {
            if (Target == null || CharController == null) return;

            Vector3 direction = (Target.position - transform.position);
            direction.y = 0f;
            direction.Normalize();

            Vector3 move = direction * MoveSpeed * Time.deltaTime;
            move.y = -9.81f * Time.deltaTime; // gravity
            CharController.Move(move);
        }

        private void OnDamaged(DamageData data)
        {
            if (!Health.IsAlive) return;
            StaggerState.SetStaggerDuration(data.StaggerDuration);
            stateMachine.ForceState(StaggerState, "TookDamage");
        }

        private void OnDeath()
        {
            stateMachine.ForceState(DeathState, "Died");
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 1f, 0f, 0.2f);
            Gizmos.DrawWireSphere(transform.position, DetectionRange);

            Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, AttackRange);
        }

        private void OnDestroy()
        {
            if (Health != null)
            {
                Health.OnDamaged -= OnDamaged;
                Health.OnDeath -= OnDeath;
            }
        }
    }
}
