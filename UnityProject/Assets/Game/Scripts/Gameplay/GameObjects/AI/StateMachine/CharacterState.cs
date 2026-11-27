using System.Runtime.CompilerServices;
using Modules.AI;
using Modules.FSM;
using UnityEngine;

namespace SampleGame.Ai
{
    public abstract class CharacterState : State
    {
        [SerializeField] private Blackboard _blackboard;
        
        protected Blackboard Blackboard { get; private set; }
        protected TeamComponent Team { get;  private set; }
        protected CharacterAI AI { get;  private set; }
        
        private GameObject _character;
        
        protected GameObject Target
        {
            get => Blackboard.TryGetValue(BlackBoardAPI.Target, out GameObject target) && target && target != _character
                ? target
                : null;
            set => Blackboard.SetReferenceValue(BlackBoardAPI.Target, value ? value : _character);
        }

        protected Vector3 TargetPosition => Blackboard.GetValue(BlackBoardAPI.TargetPosition);
        protected Vector3 HomePosition => Blackboard.GetValue(BlackBoardAPI.HomePosition);
        protected float StoppingDistance => Blackboard.GetValue(BlackBoardAPI.StoppingDistance);
        protected float ShootingDistance => Blackboard.GetValue(BlackBoardAPI.ShootingDistance);
        protected GameObject Character => Blackboard.GetValue(BlackBoardAPI.Character);
        
        protected static bool IsValidEntity(GameObject entity) =>
            entity && (!entity.TryGetComponent(out HealthComponent health) || health.IsAlive);

        protected bool IsEnemy(GameObject entity) =>
            entity &&
            entity != _character &&
            entity.TryGetComponent(out HealthComponent health) && health.IsAlive &&
            Team.IsEnemy(entity);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected Vector3 DeltaTo(Vector3 point)
        {
            Vector3 delta = point - _character.transform.position;
            delta.y = 0;
            return delta;
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected float DistanceTo(Vector3 point)
        {
            return DeltaTo(point).magnitude;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool IsInShootingRange(GameObject target)
        {
            return DistanceTo(target.transform.position) <= ShootingDistance;
        }

        protected CombatStateType SelectCombatState()
        {
            GameObject target = Target;
            if (!IsEnemy(target))
                return CombatStateType.Return;

            return IsInShootingRange(target) ? CombatStateType.Attack : CombatStateType.Chase;
        }
        
        protected void CompleteCommand() => AI.CompleteCommand();
        
        protected override void Awake()
        {
            base.Awake();

            Blackboard = _blackboard;
            _character = Character;
            
            Team = _character.GetComponent<TeamComponent>();
            AI = _character.GetComponent<CharacterAI>();
        }
        
        public override void Enter()
        {
        }

        public override void Tick(float deltaTime)
        {
        }

        public override void Exit()
        {
        }
    }
}
