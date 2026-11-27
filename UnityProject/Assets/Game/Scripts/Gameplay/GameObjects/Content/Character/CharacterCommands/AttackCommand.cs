using Modules.AI;
using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class AttackCommand : ICharacterCommand
    {
        private readonly Destination _destination;

        public AttackCommand(Vector3 point) => _destination = new Destination(point);
        public AttackCommand(GameObject target) => _destination = new Destination(target);

        public CommandType Type => _destination.IsTarget ? CommandType.AttackTarget : CommandType.AttackPoint;

        public bool TryExecute(Blackboard blackboard)
        {
            if (!_destination.IsTarget)
            {
                blackboard.SetPrimitiveValue(BlackBoardAPI.HomePosition, _destination.Position);
                return true;
            }

            GameObject character = blackboard.GetValue(BlackBoardAPI.Character);
            if (!_destination.Target.IsEnemyOf(character.GetComponent<TeamComponent>()))
                return false;

            blackboard.SetReferenceValue(BlackBoardAPI.Target, _destination.Target);
            return true;
        }

        public void Complete(Blackboard blackboard)
        {
            blackboard.DelValue(BlackBoardAPI.Target);

            if (!_destination.IsTarget)
                blackboard.DelValue(BlackBoardAPI.HomePosition);
        }
    }
}
