using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class FollowState : BaseMoveState
    {
        public override void Tick(float deltaTime)
        {
            if (!this.TryGetTargetPosition(out Vector3 position))
            {
                this.CompleteCommand();
                return;
            }

            this.MoveTo(position, this.StoppingDistance, deltaTime);
        }
    }
}
