using Modules.AI;
using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class FollowCommand : ICharacterCommand
    {
        private readonly GameObject _target;

        public FollowCommand(GameObject target) => _target = target;

        public CommandType Type => CommandType.Follow;

        public bool TryExecute(Blackboard blackboard)
        {
            if (!_target.IsAlive())
                return false;

            blackboard.SetReferenceValue(BlackBoardAPI.Target, _target);
            return true;
        }

        public void Complete(Blackboard blackboard)
        {
            blackboard.DelValue(BlackBoardAPI.Target);
        }
    }
}
