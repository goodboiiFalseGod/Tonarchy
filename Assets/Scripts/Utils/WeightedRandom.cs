using System;
using System.Collections.Generic;
using System.Linq;
using Random = UnityEngine.Random;

namespace Tonarchy.MiniGame.Utils
{
	public static class WeightedRandom
	{
		public static int Get(Dictionary<int, float> weights)
		{
			if (weights.Count == 0)
			{
				throw new Exception("Empty weights dictionary");
			}
			
			var total = CalcWeightsSum(weights);
			
			var random = Math.Ceiling(Random.Range(0f, 1f) * total); // [1,total]

			var variants = weights.Keys.ToArray();
			var variantsWeights = weights.Values.ToArray();
			var cursor = 0f;
			for (var i = 0; i < variantsWeights.Length; i++)
			{
				cursor += variantsWeights[i];
				if (cursor >= random)
				{
					return variants[i];
				}
			}
			
			return variants.LastOrDefault();
		}

		private static float CalcWeightsSum(Dictionary<int, float> weights)
		{
			var sum = 0f;
			foreach (var weight in weights.Values)
			{
				sum += weight;
			}
			return sum;
		}
	}
}