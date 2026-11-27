using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class MoveToDestinationState : MoveState
    {
        private bool _isMovingToEntity;

        public override void Enter()
        {
            _isMovingToEntity = this.Target;
        }

        public override void Tick(float deltaTime)
        {
            Vector3 destination;
            if (_isMovingToEntity)
            {
                GameObject target = this.Target;
                if (!IsValidEntity(target))
                {
                    this.CompleteCommand();
                    return;
                }

                destination = target.transform.position;
            }
            else
            {
                destination = this.TargetPosition;
            }

            if (this.MoveTo(destination, this.StoppingDistance, deltaTime))
            {
                this.CompleteCommand();
            }
        }
    }
}
