using System;

namespace Authoring
{
	[Serializable]
	public struct ApperanceModifier
	{
		public float baseChance;
		public float multiplierChance ;
		public float flatChance ;
		public float totalMultiplierChance ;
	}
}