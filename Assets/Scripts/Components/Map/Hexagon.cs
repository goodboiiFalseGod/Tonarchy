using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Views;
using UnityEngine;

namespace Tonarchy.MiniGame.Components
{
	public struct Hexagon
	{
		public string Id { get; set; }
		public HexagonView View { get; set; }
		public Vector2Int Position { get; set; }
		public BiomeType Type { get; set; }
	}
}