using System;
using UnityEngine;

namespace Tonarchy.MiniGame.Constants
{
	[Serializable]
	public class SpawnAssets
	{
		[SerializeField]
		public int Level;
		[SerializeField]
		public Sprite[] Assets;
	}
	
	[Serializable]
	public class BiomeAssets
	{
		[SerializeField]
		public BiomeType Type;
		[SerializeField]
		public Sprite[] GroundAssets;
		[SerializeField]
		public SpawnAssets[] SpawnAssets;
	}
}