using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class AttackTargetState : CharacterState
    {
        [SerializeField] private CombatStateMachine _combat;

        public override void Enter()
        {
            _combat.ChangeState(this.SelectCombatState());
        }

        public override void Tick(float deltaTime)
        {
            if (!this.IsEnemy(this.Target))
            {
                this.CompleteCommand();
                return;
            }

            _combat.TryChangeState(this.SelectCombatState());
            _combat.Tick(deltaTime);
        }

        public override void Exit()
        {
            _combat.Exit();
        }
    }
}
