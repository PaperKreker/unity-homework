using Modules.AI;
using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class MoveCommand : ICharacterCommand
    {
        private readonly Destination _destination;

        public MoveCommand(Vector3 point) => _destination = new Destination(point);
        public MoveCommand(GameObject target) => _destination = new Destination(target);

        public CommandType Type => CommandType.Move;

        public bool TryExecute(Blackboard blackboard)
        {
            if (!_destination.IsValid)
                return false;

            if (_destination.IsTarget)
                blackboard.SetReferenceValue(BlackBoardAPI.Target, _destination.Target);
            else
                blackboard.SetPrimitiveValue(BlackBoardAPI.TargetPosition, _destination.Position);

            return true;
        }

        public void Complete(Blackboard blackboard)
        {
            if (_destination.IsTarget)
                blackboard.DelValue(BlackBoardAPI.Target);
            else
                blackboard.DelValue(BlackBoardAPI.TargetPosition);
        }
    }
}
