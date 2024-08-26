using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Authoring
{
    public class TextAdjacencyRuleTagsInRadius : AdjacencyRule
    {
        [SerializeField]
        private List<TextTagIncomePair> _tagSettings;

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

            Vector2Int bottomLeft = new(position.x - radius, position.y - radius);
            Vector2Int topRight = new(position.x + radius, position.y + radius);

            Dictionary<Vector2Int, List<int>> _occupiedPositions = new();

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);
                if (!_occupiedPositions.ContainsKey(hexagon.Position))
                {
                    _occupiedPositions[hexagon.Position] = new List<int>();
                }
                _occupiedPositions[hexagon.Position].Add(hexagonEntity);
            }

            Dictionary<Vector2Int, float> result = new();

            for (int i = bottomLeft.x; i <= topRight.x; i++)
            {
                for (int j = bottomLeft.y; j <= topRight.y; j++)
                {
                    Vector2Int testPosition = new(i, j);

                    if (testPosition == position)
                    {
                        continue;
                    }

                    if (_occupiedPositions.ContainsKey(testPosition))
                    {
                        foreach (int hexEntity in _occupiedPositions[testPosition].Where(hexEntity => _tagsPool.Has(hexEntity)))
                        {
                            ref Tags tags = ref _tagsPool.Get(hexEntity);
                            List<string> tagsList = tags.TagList;

                            foreach (string tag in tagsList)
                            {
                                foreach (TextTagIncomePair tagIncomePair in _tagSettings.Where(tagIncomePair => tagIncomePair.Tag == tag))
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

            return result;
        }

        private float FindCloseObjects(Vector2Int position)
        {
            int radius = Radius * 2;

            Vector2Int bottomLeft = new(position.x - radius, position.y - radius);
            Vector2Int topRight = new(position.x + radius, position.y + radius);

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

            float result = 0;

            for (int i = bottomLeft.x; i <= topRight.x; i++)
            {
                for (int j = bottomLeft.y; j <= topRight.y; j++)
                {
                    Vector2Int testPosition = new(i, j);

                    if (testPosition == position)
                    {
                        continue;
                    }
                    
                    if (!occupiedPositions.TryGetValue(testPosition, out List<int> occupiedPosition)) continue;
                    foreach (int hexEntity in occupiedPosition.Where(hexEntity => _tagsPool.Has(hexEntity)))
                    {
                        ref Tags tags = ref _tagsPool.Get(hexEntity);
                        List<string> tagsList = tags.TagList;

                        result += UpdateTagCounts(tagsList);
                    }
                }
            }

            return result;
        }

        private float UpdateTagCounts(List<string> tagsList)
        {
            // Создаем HashSet для быстрого поиска
            HashSet<string> tagSet = new(tagsList);

            float result = 0;
            // Проходим по копии и уменьшаем Count для совпадающих тегов
            for (int i = 0; i < _tagSettings.Count; i++)
            {
                TextTagIncomePair tagSetting = _tagSettings[i];

                if (tagSet.Contains(tagSetting.Tag))
                {
                    // Уменьшаем значение Count
                    result += tagSetting.AdditionalIncome;
                }
            }

            return result;
        }

        public void AddTag(string tag, float additionalIncome)
        {
            _tagSettings ??= new List<TextTagIncomePair>();

            if (_tagSettings.All(x => x.Tag != tag))
                _tagSettings.Add(
                    new TextTagIncomePair { Tag = tag, AdditionalIncome = additionalIncome }
                );
        }
    }
}