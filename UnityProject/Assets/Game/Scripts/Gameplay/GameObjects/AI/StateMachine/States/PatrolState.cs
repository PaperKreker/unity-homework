namespace SampleGame.Ai
{
    public sealed class PatrolState : EngageState
    {
        public override void Tick(float deltaTime)
        {
            if (this.AI.CurrentCommand is not PatrolCommand patrol || !patrol.TryUpdateCurrentPoint(this.Blackboard))
            {
                this.CompleteCommand();
                return;
            }

            base.Tick(deltaTime);
        }

        protected override void OnDestinationReached()
        {
            if (this.AI.CurrentCommand is PatrolCommand patrol && patrol.TryMoveNext(this.Blackboard))
                return;

            this.CompleteCommand();
        }
    }
}
