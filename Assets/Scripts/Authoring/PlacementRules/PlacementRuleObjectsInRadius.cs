using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;
using System.Linq;

namespace Tonarchy.MiniGame.Authoring
{
    public class PlacementRuleObjectsInRadius : PlacementRule
    {
        [SerializeField] private int Radius;
        [SerializeField] private int CountNeeded;
        [SerializeField] private bool Strict = false;

        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _hexagonFilter;
        
        public override bool CanPlace(EcsWorld world, Vector2Int position)
        {
            _hexagonPool = world.GetPool<Hexagon>();
            _hexagonFilter = world.Filter<Hexagon>().End();

            bool result = FindCloseObjects(position);
            
            if (Inverse)
            {
                return !result;
            }
            
            return result;
        }
        
        private bool FindCloseObjects(Vector2Int position)
        {
            int radius = Radius * 2;

            Vector2Int bottomLeft = new Vector2Int(position.x - radius, position.y - radius);
            Vector2Int topRight = new Vector2Int(position.x + radius, position.y + radius);

            List<Vector2Int> occupiedPositions = new List<Vector2Int>();

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                occupiedPositions.Add(hexagon.Position);
            }

            int count = 0;
            
            for (int i = bottomLeft.x; i <= topRight.x; i++)
            {
                for (int j = bottomLeft.y; j <= topRight.y; j++)
                {
                    Vector2Int testPosition = new Vector2Int(i, j);
                    
                    count += occupiedPositions.Count(pos => pos == testPosition);
                }
            }

            if (Strict && CountNeeded != count)
            {
                return false;
            }
            
            if (count >= CountNeeded)
            {
                return true;
            }

            return false;
        }
    }
}