using ActionCombat.Core.StateMachine;
using UnityEngine;

namespace ActionCombat.AI
{
    public class EnemyDeathState : State
    {
        private EnemyController enemy;

        public EnemyDeathState(StateMachine stateMachine, EnemyController enemy)
            : base("EnemyDeath", stateMachine)
        {
            this.enemy = enemy;
        }

        public override void Enter()
        {
            base.Enter();
            enemy.SetAnimSpeed(0f);
            enemy.PlayDeathAnim();

            // Disable the character controller so the body doesn't block
            if (enemy.CharController != null)
                enemy.CharController.enabled = false;

            Object.Destroy(enemy.gameObject, 3f);
        }

        public override void Execute()
        {
            base.Execute();
        }
    }
}
