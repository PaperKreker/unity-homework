using UnityEngine;

namespace SampleGame.Ai
{
    public abstract class EngageState : CharacterState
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

            if (!this.Target && this.DistanceTo(this.HomePosition) <= this.StoppingDistance)
                OnDestinationReached();
        }

        public override void Exit()
        {
            _combat.Exit();
        }

        protected virtual void OnDestinationReached()
        {
        }
    }
}
