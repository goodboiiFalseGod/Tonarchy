using System.Collections.Generic;
using System.Linq;
using Tonarchy.MiniGame.Constants;

namespace Tonarchy.MiniGame.Utils
{
	public static class MapUtils
	{
		public static BiomeAssets FindBiomeByType(BiomeType type, List<BiomeAssets> biomeAssets)
		{
			return biomeAssets.Find(biome => biome.Type == type);
		}
		
		public static SpawnAssets FindAssetsByLevel(int level, SpawnAssets[] spawnAssetsArr)
		{
			return spawnAssetsArr.ToList().Find(spawnAsset => spawnAsset.Level == level);
		}
	}
}