using System.Collections.Generic;
using Modules.AI;
using UnityEngine;

namespace SampleGame.Ai
{
    public class CharacterAI : MonoBehaviour
    {
        [SerializeField] private Blackboard _blackboard;
        [SerializeField] private CharacterStateMachine _stateMachine;

        public ICharacterCommand CurrentCommand { get; private set; }

        private readonly ICharacterCommand _idleCommand = new IdleCommand();
        private readonly Queue<ICharacterCommand> _queue = new();

        private bool IsIdle => CurrentCommand == _idleCommand;

        private void Start()
        {
            EnterIdle();
        }

        private void Update()
        {
            _stateMachine.Tick(Time.deltaTime);
        }

        public void Stop()
        {
            _queue.Clear();
            EnterIdle();
        }

        public void Execute(ICharacterCommand command, bool enqueue)
        {
            if (enqueue && !IsIdle)
            {
                _queue.Enqueue(command);
                return;
            }

            _queue.Clear();
            if (!StartCommand(command))
                EnterIdle();
        }

        public void CompleteCommand()
        {
            while (_queue.Count > 0)
            {
                if (StartCommand(_queue.Dequeue()))
                    return;
            }

            EnterIdle();
        }

        private bool StartCommand(ICharacterCommand command)
        {
            CurrentCommand?.Complete(_blackboard);
            CurrentCommand = null;

            if (!command.TryExecute(_blackboard))
                return false;

            CurrentCommand = command;
            _stateMachine.ChangeState(command.Type);
            return true;
        }

        private void EnterIdle()
        {
            StartCommand(_idleCommand);
        }
    }
}
