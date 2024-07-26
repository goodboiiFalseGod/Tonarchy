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
            _hexagonPool = world.GetPool<Hexagon>();
            _hexagonFilter = world.Filter<Hexagon>().End();
            
            return _baseIncome;
        }
    }
}