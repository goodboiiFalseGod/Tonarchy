using Leopotam.EcsLite;
using UnityEngine;

namespace Authoring
{
	public class ApperanceCalculator : MonoBehaviour
	{
		[SerializeField] private AppearanceRule[] _adjacencyRules;

		private void OnValidate()
		{
			_adjacencyRules = GetComponents<AppearanceRule>();
		}

		public ApperanceModifier Calculate(EcsWorld world)
		{
			var result = new ApperanceModifier();

			foreach (var rule in _adjacencyRules)
			{
				var modifier  = rule.GetAppearanceModifier(world);
				result.baseChance += modifier.baseChance;
				result.flatChance += modifier.flatChance;
				result.multiplierChance += modifier.multiplierChance;
				result.totalMultiplierChance += modifier.totalMultiplierChance;
			}

			return result;
		}
	}
}