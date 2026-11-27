using Modules.AI;
using SampleGame.Ai;
using UnityEngine;

namespace SampleGame
{
    public sealed class TargetSensor : MonoBehaviour
    {
        [SerializeField] private Blackboard _blackboard;

        private TeamComponent _teamComponent;
        private GameObject _defaultTarget;
        
        private GameObject Enemy
        {
            get => _blackboard.GetValue(BlackBoardAPI.Enemy);
            set => _blackboard.SetReferenceValue(BlackBoardAPI.Enemy, value);
        }

        private readonly Collider[] _overlapResult = new Collider[32];
        
        private void Awake()
        {
            GameObject character = _blackboard.GetValue(BlackBoardAPI.Character);
            _teamComponent = character.GetComponent<TeamComponent>();
            _defaultTarget = character;
            Enemy = _defaultTarget;
        }

        private void FixedUpdate()
        {
            RefreshTarget();
        }

        private void RefreshTarget() =>
            RefreshTarget(_blackboard.GetValue(BlackBoardAPI.SearchingDistance));

        private void RefreshTarget(float radius)
        {
            if (CanBeTarget(Enemy, _teamComponent, radius))
                return;

            Enemy = _defaultTarget;
            float closestDistance = float.MaxValue;
            int size = Physics.OverlapSphereNonAlloc(transform.position, radius, _overlapResult);

            for (int i = 0; i < size; ++i)
            {
                GameObject overlapObject = _overlapResult[i].gameObject;
                if (!CanBeTarget(overlapObject, _teamComponent, radius))
                    continue;

                float distance = GetDistance(overlapObject, _teamComponent);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    Enemy = overlapObject;
                }
            }
        }

        private static bool CanBeTarget(GameObject targetCandidate, TeamComponent teamComponent, float radius)
        {
            return targetCandidate.IsEnemyOf(teamComponent) &&
                   GetDistance(targetCandidate, teamComponent) <= radius;
        }

        private static float GetDistance(GameObject targetCandidate, TeamComponent teamComponent) =>
            (targetCandidate.transform.position - teamComponent.transform.position).magnitude;
    }
}