using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class TextPlacementRuleTagsInRadius : PlacementRule
    {
        [SerializeField]
        private List<TextTagCountPair> _tagSettings;

        [SerializeField]
        private int _radius;
        public int Radius
        {
            get => _radius;
            set => _radius = value;
        }
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Tags> _tagsPool;
        private EcsFilter _hexagonFilter;

        public override bool CanPlace(EcsWorld world, Vector2Int position)
        {
            _hexagonPool = world.GetPool<Hexagon>();
            _tagsPool = world.GetPool<Tags>();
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

            Vector2Int bottomLeft = new(position.x - radius, position.y - radius);
            Vector2Int topRight = new(position.x + radius, position.y + radius);

            Dictionary<Vector2Int, List<int>> occupiedPositions = new();
            List<TextTagCountPair> tagCountPairs = _tagSettings.ToList();

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                if (!occupiedPositions.ContainsKey(hexagon.Position))
                {
                    occupiedPositions[hexagon.Position] = new List<int>();
                }
                occupiedPositions[hexagon.Position].Add(hexagonEntity);
            }

            for (int i = bottomLeft.x; i <= topRight.x; i++)
            {
                for (int j = bottomLeft.y; j <= topRight.y; j++)
                {
                    Vector2Int testPosition = new(i, j);

                    if (!occupiedPositions.TryGetValue(testPosition, out List<int> occupiedPosition)) continue;
                    
                    foreach (int hexEntity in occupiedPosition.Where(hexEntity => _tagsPool.Has(hexEntity)))
                    {
                        ref Tags tags = ref _tagsPool.Get(hexEntity);

                        List<string> tagsList = tags.TagList;

                        UpdateTagCounts(tagsList, tagCountPairs);
                    }
                }
            }

            return tagCountPairs.Any(tagCountPair => tagCountPair.Count <= 0);
        }

        private void UpdateTagCounts(IEnumerable<string> tagsList, IList<TextTagCountPair> tagSettingsCopy)
        {
            // Создаем HashSet для быстрого поиска
            HashSet<string> tagSet = new(tagsList);

            // Проходим по копии и уменьшаем Count для совпадающих тегов
            for (int i = 0; i < tagSettingsCopy.Count; i++)
            {
                var tagSetting = tagSettingsCopy[i];
                if (tagSet.Contains(tagSetting.Tag))
                {
                    // Уменьшаем значение Count
                    tagSettingsCopy[i] = new TextTagCountPair
                    {
                        Tag = tagSetting.Tag,
                        Count = tagSetting.Count - 1
                    };
                }
            }
        }

        public void AddTag(string tag)
        {
            _tagSettings ??= new List<TextTagCountPair>();
            if (_tagSettings.All(x => x.Tag != tag))
                _tagSettings.Add(new TextTagCountPair { Tag = tag, Count = 1 });
        }
    }
}