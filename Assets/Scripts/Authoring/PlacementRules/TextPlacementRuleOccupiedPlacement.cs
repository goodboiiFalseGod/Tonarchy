using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class TextPlacementRuleOccupiedPlacement : PlacementRule
    {
        [SerializeField]
        private bool _canBePlacedOnOccupiedCells;
        public bool CanBePlacedOnOccupiedCells
        {
            get => _canBePlacedOnOccupiedCells;
            set => _canBePlacedOnOccupiedCells = value;
        }

        [SerializeField]
        private List<string> ExcludeTags;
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

            Dictionary<Vector2Int, List<int>> occupiedPositions = new();

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                if (!occupiedPositions.ContainsKey(hexagon.Position))
                {
                    occupiedPositions[hexagon.Position] = new List<int>();
                }
                occupiedPositions[hexagon.Position].Add(hexagonEntity);
            }

            if (occupiedPositions.ContainsKey(position))
            {
                foreach (
                    int hexEntity in occupiedPositions[position]
                        .Where(hexEntity => _tagsPool.Has(hexEntity))
                )
                {
                    ref Tags tags = ref _tagsPool.Get(hexEntity);

                    List<string> tagsList = tags.TagList;
                    HashSet<string> excludeTagsNames = new HashSet<string>();

                    foreach (string tag in ExcludeTags)
                    {
                        excludeTagsNames.Add(tag);
                    }

                    if (tagsList.Any(tag => excludeTagsNames.Contains(tag)))
                    {
                        return false;
                    }
                }
            }

            return !isOccupied || CanBePlacedOnOccupiedCells;
        }

        private bool CheckOccupied(Vector2Int position)
        {
            List<Vector2Int> occupiedPositions = new List<Vector2Int>();

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                occupiedPositions.Add(hexagon.Position);
            }

            return occupiedPositions.Contains(position);
        }

        public void AddTag(string tag)
        {
            ExcludeTags ??= new List<string>();
            ExcludeTags.Add(tag);
        }
    }
}
