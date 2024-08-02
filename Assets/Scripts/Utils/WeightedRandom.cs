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
			
			var sum = CalcWeightsSum(weights);
            
			var seed = Random.Range(0f, 1f) % sum;
			var prev = 0f;

			var variants = weights.Keys.ToArray();
			var variantsWeights = weights.Values.ToArray();
            
			for ( int i = 0; i < weights.Count; i++ )
			{
				if (seed >= prev && seed <= variantsWeights[i] + prev)
				{
					return variants[i];
				}

				prev += variantsWeights[i];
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