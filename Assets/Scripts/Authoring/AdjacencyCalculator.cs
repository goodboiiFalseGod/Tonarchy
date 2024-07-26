using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class AdjacencyCalculator : MonoBehaviour
    {
        [SerializeField] private AdjacencyRule[] _adjacencyRules;

        private void OnValidate()
        {
            _adjacencyRules = GetComponents<AdjacencyRule>();
        }
        
        public float CalculateAdditionalIncome(EcsWorld world, Vector2Int hexPosition)
        {
            float additionalIncome = 0;
            
            foreach (AdjacencyRule placementRule in _adjacencyRules)
            {
                additionalIncome += placementRule.CalculateAdditionalIncome(world, hexPosition);
            }

            return additionalIncome;
        }
    }
}