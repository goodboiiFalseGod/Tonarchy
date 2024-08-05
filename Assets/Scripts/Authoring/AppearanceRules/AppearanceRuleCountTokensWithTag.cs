using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Authoring.AppearanceRules
{
	public class AppearanceRuleCountTokensWithTag : AppearanceRule
	{
		public override AppearanceModifier GetAppearanceModifier(EcsWorld world)
		{
			var tagsFilter = world.Filter<Hexagon>().Inc<Tags>().End();

			return tagsFilter.GetEntitiesCount() >= _threshhold ? _trueModifier : _falseModifier;
		}
	}
}