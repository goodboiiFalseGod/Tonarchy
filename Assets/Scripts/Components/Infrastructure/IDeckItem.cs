using Tonarchy.MiniGame.Authoring.TestHexagon;

namespace Tonarchy.MiniGame.Components.Infrastructure
{
	public interface IDeckItem
	{
		HexagonPrefab HexagonPrefab { get; set; }
		int Count { get; set; }
	}
}