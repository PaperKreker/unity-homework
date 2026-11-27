using Modules.AI;
using UnityEngine;
using UnityEngine.Events;

namespace Modules.FSM
{
    public sealed class DecoratorState : State
    {
        [Header("Decorator")]
        [SerializeField]
        private State _origin;

        [SerializeField]
        private UnityEvent _enterEvent;
        
        [SerializeField]
        private UnityEvent _exitEvent;
        
        [SerializeReference]
        private IAction _onEnter;
        
        [SerializeReference]
        private IAction _onExit;

        public override void Enter()
        {
            _enterEvent.Invoke();
            _onEnter?.Invoke();
            _origin.Enter();
        }

        public override void Tick(float deltaTime)
        {
            _origin.Tick(deltaTime);
        }

        public override void Exit()
        {
            _exitEvent.Invoke();
            _origin.Exit();
            _onExit?.Invoke();
        }
    }
}