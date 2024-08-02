using Leopotam.EcsLite;
using UnityEngine;

namespace Authoring.AppearanceRules
{
	public class AppearanceRuleCountTokensWithTag : AppearanceRule
	{
		[SerializeField]
		private ApperanceModifier _apperanceModifier;
		
		public override ApperanceModifier GetAppearanceModifier(EcsWorld ecsWorld)
		{
			return _apperanceModifier;
		}
	}
}