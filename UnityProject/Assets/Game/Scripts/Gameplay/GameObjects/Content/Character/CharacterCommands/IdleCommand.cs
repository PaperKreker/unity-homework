using Modules.AI;
using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class IdleCommand : ICharacterCommand
    {
        public CommandType Type => CommandType.None;

        public bool TryExecute(Blackboard blackboard)
        {
            GameObject character = blackboard.GetValue(BlackBoardAPI.Character);
            blackboard.SetPrimitiveValue(BlackBoardAPI.HomePosition, character.transform.position);
            return true;
        }

        public void Complete(Blackboard blackboard)
        {
            blackboard.DelValue(BlackBoardAPI.Target);
            blackboard.DelValue(BlackBoardAPI.HomePosition);
        }
    }
}
