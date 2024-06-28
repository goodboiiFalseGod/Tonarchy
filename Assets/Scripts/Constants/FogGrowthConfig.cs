using System;
using UnityEngine;

namespace Tonarchy.MiniGame.Constants
{
	[CreateAssetMenu(fileName = "FogGrowth", menuName = "ScriptableObjects/FogGrowth")]
	public class FogGrowthConfig : ScriptableObject
	{
		[SerializeField]
		public float FullCooldown;

		[SerializeField]
		public float PartialCooldown;

		[SerializeField]
		public float GrowthTickTime;

		[SerializeField]
		public float GrowthPerTick;
	}
}