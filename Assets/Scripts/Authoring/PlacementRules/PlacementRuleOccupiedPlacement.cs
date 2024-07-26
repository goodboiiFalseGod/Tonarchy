using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class PlacementRuleOccupiedPlacement : PlacementRule
    {
        [SerializeField] private bool CanBePlacedOnOccupiedCells;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _hexagonFilter;

        public override bool CanPlace(EcsWorld world, Vector2Int position)
        {
            _hexagonPool = world.GetPool<Hexagon>();
            _hexagonFilter = world.Filter<Hexagon>().End();

            bool isOccupied = CheckOccupied(position);
            
            return !isOccupied || CanBePlacedOnOccupiedCells;
        }

        private bool CheckOccupied(Vector2Int position)
        {
            List<Vector2Int> _occupiedPositions = new List<Vector2Int>();

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                _occupiedPositions.Add(hexagon.Position);
            }

            if (_occupiedPositions.Contains(position))
            {
                return true;
            }

            return false;
        }
    }
}