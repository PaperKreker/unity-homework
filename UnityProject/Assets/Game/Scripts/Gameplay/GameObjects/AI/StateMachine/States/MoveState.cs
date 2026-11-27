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
            if (!this.TryGetDestination(out Vector3 destination))
            {
                this.CompleteCommand();
                return;
            }

            if (this.MoveTo(destination, this.StoppingDistance, deltaTime))
                this.CompleteCommand();
        }

        private bool TryGetDestination(out Vector3 destination)
        {
            if (_isMovingToEntity)
                return this.TryGetTargetPosition(out destination);

            destination = this.TargetPosition;
            return true;
        }
    }
}
