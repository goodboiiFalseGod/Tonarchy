using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class AdjacencyRuleTagsInRadius : AdjacencyRule
    {
        [SerializeField]
        private List<TagIncomePair> _tagSettings;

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

        public override float CalculateAdditionalIncome(EcsWorld world, Vector2Int position)
        {
            _hexagonPool = world.GetPool<Hexagon>();
            _tagsPool = world.GetPool<Tags>();
            _hexagonFilter = world.Filter<Hexagon>().End();

            return FindCloseObjects(position);
        }

        public override Dictionary<Vector2Int, float> CalculateIncomeSources(
            EcsWorld world,
            Vector2Int position
        )
        {
            _hexagonPool = world.GetPool<Hexagon>();
            _tagsPool = world.GetPool<Tags>();
            _hexagonFilter = world.Filter<Hexagon>().End();

            return FindIncomeSources(position);
        }

        private Dictionary<Vector2Int, float> FindIncomeSources(Vector2Int position)
        {
            int radius = Radius * 2;

            Vector2Int bottomLeft = new Vector2Int(position.x - radius, position.y - radius);
            Vector2Int topRight = new Vector2Int(position.x + radius, position.y + radius);

            Dictionary<Vector2Int, List<int>> _occupiedPositions =
                new Dictionary<Vector2Int, List<int>>();

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                if (!_occupiedPositions.ContainsKey(hexagon.Position))
                {
                    _occupiedPositions[hexagon.Position] = new List<int>();
                }
                _occupiedPositions[hexagon.Position].Add(hexagonEntity);
            }

            Dictionary<Vector2Int, float> result = new Dictionary<Vector2Int, float>();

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

                                foreach (string tag in tagsList)
                                {
                                    foreach (TagIncomePair tagIncomePair in _tagSettings)
                                    {
                                        if (tagIncomePair.Tag.name == tag)
                                        {
                                            if (result.ContainsKey(testPosition))
                                            {
                                                result[testPosition] +=
                                                    tagIncomePair.AdditionalIncome;
                                            }
                                            else
                                            {
                                                result[testPosition] =
                                                    tagIncomePair.AdditionalIncome;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return result;
        }

        private float FindCloseObjects(Vector2Int position)
        {
            int radius = Radius * 2;

            Vector2Int bottomLeft = new Vector2Int(position.x - radius, position.y - radius);
            Vector2Int topRight = new Vector2Int(position.x + radius, position.y + radius);

            Dictionary<Vector2Int, List<int>> occupiedPositions =
                new Dictionary<Vector2Int, List<int>>();

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                if (!occupiedPositions.ContainsKey(hexagon.Position))
                {
                    occupiedPositions[hexagon.Position] = new List<int>();
                }
                occupiedPositions[hexagon.Position].Add(hexagonEntity);
            }

            float result = 0;

            for (int i = bottomLeft.x; i <= topRight.x; i++)
            {
                for (int j = bottomLeft.y; j <= topRight.y; j++)
                {
                    Vector2Int testPosition = new Vector2Int(i, j);

                    if (occupiedPositions.ContainsKey(testPosition))
                    {
                        foreach (int hexEntity in occupiedPositions[testPosition])
                        {
                            if (_tagsPool.Has(hexEntity))
                            {
                                ref Tags tags = ref _tagsPool.Get(hexEntity);
                                List<string> tagsList = tags.TagList;

                                result += UpdateTagCounts(tagsList);
                            }
                        }
                    }
                }
            }

            return result;
        }

        private float UpdateTagCounts(List<string> tagsList)
        {
            // Создаем HashSet для быстрого поиска
            HashSet<string> tagSet = new HashSet<string>(tagsList);

            float result = 0;
            // Проходим по копии и уменьшаем Count для совпадающих тегов
            for (int i = 0; i < _tagSettings.Count; i++)
            {
                TagIncomePair tagSetting = _tagSettings[i];

                if (tagSet.Contains(tagSetting.Tag.name))
                {
                    // Уменьшаем значение Count
                    result += tagSetting.AdditionalIncome;
                }
            }

            return result;
        }

        public void AddTag(GameObject tag, float additionalIncome)
        {
            if (_tagSettings is null)
                _tagSettings = new List<TagIncomePair>();

            if (!_tagSettings.Any(x => x.Tag.name == tag.name))
                _tagSettings.Add(
                    new TagIncomePair { Tag = tag, AdditionalIncome = additionalIncome }
                );
        }
    }
}
