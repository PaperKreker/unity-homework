using UnityEngine;

namespace SampleGame.Ai
{
    public readonly struct Destination
    {
        private readonly Vector3 _point;

        public GameObject Target { get; }
        public bool IsTarget { get; }

        public Destination(Vector3 point)
        {
            _point = point;
            Target = null;
            IsTarget = false;
        }

        public Destination(GameObject target)
        {
            _point = default;
            Target = target;
            IsTarget = true;
        }

        public bool IsValid => !IsTarget || Target.IsAlive();

        public Vector3 Position => IsTarget ? Target.transform.position : _point;
    }
}
