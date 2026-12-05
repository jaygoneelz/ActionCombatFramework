using ActionCombat.Combat;
using ActionCombat.Core.StateMachine;
using UnityEngine;
using SM = ActionCombat.Core.StateMachine.StateMachine;

namespace ActionCombat.AI
{
    [RequireComponent(typeof(HealthComponent))]
    public class EnemyController : MonoBehaviour
    {
        [Header("Data Configuration")]
        [SerializeField] private EnemyData enemyData;

        [Header("References")]
        [SerializeField] private HitboxController hitbox;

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
        public Animator Animator { get; private set; }
        public SM DebugStateMachine => stateMachine;
        public EnemyData Data => enemyData;

        private SM stateMachine;

        public EnemyIdleState IdleState { get; private set; }
        public EnemyChaseState ChaseState { get; private set; }
        public EnemyAttackState AttackState { get; private set; }
        public EnemyStaggerState StaggerState { get; private set; }
        public EnemyDeathState DeathState { get; private set; }

        public float LastAttackTime { get; set; }

        private static readonly int SpeedHash = UnityEngine.Animator.StringToHash("Speed");
        private static readonly int TriggerAttackHash = UnityEngine.Animator.StringToHash("TriggerAttack");
        private static readonly int TriggerHitHash = UnityEngine.Animator.StringToHash("TriggerHit");
        private static readonly int TriggerDeathHash = UnityEngine.Animator.StringToHash("TriggerDeath");

        private void Awake()
        {
            Health = GetComponent<HealthComponent>();
            CharController = GetComponent<CharacterController>();
            Animator = GetComponent<Animator>();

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

        private void ApplyBodyColor()
        {
            if (enemyData == null) return;

            Renderer rend = GetComponentInChildren<Renderer>();
            if (rend != null)
            {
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

            IdleState.AddTransition(new Transition(
                "Idle->Chase", ChaseState,
                () => Target != null && DistanceToTarget() < DetectionRange));

            ChaseState.AddTransition(new Transition(
                "Chase->Attack", AttackState,
                () => DistanceToTarget() < AttackRange &&
                      Time.time - LastAttackTime > AttackCooldown));

            ChaseState.AddTransition(new Transition(
                "Chase->Idle", IdleState,
                () => Target == null || DistanceToTarget() > DetectionRange * 1.5f));

            AttackState.AddTransition(new Transition(
                "Attack->Chase", ChaseState,
                () => AttackState.IsComplete));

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

            float dist = DistanceToTarget();
            float stopDist = AttackRange * 0.85f;

            if (dist <= stopDist)
            {
                SetAnimSpeed(0f);
                return;
            }

            Vector3 direction = (Target.position - transform.position);
            direction.y = 0f;
            direction.Normalize();

            Vector3 move = direction * MoveSpeed * Time.deltaTime;
            move.y = -9.81f * Time.deltaTime;
            CharController.Move(move);

            SetAnimSpeed(MoveSpeed);
        }

        public void SetAnimSpeed(float speed)
        {
            if (Animator != null)
                Animator.SetFloat(SpeedHash, speed);
        }

        public void PlayAttackAnim()
        {
            if (Animator != null)
                Animator.SetTrigger(TriggerAttackHash);
        }

        public void PlayHitAnim()
        {
            if (Animator != null)
                Animator.SetTrigger(TriggerHitHash);
        }

        public void PlayDeathAnim()
        {
            if (Animator != null)
                Animator.SetTrigger(TriggerDeathHash);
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
