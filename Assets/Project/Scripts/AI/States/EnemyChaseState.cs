using ActionCombat.Core.StateMachine;

namespace ActionCombat.AI
{
    public class EnemyChaseState : State
    {
        private EnemyController enemy;

        public EnemyChaseState(StateMachine stateMachine, EnemyController enemy)
            : base("EnemyChase", stateMachine)
        {
            this.enemy = enemy;
        }

        public override void Enter()
        {
            base.Enter();
        }

        public override void Execute()
        {
            base.Execute();
            enemy.RotateTowardsTarget();
            enemy.MoveTowardsTarget();
        }

        public override void Exit()
        {
            base.Exit();
            enemy.SetAnimSpeed(0f);
        }
    }
}
