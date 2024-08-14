using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Authoring.AppearanceRules
{
	public class AppearanceRuleCountTokensWithTag : AppearanceRule
	{
		[SerializeField] private List<TagIncomePair>  _positiveChancePerTag;
		[SerializeField] private List<TagIncomePair>  _negativeChancePerTag;
        
        private EcsPool<Tags> _tagsPool;
        private EcsFilter _tagsFilter;

        public override float GetAppearanceModifier (EcsWorld world)
        {
            _tagsPool = world.GetPool<Tags>();
            _tagsFilter = world.Filter<Tags>().End();

            float result = FindCloseObjects();

            if (result < base._threshhold)
            {
                return 0;
            }
            
            return FindCloseObjects();
        }
        
        private float FindCloseObjects()
        {
            float result = 0;
            
            foreach (int hexagonEntity in _tagsFilter)
            {
                if (_tagsPool.Has(hexagonEntity))
                {
                    ref Tags tags = ref _tagsPool.Get(hexagonEntity);
                    List<string> tagsList = tags.TagList;

                    result += UpdateTagCounts(tagsList);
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
            for (int i = 0; i < _positiveChancePerTag.Count; i++)
            {
                TagIncomePair tagSetting = _positiveChancePerTag[i];

                if (tagSet.Contains(tagSetting.Tag.name))
                {
                    result += tagSetting.AdditionalIncome;
                }
            }
            
            for (int i = 0; i < _negativeChancePerTag.Count; i++)
            {
                TagIncomePair tagSetting = _negativeChancePerTag[i];

                if (tagSet.Contains(tagSetting.Tag.name))
                {
                    result -= tagSetting.AdditionalIncome;
                }
            }

            return result;
        }
	}
}