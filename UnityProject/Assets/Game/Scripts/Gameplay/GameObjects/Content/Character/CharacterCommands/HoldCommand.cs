using Modules.AI;

namespace SampleGame.Ai
{
    public sealed class HoldCommand : ICharacterCommand
    {
        public CommandType Type => CommandType.Hold;

        public bool TryExecute(Blackboard blackboard) => true;

        public void Complete(Blackboard blackboard)
        {
        }
    }
}
