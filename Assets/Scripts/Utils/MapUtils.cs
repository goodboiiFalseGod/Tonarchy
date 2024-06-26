using System.Collections.Generic;
using Tonarchy.MiniGame.Constants;

namespace Tonarchy.MiniGame.Utils
{
	public static class MapUtils
	{
		public static BiomeAssets FindBiomeByType(BiomeType type, List<BiomeAssets> biomeAssets)
		{
			return biomeAssets.Find(biome => biome.Type == type);
		}
	}
}