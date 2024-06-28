using System;
using UnityEngine;

namespace Tonarchy.MiniGame.Constants
{
	[CreateAssetMenu(fileName = "PopGrowth", menuName = "ScriptableObjects/PopGrowth")]
	public class PopGrowthCongif : ScriptableObject
	{
		[SerializeField]
		public float TickTime;

		[SerializeField]
		public float BaseGrowthPerTick;
	}
}