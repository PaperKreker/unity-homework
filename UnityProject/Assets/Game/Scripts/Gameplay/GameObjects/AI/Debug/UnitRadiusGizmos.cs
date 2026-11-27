using Modules.AI;
using UnityEditor;
using UnityEngine;

namespace SampleGame
{
    public sealed class UnitRadiusGizmos : MonoBehaviour
    {
        [SerializeField] 
        private Blackboard _blackboard;
        
        [SerializeField]
        [BlackboardValueKey(typeof(float))]
        private string _key;

        private void OnDrawGizmos()
        {
            if (!_blackboard.TryGetValue(_key, out float radius))
                return;
            
            Color prevColor = Gizmos.color;
            Gizmos.color = Color.white;
            Handles.DrawWireDisc(this.transform.position, Vector3.up, radius);
            Gizmos.color = prevColor;
        }
    }
}