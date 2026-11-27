using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class HoldState : CharacterState
    {
        public override void Tick(float deltaTime)
        {
            GameObject enemy = this.Enemy;
            if (enemy && this.IsInShootingRange(enemy))
                this.Attack(enemy);
        }
    }
}
