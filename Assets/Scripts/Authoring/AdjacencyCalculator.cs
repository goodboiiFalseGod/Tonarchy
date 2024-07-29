using System.Collections.Generic;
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
        
        public Dictionary<Vector2Int, float> CalculateIncomeSources(EcsWorld world, Vector2Int hexPosition)
        {
            Dictionary<Vector2Int, float> result = new Dictionary<Vector2Int, float>();

            foreach (AdjacencyRule placementRule in _adjacencyRules)
            {
                Dictionary<Vector2Int, float> incomeSources = placementRule.CalculateIncomeSources(world, hexPosition);

                foreach (var entry in incomeSources)
                {
                    if (result.ContainsKey(entry.Key))
                    {
                        result[entry.Key] += entry.Value;
                    }
                    else
                    {
                        result[entry.Key] = entry.Value;
                    }
                }
            }

            return result;
        }
    }
}