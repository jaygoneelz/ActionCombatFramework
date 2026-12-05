using ActionCombat.Core.StateMachine;

namespace ActionCombat.AI
{
    public class EnemyIdleState : State
    {
        private EnemyController enemy;

        public EnemyIdleState(StateMachine stateMachine, EnemyController enemy)
            : base("EnemyIdle", stateMachine)
        {
            this.enemy = enemy;
        }

        public override void Enter()
        {
            base.Enter();
            enemy.SetAnimSpeed(0f);
        }

        public override void Execute()
        {
            base.Execute();
            enemy.SetAnimSpeed(0f);
        }
    }
}
