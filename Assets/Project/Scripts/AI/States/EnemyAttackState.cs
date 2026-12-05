using ActionCombat.Core.StateMachine;
using UnityEngine;

namespace ActionCombat.AI
{
    public class EnemyAttackState : State
    {
        private EnemyController enemy;
        private float attackTimer;
        private float attackDuration;
        private bool hitboxActivated;

        public bool IsComplete { get; private set; }

        public EnemyAttackState(StateMachine stateMachine, EnemyController enemy)
            : base("EnemyAttack", stateMachine)
        {
            this.enemy = enemy;
        }

        public override void Enter()
        {
            base.Enter();
            attackTimer = 0f;
            IsComplete = false;
            hitboxActivated = false;
            enemy.LastAttackTime = Time.time;

            // Face target before swinging
            enemy.RotateTowardsTarget();
            enemy.SetAnimSpeed(0f);

            // Drive the animator
            enemy.PlayAttackAnim();

            // Scale duration by attack cooldown so heavier enemies swing slower
            attackDuration = Mathf.Max(0.9f, enemy.AttackCooldown * 0.6f);
        }

        public override void Execute()
        {
            base.Execute();
            attackTimer += Time.deltaTime;

            float progress = attackTimer / attackDuration;

            // Small lunge forward during 15-40% of attack
            if (progress > 0.15f && progress < 0.4f)
            {
                if (enemy.CharController != null)
                {
                    Vector3 fwd = enemy.transform.forward * 2f * Time.deltaTime;
                    fwd.y = -9.81f * Time.deltaTime;
                    enemy.CharController.Move(fwd);
                }
            }

            // Activate hitbox at 25% of attack
            if (!hitboxActivated && progress >= 0.25f)
            {
                hitboxActivated = true;
                if (enemy.Hitbox != null)
                    enemy.Hitbox.EnableHitbox(enemy.AttackDamage, enemy.AttackStagger);
            }

            // Deactivate hitbox at 50%
            if (hitboxActivated && progress >= 0.5f)
            {
                if (enemy.Hitbox != null)
                    enemy.Hitbox.DisableHitbox();
                hitboxActivated = false;
            }

            if (attackTimer >= attackDuration)
            {
                IsComplete = true;
            }
        }

        public override void Exit()
        {
            base.Exit();
            if (enemy.Hitbox != null)
                enemy.Hitbox.DisableHitbox();
        }
    }
}
