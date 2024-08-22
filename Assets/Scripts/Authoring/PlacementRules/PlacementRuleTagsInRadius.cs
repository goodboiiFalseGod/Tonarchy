using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class PlacementRuleTagsInRadius : PlacementRule
    {
        [SerializeField]
        private List<TagCountPair> _tagSettings;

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

            Vector2Int bottomLeft = new Vector2Int(position.x - radius, position.y - radius);
            Vector2Int topRight = new Vector2Int(position.x + radius, position.y + radius);

            Dictionary<Vector2Int, List<int>> _occupiedPositions =
                new Dictionary<Vector2Int, List<int>>();
            List<TagCountPair> tagCountPairs = _tagSettings.ToList();

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                if (!_occupiedPositions.ContainsKey(hexagon.Position))
                {
                    _occupiedPositions[hexagon.Position] = new List<int>();
                }
                _occupiedPositions[hexagon.Position].Add(hexagonEntity);
            }

            for (int i = bottomLeft.x; i <= topRight.x; i++)
            {
                for (int j = bottomLeft.y; j <= topRight.y; j++)
                {
                    Vector2Int testPosition = new Vector2Int(i, j);

                    if (_occupiedPositions.ContainsKey(testPosition))
                    {
                        foreach (int hexEntity in _occupiedPositions[testPosition])
                        {
                            if (_tagsPool.Has(hexEntity))
                            {
                                ref Tags tags = ref _tagsPool.Get(hexEntity);

                                List<string> tagsList = tags.TagList;

                                UpdateTagCounts(tagsList, tagCountPairs);
                            }
                        }
                    }
                }
            }

            foreach (TagCountPair tagCountPair in tagCountPairs)
            {
                if (tagCountPair.Count <= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private void UpdateTagCounts(List<string> tagsList, List<TagCountPair> tagSettingsCopy)
        {
            // Создаем HashSet для быстрого поиска
            HashSet<string> tagSet = new HashSet<string>(tagsList);

            // Проходим по копии и уменьшаем Count для совпадающих тегов
            for (int i = 0; i < tagSettingsCopy.Count; i++)
            {
                TagCountPair tagSetting = tagSettingsCopy[i];
                if (tagSet.Contains(tagSetting.Tag.name))
                {
                    // Уменьшаем значение Count
                    tagSettingsCopy[i] = new TagCountPair
                    {
                        Tag = tagSetting.Tag,
                        Count = tagSetting.Count - 1
                    };
                }
            }
        }

        public void AddTag(GameObject tag)
        {
            if (_tagSettings is null)
                _tagSettings = new List<TagCountPair>();

            if (!_tagSettings.Any(x => x.Tag.name == tag.name))
                _tagSettings.Add(new TagCountPair { Tag = tag, Count = 1 });
        }
    }
}
