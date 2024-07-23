using System;
using UnityEngine;

namespace Tonarchy.MiniGame.Constants
{
	[CreateAssetMenu(fileName = "MapConfig", menuName = "ScriptableObjects/MapConfig", order = 1)]
	public class MapConfig : ScriptableObject
	{
		[SerializeField]
		public float OffsetX;
		[SerializeField]
		public float OffsetY;

		[SerializeField] public int LogicalXSize = 2;
		[SerializeField] public int LogicalYSize = 2;
	}
}