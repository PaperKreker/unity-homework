using UnityEngine;

namespace SampleGame.Ai
{
    public abstract class MoveState : CharacterState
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
    }
}