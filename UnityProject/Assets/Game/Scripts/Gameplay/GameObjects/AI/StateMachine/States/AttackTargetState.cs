namespace SampleGame.Ai
{
    public sealed class AttackTargetState : BaseCombatState
    {
        public override void Tick(float deltaTime)
        {
            if (!this.IsEnemy(this.Target))
            {
                this.CompleteCommand();
                return;
            }

            base.Tick(deltaTime);
        }
    }
}
