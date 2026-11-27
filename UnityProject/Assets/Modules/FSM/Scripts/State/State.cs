using UnityEngine;

namespace Modules.FSM
{
    public abstract partial class State : MonoBehaviour
    {
        public abstract void Enter();

        public abstract void Tick(float deltaTime);

        public abstract void Exit();
    }
}