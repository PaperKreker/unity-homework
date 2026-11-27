namespace SampleGame.Ai
{
    public sealed class CombatReturnState : BaseMoveState
    {
        public override void Tick(float deltaTime)
        {
            this.MoveTo(this.HomePosition, this.StoppingDistance, deltaTime);
        }
    }
}
