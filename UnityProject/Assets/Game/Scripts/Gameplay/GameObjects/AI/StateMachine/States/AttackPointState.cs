namespace SampleGame.Ai
{
    public sealed class AttackPointState : EngageState
    {
        protected override void OnDestinationReached()
        {
            this.CompleteCommand();
        }
    }
}
