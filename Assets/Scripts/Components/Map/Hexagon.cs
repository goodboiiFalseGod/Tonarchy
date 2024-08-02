using Authoring;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Authoring;
using Tonarchy.MiniGame.Authoring.TestHexagon;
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
		public HexagonDTO HexagonDto { get; set; }
		public HexagonPrefab HexagonPrefab { get; set; }
		public AdjacencyCalculator AdjacencyCalculator { get; set; }
		public ApperanceCalculator AppearanceCalculator { get; set; }
	}
}