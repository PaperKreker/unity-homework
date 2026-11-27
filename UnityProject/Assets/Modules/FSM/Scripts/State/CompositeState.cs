using UnityEngine;

// ReSharper disable ForCanBeConvertedToForeach

namespace Modules.FSM
{
    public sealed class CompositeState : State
    {
        [SerializeField]
        private State[] _states;

        public override void Enter()
        {
            for (int i = 0; i < _states.Length; i++)
                _states[i].Enter();
        }

        public override void Tick(float deltaTime)
        {
            for (int i = 0; i < _states.Length; i++)
                _states[i].Tick(deltaTime);
        }

        public override void Exit()
        {
            for (int i = 0; i < _states.Length; i++)
                _states[i].Exit();
        }
    }
}