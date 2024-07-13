using UnityEngine;

namespace Tonarchy.MiniGame.Components
{
	public struct Buildings
	{
		public byte[] Order { get; set; }
		public byte[] Types { get; set; }
		public SpriteRenderer[] Places { get; set; }
	}
}