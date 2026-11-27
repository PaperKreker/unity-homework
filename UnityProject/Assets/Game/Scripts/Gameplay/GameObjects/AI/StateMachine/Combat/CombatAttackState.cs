using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class CombatAttackState : CharacterState
    {
        public override void Tick(float deltaTime)
        {
            GameObject target = this.Target;
            if (target)
                this.Attack(target);
        }
    }
}
