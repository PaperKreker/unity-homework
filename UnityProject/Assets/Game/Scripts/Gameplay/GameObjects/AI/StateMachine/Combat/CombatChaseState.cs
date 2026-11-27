using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class CombatChaseState : BaseMoveState
    {
        public override void Tick(float deltaTime)
        {
            GameObject target = this.Target;
            if (target)
                this.MoveTo(target.transform.position, this.ShootingDistance, deltaTime);
        }
    }
}
