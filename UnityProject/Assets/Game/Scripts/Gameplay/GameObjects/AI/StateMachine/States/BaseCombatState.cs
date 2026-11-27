using UnityEngine;

namespace SampleGame.Ai
{
    public abstract class BaseCombatState : CharacterState
    {
        [SerializeField] private CombatStateMachine _combat;

        public override void Enter()
        {
            _combat.ChangeState(this.SelectCombatState());
        }

        public override void Tick(float deltaTime)
        {
            _combat.TryChangeState(this.SelectCombatState());
            _combat.Tick(deltaTime);
        }

        public override void Exit()
        {
            _combat.Exit();
        }

        private CombatStateType SelectCombatState()
        {
            GameObject target = this.Target;
            if (!this.IsEnemy(target))
                return CombatStateType.Return;

            return this.IsInShootingRange(target) ? CombatStateType.Attack : CombatStateType.Chase;
        }
    }
}
