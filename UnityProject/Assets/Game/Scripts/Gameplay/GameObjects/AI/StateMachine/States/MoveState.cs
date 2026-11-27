using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class MoveState : BaseMoveState
    {
        private bool _isMovingToEntity;

        public override void Enter()
        {
            _isMovingToEntity = this.Target;
        }

        public override void Tick(float deltaTime)
        {
            Vector3 destination = this.TargetPosition;
            if (_isMovingToEntity && !this.TryGetTargetPosition(out destination))
            {
                this.CompleteCommand();
                return;
            }

            if (this.MoveTo(destination, this.StoppingDistance, deltaTime))
                this.CompleteCommand();
        }
    }
}
