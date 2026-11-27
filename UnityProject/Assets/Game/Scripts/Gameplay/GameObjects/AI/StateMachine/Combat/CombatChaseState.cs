using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class CombatChaseState : MoveState
    {
        public override void Tick(float deltaTime)
        {
            GameObject target = this.Target;
            if (target)
                this.MoveTo(target.transform.position, this.ShootingDistance, deltaTime);
        }
    }
}
