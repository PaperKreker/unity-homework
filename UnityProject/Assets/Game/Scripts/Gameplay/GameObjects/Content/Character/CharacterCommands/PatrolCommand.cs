using System.Collections.Generic;
using Modules.AI;
using UnityEngine;

namespace SampleGame.Ai
{
    public sealed class PatrolCommand : ICharacterCommand
    {
        private readonly List<Destination> _waypoints = new();
        private int _index;
        private bool _isStarted;

        public PatrolCommand(Vector3 point) => AddWaypoint(point);
        public PatrolCommand(GameObject target) => AddWaypoint(target);

        public CommandType Type => CommandType.Patrol;

        public void AddWaypoint(Vector3 point) => _waypoints.Add(new Destination(point));
        public void AddWaypoint(GameObject target) => _waypoints.Add(new Destination(target));

        public bool TryExecute(Blackboard blackboard)
        {
            if (!_isStarted)
            {
                GameObject character = blackboard.GetValue(BlackBoardAPI.Character);
                _waypoints.Insert(0, new Destination(character.transform.position));
                _index = 1;
                _isStarted = true;
            }

            return TryUpdateCurrentPoint(blackboard);
        }

        public void Complete(Blackboard blackboard)
        {
            blackboard.DelValue(BlackBoardAPI.Target);
            blackboard.DelValue(BlackBoardAPI.HomePosition);
        }

        public bool TryUpdateCurrentPoint(Blackboard blackboard)
        {
            while (_waypoints.Count > 0)
            {
                if (_index >= _waypoints.Count)
                    _index = 0;

                Destination waypoint = _waypoints[_index];
                if (waypoint.IsValid)
                {
                    blackboard.SetPrimitiveValue(BlackBoardAPI.HomePosition, waypoint.Position);
                    return true;
                }

                _waypoints.RemoveAt(_index);
            }

            return false;
        }

        public bool TryMoveNext(Blackboard blackboard)
        {
            if (_waypoints.Count == 0)
                return false;

            _index = (_index + 1) % _waypoints.Count;
            return TryUpdateCurrentPoint(blackboard);
        }
    }
}
