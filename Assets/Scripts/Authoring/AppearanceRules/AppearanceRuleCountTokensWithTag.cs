using System.Collections.Generic;
using System.Linq;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Authoring.AppearanceRules
{
	public class AppearanceRuleCountTokensWithTag : AppearanceRule
	{
		[SerializeField]
		private List<string> _tags;
		public override AppearanceModifier GetAppearanceModifier(EcsWorld world)
		{
			var tagsFilter = world.Filter<Hexagon>().Inc<Tags>().End();
			var tagsPool = world.GetPool<Tags>();

			var count = 0;
			foreach (var tagEntity in tagsFilter)
			{
				ref var tags = ref tagsPool.Get(tagEntity);
				if (tags.TagList.Intersect(_tags).Count() > 0)
				{
					count++;
				}
			}

			return count >= _threshhold ? _trueModifier : _falseModifier;
		}
	}
}