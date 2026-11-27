using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class FollowState : MoveState
    {
        public override void Tick(float deltaTime)
        {
            GameObject target = this.Target;
            if (!IsValidEntity(target))
            {
                this.CompleteCommand();
                return;
            }

            this.MoveTo(target.transform.position, this.StoppingDistance, deltaTime);
        }
    }
}
