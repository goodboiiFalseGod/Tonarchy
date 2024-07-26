using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class AdjacencyRuleObjectsInRadius : AdjacencyRule
    {
        [SerializeField] private int Radius;
        [SerializeField] private float AdditionalIncome;

        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _hexagonFilter;
        
        public override float CalculateAdditionalIncome(EcsWorld world, Vector2Int position)
        {
            _hexagonPool = world.GetPool<Hexagon>();
            _hexagonFilter = world.Filter<Hexagon>().End();

            return CalculateIncome(position);
        }
        
        private float CalculateIncome(Vector2Int position)
        {
            int radius = Radius * 2;

            Vector2Int bottomLeft = new Vector2Int(position.x - radius, position.y - radius);
            Vector2Int topRight = new Vector2Int(position.x + radius, position.y + radius);

            List<Vector2Int> _occupiedPositions = new List<Vector2Int>();

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                _occupiedPositions.Add(hexagon.Position);
            }

            int count = 0;
            
            for (int i = bottomLeft.x; i <= topRight.x; i++)
            {
                for (int j = bottomLeft.y; j <= topRight.y; j++)
                {
                    Vector2Int testPosition = new Vector2Int(i, j);

                    if (testPosition == position)
                    {
                        continue;
                    }
                    
                    if (_occupiedPositions.Contains(testPosition))
                    {
                        count++;
                    }
                }
            }

            return count * AdditionalIncome;
        }
    }
}