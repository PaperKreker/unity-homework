using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class CombatAttackState : CharacterState
    {
        public override void Tick(float deltaTime)
        {
            if (this.Target)
            {
                Character.GetComponent<AttackComponent>().Attack(this.Target);
            }
        }
    }
}
