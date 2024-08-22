using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class PlacementRuleOccupiedPlacement : PlacementRule
    {
        [SerializeField] private bool CanBePlacedOnOccupiedCells;
        [SerializeField] private List<GameObject> ExcludeTags;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Tags> _tagsPool;
        private EcsFilter _hexagonFilter;

        public override bool CanPlace(EcsWorld world, Vector2Int position)
        {
            _hexagonPool = world.GetPool<Hexagon>();
            _tagsPool = world.GetPool<Tags>();
            _hexagonFilter = world.Filter<Hexagon>().End();

            bool result = Calculate(position);

            if (Inverse)
            {
                return !result;
            }

            return result;
        }

        private bool Calculate(Vector2Int position)
        {
            bool isOccupied = CheckOccupied(position);
            
            Dictionary<Vector2Int, List<int>> _occupiedPositions = new Dictionary<Vector2Int, List<int>>();

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                if (!_occupiedPositions.ContainsKey(hexagon.Position))
                {
                    _occupiedPositions[hexagon.Position] = new List<int>();
                }
                _occupiedPositions[hexagon.Position].Add(hexagonEntity);
            }
            
            if (_occupiedPositions.ContainsKey(position))
            {
                foreach (int hexEntity in _occupiedPositions[position])
                {
                    if (_tagsPool.Has(hexEntity))
                    {
                        ref Tags tags = ref _tagsPool.Get(hexEntity);

                        List<string> tagsList = tags.TagList;
                        HashSet<string> excludeTagsNames = new HashSet<string>();
                        
                        foreach (GameObject obj in ExcludeTags)
                        {
                            excludeTagsNames.Add(obj.name);
                        }
                        
                        foreach (string tag in tagsList)
                        {
                            if (excludeTagsNames.Contains(tag))
                            {
                                return false;
                            }
                        }
                    }
                }
            }
            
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