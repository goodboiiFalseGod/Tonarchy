using System;

namespace Authoring
{
	[Serializable]
	public struct AppearanceModifier
	{
		public float baseChance;
		public float multiplierChance ;
		public float flatChance ;
		public float totalMultiplierChance ;
	}
}