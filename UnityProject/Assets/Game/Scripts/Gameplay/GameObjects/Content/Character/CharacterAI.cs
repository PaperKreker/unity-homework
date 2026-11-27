using System.Collections.Generic;
using Modules.AI;
using UnityEngine;

namespace SampleGame.Ai
{
    public class CharacterAI : MonoBehaviour
    {
        [SerializeField] private Blackboard _blackboard;
        [SerializeField] private Character _character;
        [SerializeField] private CharacterStateMachine _stateMachine;

        public ICharacterCommand CurrentCommand { get; private set; }
        private readonly Queue<ICharacterCommand> _queue = new();

        private void Awake()
        {
            ResetBlackboard();
        }

        private void Start()
        {
            _stateMachine.Enter();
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
            if (enqueue && CurrentCommand != null)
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
            ResetBlackboard();

            if (!command.TryExecute(_blackboard))
                return false;

            CurrentCommand = command;
            _stateMachine.ChangeState((BlackBoardAPI.CommandType)_blackboard.GetValue(BlackBoardAPI.Command));
            return true;
        }

        private void EnterIdle()
        {
            CurrentCommand = null;
            ResetBlackboard();
            _stateMachine.ChangeState(BlackBoardAPI.CommandType.None);
        }

        private void ResetBlackboard()
        {
            _blackboard.SetPrimitiveValue(BlackBoardAPI.Command, (int)BlackBoardAPI.CommandType.None);
            _blackboard.SetReferenceValue(BlackBoardAPI.Target, _character.gameObject);
            _blackboard.SetPrimitiveValue(BlackBoardAPI.TargetPosition, _character.transform.position);
            _blackboard.SetPrimitiveValue(BlackBoardAPI.HomePosition, _character.transform.position);
        }
    }
}
