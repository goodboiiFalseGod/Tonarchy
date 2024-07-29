using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class AdjacencyRuleBaseIncome : AdjacencyRule
    {
        [SerializeField] private float _baseIncome;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _hexagonFilter;

        public override float CalculateAdditionalIncome(EcsWorld world, Vector2Int position)
        {
            return _baseIncome;
        }

        public override Dictionary<Vector2Int, float> CalculateIncomeSources(EcsWorld world, Vector2Int position)
        {
            Dictionary<Vector2Int, float> result = new Dictionary<Vector2Int, float>();
            result[position] = _baseIncome;
            
            return result;
        }
    }
}