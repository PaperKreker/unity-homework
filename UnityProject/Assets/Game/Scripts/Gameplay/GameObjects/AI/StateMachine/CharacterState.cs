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
        private AttackComponent _attackComponent;

        protected GameObject Target
        {
            get => GetEntity(BlackBoardAPI.Target);
            set
            {
                if (value)
                    Blackboard.SetReferenceValue(BlackBoardAPI.Target, value);
                else
                    Blackboard.DelValue(BlackBoardAPI.Target);
            }
        }

        protected GameObject Enemy => GetEntity(BlackBoardAPI.Enemy);

        protected Vector3 TargetPosition => Blackboard.GetValue(BlackBoardAPI.TargetPosition);
        protected Vector3 HomePosition => Blackboard.GetValue(BlackBoardAPI.HomePosition);
        protected float StoppingDistance => Blackboard.GetValue(BlackBoardAPI.StoppingDistance);
        protected float ShootingDistance => Blackboard.GetValue(BlackBoardAPI.ShootingDistance);
        protected GameObject Character => Blackboard.GetValue(BlackBoardAPI.Character);

        protected bool IsEnemy(GameObject entity) => entity.IsEnemyOf(Team);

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
        protected bool IsInShootingRange(GameObject target)
        {
            return DistanceTo(target.transform.position) <= ShootingDistance;
        }

        protected void Attack(GameObject target) => _attackComponent.Attack(target);

        protected void CompleteCommand() => AI.CompleteCommand();

        private GameObject GetEntity(BlackboardValueKey<GameObject> key) =>
            Blackboard.TryGetValue(key, out GameObject entity) && entity && entity != _character
                ? entity
                : null;

        protected override void Awake()
        {
            base.Awake();

            Blackboard = _blackboard;
            _character = Character;

            Team = _character.GetComponent<TeamComponent>();
            AI = _character.GetComponent<CharacterAI>();
            _attackComponent = _character.GetComponent<AttackComponent>();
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
