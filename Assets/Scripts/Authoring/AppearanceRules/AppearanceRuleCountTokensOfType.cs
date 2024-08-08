using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Authoring.AppearanceRules
{
	public class AppearanceRuleCountTokensOfType : AppearanceRule
	{
		[SerializeField] private BiomeType _type;
		public override AppearanceModifier GetAppearanceModifier(EcsWorld world)
		{
			var hexagonPool = world.GetPool<Hexagon>();
			var hexagonTokenFilter = world.Filter<Hexagon>().Inc<HexToken>().End();

			var count = 0;
			foreach (var hexEntity in hexagonTokenFilter)
			{
				ref var hexgon = ref hexagonPool.Get(hexEntity);
				if (hexgon.Type == _type)
				{
					count++;
				}
			}

			return count >= _threshhold ? _trueModifier : _falseModifier;
		}
	}
}