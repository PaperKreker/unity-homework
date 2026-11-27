namespace SampleGame.Ai
{
    public abstract class EngageState : BaseCombatState
    {
        public override void Enter()
        {
            this.Target = this.Enemy;
            base.Enter();
        }

        public override void Tick(float deltaTime)
        {
            this.Target = this.Enemy;
            base.Tick(deltaTime);

            if (!this.Target && this.DistanceTo(this.HomePosition) <= this.StoppingDistance)
                OnDestinationReached();
        }

        protected virtual void OnDestinationReached()
        {
        }
    }
}
