using Modules.AI;

namespace SampleGame.Ai
{
    public interface ICharacterCommand
    {
        CommandType Type { get; }

        bool TryExecute(Blackboard blackboard);

        void Complete(Blackboard blackboard);
    }
}
