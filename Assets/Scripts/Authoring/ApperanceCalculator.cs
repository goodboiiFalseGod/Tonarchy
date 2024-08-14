using Leopotam.EcsLite;
using UnityEngine;

namespace Authoring
{
	public class ApperanceCalculator : MonoBehaviour
	{
		private AppearanceRule[] _adjacencyRules;

		public void Initialize()
		{
			_adjacencyRules = GetComponentsInChildren<AppearanceRule>();
		}

		public float Calculate(EcsWorld world)
		{
			float result = 0;

			foreach (var rule in _adjacencyRules)
			{
				result += rule.GetAppearanceModifier(world);
			}

			return result;
		}
	}
}