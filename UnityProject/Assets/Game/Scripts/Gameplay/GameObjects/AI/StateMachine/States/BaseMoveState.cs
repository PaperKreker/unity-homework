using UnityEngine;

namespace SampleGame.Ai
{
    public abstract class BaseMoveState : CharacterState
    {
        private MoveComponent _moveComponent;

        protected override void Awake()
        {
            base.Awake();
            
            _moveComponent = Character.GetComponent<MoveComponent>();
        }
        
        protected bool MoveTo(Vector3 point, float stoppingDistance, float deltaTime)
        {
            Vector3 delta = DeltaTo(point);

            if (delta.magnitude <= stoppingDistance)
                return true;

            _moveComponent.MoveStep(delta.normalized, deltaTime);
            return false;
        }

        protected bool TryGetTargetPosition(out Vector3 position)
        {
            GameObject target = this.Target;
            position = target ? target.transform.position : default;
            return target.IsAlive();
        }
    }
}