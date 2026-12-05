using ActionCombat.Core.StateMachine;
using UnityEngine;

namespace ActionCombat.AI
{
    public class EnemyStaggerState : State
    {
        private EnemyController enemy;
        private float staggerTimer;
        private float staggerDuration;

        public bool IsComplete { get; private set; }

        public EnemyStaggerState(StateMachine stateMachine, EnemyController enemy)
            : base("EnemyStagger", stateMachine)
        {
            this.enemy = enemy;
        }

        public void SetStaggerDuration(float duration)
        {
            staggerDuration = duration;
        }

        public override void Enter()
        {
            base.Enter();
            staggerTimer = 0f;
            IsComplete = false;

            enemy.SetAnimSpeed(0f);
            enemy.PlayHitAnim();
        }

        public override void Execute()
        {
            base.Execute();
            staggerTimer += Time.deltaTime;

            if (staggerTimer >= staggerDuration)
            {
                IsComplete = true;
            }
        }
    }
}
